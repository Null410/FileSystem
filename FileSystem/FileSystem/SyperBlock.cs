using System.IO;

namespace FileSystem
{
    public class SyperBlock
    {
        static byte[] systemType;
        ushort clusterSize;
        int systemSize;
        int freeClustersCount;
        int[] freeClustersList;
        ushort recordCount;

        //2 кластера под суперблок и корневой + 2 кластера 
        //для фалов пользователей и групп
        const int systemClusters = 4; 
        const int freeClusters = 10;
        int firstFreeIndex;
        int fatByteSize;
        int fatClusterCount;
        int fatClusterSize;
        int rootDirSize;
        int rootDirCount;
        string volumePath;

        const int typeLength = 12;
        const int size = sizeof(byte) * typeLength +
                sizeof(ushort) +
                sizeof(int) +
                sizeof(int) +
                sizeof(int) * freeClusters +
                sizeof(ushort);

        public SyperBlock(string volumePath)
        {
            if (!File.Exists(volumePath)) return;
            //считываем суперблок
            using (FileStream fs = File.Open(volumePath, FileMode.Open))
            {
                BinaryReader r = new BinaryReader(fs);
                systemType = r.ReadBytes(sizeof(byte) * typeLength);
                clusterSize = r.ReadUInt16();
                systemSize = r.ReadInt32();
                freeClustersCount = r.ReadInt32();
                
                freeClustersList = new int[freeClusters];
                int i = 0;
                do
                {
                    freeClustersList[i] = r.ReadInt32();
                } while (freeClustersList[i++] == 0 && i < freeClusters);
                firstFreeIndex = i - 1;
                for(; i < freeClusters; i++)
                {
                    freeClustersList[i] = r.ReadInt32();
                }

                recordCount = r.ReadUInt16();
            }
            this.volumePath = volumePath;
            setDefaults();
        }
        public SyperBlock(ushort clusterSize, int systemMbSize)
        {
            systemType = FileSystem.alignName("MyFileSystem", typeLength);
            this.clusterSize = clusterSize;
            int systemByteSize = systemMbSize * 1024 * 1024;
            this.systemSize = systemByteSize / clusterSize;

            setDefaults();

            this.freeClustersCount = fatClusterCount - systemClusters;
            freeClustersList = new int[freeClusters];
            for (int i = 0; i < freeClusters; i++)
            {
                freeClustersList[i] = i + systemClusters;
            }
            recordCount = 2;
        }

        private void setDefaults()
        {
            //сколько кластеров будет в fat
            fatClusterCount = systemSize * clusterSize / (sizeof(int) + clusterSize);
            //сколько байт займет fat
            fatByteSize = fatClusterCount * sizeof(int);
            //сколько fat займёт в блоках
            fatClusterSize = getFatClusterSize();
            //сколько записей возможно в корневом
            rootDirSize = fatClusterCount * sizeof(int) + 2 * clusterSize - fatByteSize - SyperBlock.getSize();
            rootDirCount = rootDirSize / RootRecord.getSize();
        }

        public int getFatClusterSize()
        {
            int size = fatByteSize / clusterSize;
            if (fatByteSize % clusterSize != 0) ++size;
            return size;
        }

        public byte[] SystemType { get { return systemType; } }
        public ushort ClusterSize { get { return clusterSize; } }
        public int SystemSize { get { return systemSize; } }
        public int FreeClustersCount
        {
            get
            {
                return freeClustersCount;
            }
            set
            {
                freeClustersCount = value;
            }
        }
        public int[] FreeClustersList
        {
            get
            {
                return freeClustersList;
            }
        }
        public int SystemClusters { get { return systemClusters; } }
        public int FatClusterCount { get { return fatClusterCount; } }
        public int FatByteSize { get { return fatByteSize; } }
        public int FatClusterSize { get { return fatClusterSize; } }
        public int RootDirSize { get { return rootDirSize; } }
        public int RootDirCount { get { return rootDirCount; } }

        public ushort RecordCount { get { return recordCount; } set { recordCount = value; } }

        static public int getSize()
        {
             return size;
        }

        static public int getRecordCountOffset()
        {
            int size = getSize() - sizeof(ushort);
            return size;
        }


        public void writeSB(BinaryWriter w)
        {
            w.Seek(0, 0);
            w.Write(systemType);
            w.Write(clusterSize);
            w.Write(systemSize);
            w.Write(freeClustersCount);
            foreach (var cluster in freeClustersList)
            {
                w.Write(cluster);
            }
            w.Write(recordCount);
        }

        public void writeRecordCount(BinaryWriter w)
        {
            w.BaseStream.Seek(getRecordCountOffset(), SeekOrigin.Begin);
            w.Write(recordCount);
        }

        public int giveFreeCluster()
        {
            //если список пуст -> заполнить
            //если свободных кластеров нет 
            if (freeClustersCount == 0) return -1;
            
            if (firstFreeIndex == freeClusters)
                updateClusters();
            
            int cluster = freeClustersList[firstFreeIndex];
            freeClustersList[firstFreeIndex] = 0;
            ++firstFreeIndex;
            //уменьшаем число свободных кластеров
            --freeClustersCount;
            //записать в volumePath
            using (FileStream fs = File.Open(volumePath, FileMode.Open))
            {
                BinaryWriter w = new BinaryWriter(fs);
                writeSB(w);
                //пометить кластер в fat как занятый
                w.BaseStream.Seek(cluster * sizeof(int), SeekOrigin.Current);
                w.Write(-1);
            }
            return cluster;
        }

        private void updateClusters()
        {
            int i = 0;
            //если свободных кластеров в системе осталось меньше, чем можем запомнить,
            //нужно записывать со смещением
            if (freeClustersCount < freeClusters) i = freeClusters - freeClustersCount;
            firstFreeIndex = i;
            //открываем файл
            using (FileStream fs = File.Open(volumePath, FileMode.Open))
            {
                BinaryReader r = new BinaryReader(fs);
                //смещаемся к fat 
                r.BaseStream.Seek(getSize(), SeekOrigin.Begin);
                int fatIndex = 0;
                while (i < freeClusters)
                {
                    //проверяем кластер по fatIndex
                    //если свободен (значение = 0), добавляем
                    if (r.ReadInt32() == 0)
                    {
                        freeClustersList[i] = fatIndex;
                        ++i;
                    }
                    ++fatIndex;
                }               
            }
        }
    }
}
