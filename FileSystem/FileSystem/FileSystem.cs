using System;
using System.Collections;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace FileSystem
{
    public class FileSystem
    {
        SyperBlock syperBlock;
        UserInfo user;
        string volumePath;
        int fatPosition;
        int rootDirPosition;
        int dataPosition;
        byte userCount;
        byte groupCount;
        int userMaxCount;
        int groupMaxCount;


        public FileSystem(string path)
        {
            volumePath = path;
            //считывание суперблока из файла 
            syperBlock = readSB();

            fatPosition = SyperBlock.getSize();
            rootDirPosition = fatPosition + syperBlock.FatClusterCount * sizeof(int);
            dataPosition = syperBlock.FatByteSize + 2 * syperBlock.ClusterSize;

            //число пользователей на основе размера файла пользователей
            userCount = getParametrCount(rootDirPosition, UserInfo.getSize());
            //число групп на основе размера файла групп
            groupCount = getParametrCount(rootDirPosition + RootRecord.getSize(), GroupInfo.getSize());
            //максимально возможное число пользователей
            userMaxCount = Math.Min(256, syperBlock.ClusterSize/UserInfo.getSize());
            groupMaxCount = Math.Min(256, syperBlock.ClusterSize / GroupInfo.getSize());
        }

        public UserInfo User { get { return user; } set { user = value; } }
        public string VolumePath { get { return volumePath; } }
        public int FatPosition { get { return fatPosition; } }
        public int RootDirPosition { get { return rootDirPosition; } }
        public int DataPosition { get { return dataPosition; } }
        public int UserMaxCount { get { return userMaxCount; } }
        public int GroupMaxCount { get { return groupMaxCount; } }
        public byte GroupCount { get { return groupCount; } set { groupCount = value; } }
        public byte UserCount { get { return userCount; } set { userCount = value; } }
        public SyperBlock SB { get { return syperBlock; } set { syperBlock = value; } }

        public SyperBlock readSB()
        {
            return new SyperBlock(volumePath);
        }
        public byte getParametrCount(int offset, int parametrSize)
        {
            using (FileStream fs = File.Open(volumePath, FileMode.Open))
            {
                BinaryReader r = new BinaryReader(fs);
                r.BaseStream.Seek(offset, SeekOrigin.Begin);
                r.BaseStream.Seek(RootRecord.getFileSizeOffset(), SeekOrigin.Current);
                return (byte)(RootRecord.readFileSize(r) / parametrSize);
            }
        }
        public long findRecordOffset(string fullName)
        {
            using (FileStream fs = File.Open(volumePath, FileMode.Open))
            {
                BinaryReader r = new BinaryReader(fs);
                //смещаемся к нужному кластеру, ищем по name + extension
                r.BaseStream.Seek(rootDirPosition, SeekOrigin.Begin);
                //число файлов
                int recordCount = syperBlock.RecordCount;

                //считываем данные пока не нашли или не проверили все записи
                while (recordCount > 0)
                {
                    RootRecord record = new RootRecord(r);
                    //продолжаем цикл, если пустая запись о файле 
                    if (compareByteArray(record.Name, new byte[RootRecord.NameLength])) continue;
                    --recordCount;
                    //если полное имя совпадает
                    if (fullName.Equals(getFileName(record.Name, record.Extension)))
                    {
                        return r.BaseStream.Position - RootRecord.getSize();
                    }
                }
            }
            return -1;
        }
        public long findRecordPlace()
        {
            long plase;
            int rootDirCount = syperBlock.RootDirCount;
            if (rootDirCount == syperBlock.RecordCount) return -1;
            using (FileStream fs = File.Open(volumePath, FileMode.Open))
            {
                BinaryReader r = new BinaryReader(fs);
                //смещение на корневой каталог + 2 записи о файлах пользователей и групп
                r.BaseStream.Seek(rootDirPosition + RootRecord.getSize() * 2, SeekOrigin.Begin);

                //считываем данные пока не нашли место
                while (rootDirCount > 0)
                {
                    RootRecord record = new RootRecord(r);
                    if (record.FirstCluster == 0) break;
                    //продолжаем цикл, если не пустая запись 
                    --rootDirCount;
                }
                plase = r.BaseStream.Position - RootRecord.getSize();
                r.Close();
            }
            return plase;
        }
        public bool addRecord(RootRecord newRecord)
        {
            //записать в файл (в корневой каталог) 
           //получение номера записи 
              long recordPosition = findRecordPlace();
              if (recordPosition == -1) return false;
              using (FileStream fs = File.Open(volumePath, FileMode.Open))
              {
                  BinaryWriter w = new BinaryWriter(fs);
                  //число записей увеличится
                  ++syperBlock.RecordCount;
                  syperBlock.writeRecordCount(w);
                  //запись
                  w.BaseStream.Position = recordPosition;
                  newRecord.writeRecord(w);
                  return true;
              }
        }
        public bool removeRecord(long recordOffset)
        {
            using (FileStream fs = File.Open(volumePath, FileMode.Open))
            {
                //получение записи для удаления
                BinaryReader r = new BinaryReader(fs);
                r.BaseStream.Position = recordOffset;
                RootRecord removeRecord = new RootRecord(r);
                //если файл системный
                //или нет разрешения на запись
                if (!checkWriteAccess(removeRecord)) return false;

                BinaryWriter w = new BinaryWriter(fs);
                int nextCluster = removeRecord.FirstCluster;
                //очистили в fat
                do
                {
                    r.BaseStream.Seek(SyperBlock.getSize() + nextCluster * sizeof(int),
                        SeekOrigin.Begin);
                    nextCluster = r.ReadInt32();
                    //очистили
                    r.BaseStream.Seek(-sizeof(int), SeekOrigin.Current);
                    w.Write(0);
                    ++syperBlock.FreeClustersCount;
                } while (nextCluster != -1);
                //очистить запись в корневом каталоге
                w.BaseStream.Position = recordOffset;
                for (int i = 0; i < RootRecord.getSize(); i++)
                {
                    w.BaseStream.WriteByte(0);
                }
                --syperBlock.RecordCount;
                syperBlock.writeSB(w);
                return true;
            }
        }
        
        public bool moveRecord(long recordOffset, byte[] fullByteName)
        {
            using (FileStream fs = File.Open(volumePath, FileMode.Open))
            {
                //получение записи для удаления
                BinaryReader r = new BinaryReader(fs);
                r.BaseStream.Position = recordOffset;
                RootRecord removeRecord = new RootRecord(r);
                //если файл системный
                //или нет разрешения на запись
                if (!checkWriteAccess(removeRecord)) return false;
                BinaryWriter w = new BinaryWriter(fs);
                w.Write(fullByteName);
                return true;
            }
        }
        public UserInfo findUser(string login)
        {
            byte[] name = alignName(login, UserInfo.LoginLength);

            if (!File.Exists(volumePath)) return null;
            using (FileStream fs = File.Open(volumePath, FileMode.Open))
            {
                BinaryReader r = new BinaryReader(fs);
                //смещаемся к нужному кластеру, ищем по login
                r.BaseStream.Seek(dataPosition, SeekOrigin.Begin);
                //число пользователей
                int uCount = userCount;

                //считываем данные пока не нашли или не дошли до конца
                while (uCount > 0)
                {
                    UserInfo findUser = new UserInfo(r);
                    //продолжаем цикл, если пустая запись о пользователе 
                    if (compareByteArray(findUser.Login, new byte[UserInfo.LoginLength])) continue;
                    --uCount;
                    if (compareByteArray(findUser.Login, name))
                    {
                        return findUser;
                    }
                }
            }
            return null;
        }
        public long findUserPlace()
        {
            long plase;
            int maxCount = userMaxCount;
            if (maxCount == userCount) return -1;
            using (FileStream fs = File.Open(volumePath, FileMode.Open))
            {
                BinaryReader r = new BinaryReader(fs);
                //смещение на данные (файл пользователей)
                r.BaseStream.Seek(dataPosition, SeekOrigin.Begin);

                //считываем данные пока не нашли место
                while (maxCount > 0)
                {
                    UserInfo findUser = new UserInfo(r);
                    if (FileSystem.compareByteArray(findUser.Login, new byte[UserInfo.LoginLength])) break;
                    //продолжаем цикл, если не пустая запись 
                    --maxCount;
                }
                plase = r.BaseStream.Position - UserInfo.getSize();
            }
            return plase;
        }
        public void removeUser(byte uid)
        {
            DateTime date = DateTime.Now;
            if (uid == 0 || user.UID != 0) return;
            //удалить пользователя с выбранным UID
            using (FileStream fs = File.Open(volumePath, FileMode.Open))
            {
                BinaryReader r = new BinaryReader(fs);
                byte uCount = userCount;
                r.BaseStream.Seek(dataPosition, SeekOrigin.Begin);
                //считываем данные пока не нашли или не дошли до конца
                while (uCount > 0)
                {
                    UserInfo user = new UserInfo(r);
                    //продолжаем цикл, если пустая запись о пользователе 
                    if (compareByteArray(user.Login, new byte[UserInfo.LoginLength])) continue;
                    --uCount;
                    //когда нашли
                    if (user.UID == uid)
                    {
                        fs.Seek(- UserInfo.getSize(), SeekOrigin.Current);
                        //очистка записи
                        for (int i = 0; i < UserInfo.getSize(); i++)
                        {
                           fs.WriteByte(0);
                        }
                        break;
                    }
                }
                //уменьшить размер файла пользователей
                --userCount;

                fs.Seek(rootDirPosition + RootRecord.getFileSizeOffset(), SeekOrigin.Begin);
                BinaryWriter w = new BinaryWriter(fs);
                RootRecord.writeFileSize(w, userCount * UserInfo.getSize());
                //дата изменения
                w.BaseStream.Seek(sizeof(long), SeekOrigin.Current);
                w.Write(date.ToBinary());

                //файлы пользователя => файлы root
                int recordCount = syperBlock.RecordCount;
                w.BaseStream.Seek(rootDirPosition, SeekOrigin.Begin);
                //считываем данные пока не проверили все записи
                while (recordCount > 0)
                {
                    RootRecord record = new RootRecord(r);
                    //продолжаем цикл, если пустая запись о файле 
                    if (compareByteArray(record.Name, new byte[RootRecord.NameLength])) continue;
                    --recordCount;
                    //если UID совпадает
                    if (record.UID == uid)
                    {
                        w.BaseStream.Seek(-RootRecord.getSize(), SeekOrigin.Current);
                        record.UID = 0;
                        //record.ChangeDate = date;
                        record.writeRecord(w);
                        //w.Write(record.UID);
                    }
                }

            }
        }
        public bool addUser(byte guid, string login, string password)
        {
            DateTime date = DateTime.Now;
            //находим место для записи о пользователе
            long userPosition = findUserPlace();
            if (userPosition == -1) return false;
            byte uid = (byte)((userPosition - dataPosition) / UserInfo.getSize());
            //создаем запись
            UserInfo newUser = new UserInfo(uid, guid, login, getSHA256(password));
            //смещение на позицию и запись в файл
            using (FileStream fs = File.Open(volumePath, FileMode.Open))
            {
                BinaryWriter w = new BinaryWriter(fs);
                //число записей увеличится
                ++userCount;
                //изменяем размер в файле пользователей
                w.BaseStream.Seek(rootDirPosition + RootRecord.getFileSizeOffset(), SeekOrigin.Begin);
                RootRecord.writeFileSize(w, userCount * UserInfo.getSize());
                //дата изменения
                w.BaseStream.Seek(sizeof(long), SeekOrigin.Current);
                w.Write(date.ToBinary());

                //запись
                w.BaseStream.Position = userPosition;
                newUser.writeUserInfo(w);
                return true;
            }
            
        }
        public bool addGroup(string groupName)
        {
            DateTime date = DateTime.Now;
            byte[] name = alignName(groupName, GroupInfo.NameLength);
            if (groupMaxCount == groupCount) return false;
            //проверка существования
            using (FileStream fs = File.Open(volumePath, FileMode.Open))
            {
                BinaryReader r = new BinaryReader(fs);
                //смещаемся к нужному кластеру
                r.BaseStream.Seek(dataPosition + syperBlock.ClusterSize, SeekOrigin.Begin);
                byte gCount = groupCount;
                //считываем данные пока не нашли или не проверили все
                while (gCount > 0)
                {
                    GroupInfo group = new GroupInfo(r);
                    if (compareByteArray(group.Name, name))
                    {
                        return false;
                    }
                    --gCount;
                }
                BinaryWriter w = new BinaryWriter(fs);
                w.BaseStream.Position = dataPosition +
                    syperBlock.ClusterSize +
                    groupCount * GroupInfo.getSize();
                //запись группы
                GroupInfo newGroup = new GroupInfo(groupCount, groupName);
                ++groupCount;
                newGroup.writeGroupInfo(w);

                //изменение размера записи в файле групп
                w.BaseStream.Seek(rootDirPosition + RootRecord.getSize() + RootRecord.getFileSizeOffset(), SeekOrigin.Begin);
                RootRecord.writeFileSize(w, groupCount * GroupInfo.getSize());
                w.BaseStream.Seek(sizeof(long), SeekOrigin.Current);
                w.Write(date.ToBinary());
                return true;
            }
        }
        public byte[] readCluster(BinaryReader r, ref uint fileSize, int cluster)
        {
            if (fileSize <= 0) return new byte[0];
            int size = (int)Math.Min(fileSize, SB.ClusterSize);
            fileSize -= (uint)size;
            //сместились на кластер с данными
            r.BaseStream.Seek(SB.FatByteSize + cluster * SB.ClusterSize, SeekOrigin.Begin);
            return r.ReadBytes(size);
        }
        public void removeClusters(int cluster, int clusterCount)
        {
            using (FileStream fs = File.Open(volumePath, FileMode.Open))
            {
                BinaryReader r = new BinaryReader(fs);
                while (clusterCount > 0)
                {
                    r.BaseStream.Seek(SyperBlock.getSize() + cluster * sizeof(int),
                        SeekOrigin.Begin);
                    //считываем следующий
                    cluster = r.ReadInt32();
                    //если удаление не нужно (кластеров меньше, чем задано)
                    if (cluster == -1) return;
                    clusterCount--;
                }
                //long offset = r.BaseStream.Position - sizeof(int);
                BinaryWriter w = new BinaryWriter(fs);
                w.BaseStream.Seek(-sizeof(int), SeekOrigin.Current);
                w.Write(-1);
                //очистим в fat
                do
                {
                    r.BaseStream.Seek(SyperBlock.getSize() + cluster * sizeof(int),
                        SeekOrigin.Begin);
                    cluster = r.ReadInt32();
                    //очистили
                    r.BaseStream.Seek(-sizeof(int), SeekOrigin.Current);
                    w.Write(0);
                    ++syperBlock.FreeClustersCount;
                } while (cluster != -1);
                
                syperBlock.writeSB(w);
            }
        }
        public void addClurters(int cluster, int addClustersCount)
        {
            long offset;
            using (FileStream fs = File.Open(volumePath, FileMode.Open))
            {
                BinaryReader r = new BinaryReader(fs);
                do
                {
                    r.BaseStream.Seek(SyperBlock.getSize() + cluster * sizeof(int),
                        SeekOrigin.Begin);
                    //считываем следующий
                    cluster = r.ReadInt32();
                } while (cluster != -1);
                //смещение в fat до последнего кластера файла
                offset = r.BaseStream.Position - sizeof(int);
            }

            while (true)
            {
                --addClustersCount;
                
                int nextCluster = getFreeCluster();
                using (FileStream fs = File.Open(volumePath, FileMode.Open))
                {
                    BinaryWriter w = new BinaryWriter(fs);
                    w.BaseStream.Seek(offset, SeekOrigin.Begin);
                    w.Write(nextCluster);
                    if (addClustersCount == 0) break;
                    //смещение к следующему
                    offset = SyperBlock.getSize() + nextCluster * sizeof(int);
                }
            }
        }

        //форматирование
        public static bool createFileSystem(string filePath, SyperBlock syperBlock, UserInfo admin)
        {
            if (!File.Exists(filePath)) return false;
            using (FileStream fs = File.Open(filePath, FileMode.Open)) {
                BinaryWriter w = new BinaryWriter(fs);
                //запись данных суперблока
                syperBlock.writeSB(w);

                //запись fat
                //информация в fat о служебных блоках (суперблок, корневой каталог) 
                //и файлах (пользователи, группы)
                for (int i = 0; i < syperBlock.SystemClusters; i++) w.Write(-1);
                for (int i = syperBlock.SystemClusters; i < syperBlock.FatClusterCount; i++) w.Write(0);

                //запись корневого каталога
                BitArray rights = new BitArray(16, false);
                rights[10] = rights[11] = true;
                DateTime dateTime = DateTime.Now;
                RootRecord rootRecord = new RootRecord("?usersInfo", "",
                    rights, 0, 0, (uint)UserInfo.getSize(), dateTime, dateTime, 1, 2);

                rootRecord.writeRecord(w);
                rootRecord = new RootRecord("?groupsInfo", "", rights, 0, 0,
                    (uint)GroupInfo.getSize(), dateTime, dateTime, 1, 3);
                rootRecord.writeRecord(w);

                //очистка оставшихся записей 
                for (int i = 0; i < syperBlock.RootDirSize - 2 * RootRecord.getSize(); i++)
                {
                    w.BaseStream.WriteByte(0);
                }
                
                //запись данных пользователей (3-й кластер в fat)
                admin.writeUserInfo(w);
                
                //смещение на следующий кластер
                w.BaseStream.Seek(syperBlock.ClusterSize - UserInfo.getSize(), SeekOrigin.Current);
                //запись данных групп (4-й кластер в fat)
                GroupInfo group = new GroupInfo(0, "admin");
                group.writeGroupInfo(w);
            }
            return true;
            
        }
        public bool checkWriteAccess(RootRecord record)
        {
            if (record.Rights[11]) return false;
            if (user.UID == 0) return true;
            bool u = (record.UID == user.UID);
            bool g = (record.GUID == user.GUID);
            bool wu = record.Rights[1]; //запись владельцем
            bool wg = record.Rights[4]; //запись группой
            bool wa = record.Rights[7]; //запись другими
            if (u) return wu;
            if (g) return wg;
            return wa;
        }
        public bool checkReadAccess(RootRecord record)
        {
            if (record.Rights[11]) return false;
            if (user.UID == 0) return true;
            bool u = (record.UID == user.UID);
            bool g = (record.GUID == user.GUID);
            bool ru = record.Rights[0]; //чтение владельцем
            bool rg = record.Rights[3]; //чтение группой
            bool ra = record.Rights[6]; //чтение другими
            if (u) return ru;
            if (g) return rg;
            return ra;
        }
        public static byte[] getSHA256(string password)
        {
            SHA256 mySHA256 = SHA256.Create();
            byte[] hash = mySHA256.ComputeHash(System.Text.Encoding.Default.GetBytes(password));
            return hash;
        }
        public static byte[] alignName(string name, int align)
        {
            byte[] correctName = new byte[align];
            int min = Math.Min(align, name.Length);
            byte[] tmp = Encoding.Default.GetBytes(name.ToCharArray(), 0, min);
            for (int i = 0; i < min; i++)
            {
                correctName[i] = tmp[i];
            }
            return correctName;
        }
        public static bool compareByteArray(byte [] a, byte [] b)
        {
            if (a.Length != b.Length) return false;
            for(int i = 0; i < a.Length; i++)
            {
                if (a[i] != b[i]) return false;
            }
            return true;
        }
        /*public List<string> getFileList(bool withHidden) 
        {
            List<string> files = new List<string>();
            if (!File.Exists(volumePath)) return null;
            using (FileStream fs = File.Open(volumePath, FileMode.Open))
            {
                BinaryReader r = new BinaryReader(fs);
                //смещаемся к корневому каталогу
                r.BaseStream.Seek(rootDirPosition, SeekOrigin.Begin);
                //число записей корневого
                int recordCount = syperBlock.RecordCount;

                //считываем данные пока не проверили все записи
                while (recordCount > 0)
                {
                    RootRecord record = new RootRecord(r);
                    //продолжаем цикл, если пустая запись 
                    if (record.FirstCluster == 0) continue;
                    //скрытый ли файл и нужно ли его отображать?
                    --recordCount;
                    if (record.Rights[10] && !withHidden) continue;
                    //ЧТО С СИСТЕМНЫМИ?

                    //добавляем полное название файла
                    files.Add(getFileName(record.Name, record.Extension));
                }
            }
            return files;
        }*/
        public int getFreeCluster()
        {
            return syperBlock.giveFreeCluster();
        }
        public static string getFileName(byte[] name, byte[] extension)
        {

            string fullName = trimString(name);
            string ex = trimString(extension);
            if (ex.Length != 0) fullName += "." + ex;
            return fullName;
        }
        //получение строки из выровненного имени
        public static string trimString(byte[] name)
        {
            int length = name.Length;
            for (; length > 0; length--)
            {
                if (name[length - 1] != 0) break;
            }
            
            return Encoding.Default.GetString(name).Substring(0, length);
        }

    }
}
