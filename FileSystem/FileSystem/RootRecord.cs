using System;
using System.Collections;
using System.IO;

namespace FileSystem
{
    public class RootRecord
    {
        //выровнено до 64
        byte[] name;
        byte[] extension;
        BitArray rights = new BitArray(16);
        byte uid;
        byte guid;
        uint fileSize;
        DateTime createDate;
        DateTime changeDate;
        int clustersCount;
        int firstCluster;

        const int nameLength = 13; //27
        const int extensionLength = 5;
        const int size = sizeof(byte) * nameLength +
                sizeof(byte) * extensionLength +
                sizeof(byte) * 2 +
                sizeof(byte) +
                sizeof(byte) +
                sizeof(uint) +
                sizeof(long) +
                sizeof(long) +
                sizeof(int) +
                sizeof(int);
        public RootRecord(string name, string extension, BitArray rights, byte UID, byte GUID, uint fileSize,
            DateTime createDate, DateTime changeDate, int clustersCount, int firstCluster)
        {
            this.name = FileSystem.alignName(name, nameLength);
            this.extension = FileSystem.alignName(extension, extensionLength);
            this.rights = rights;
            this.uid = UID;
            this.guid = GUID;
            this.fileSize = fileSize;
            this.createDate = createDate;
            this.changeDate = changeDate;
            this.clustersCount = clustersCount;
            this.firstCluster = firstCluster;
        }

        public byte[] Name { get { return name; } set { name = value; } }
        public byte[] Extension { get { return extension; } set { extension = value; } }
        public BitArray Rights { get { return rights; } set { rights = value; } }
        public byte UID { get { return uid; } set { uid = value; } }
        public byte GUID { get { return guid; } set { guid = value; } }
        public uint FileSize { get { return fileSize; } set { fileSize = value; } }
        public DateTime CreateDate { get { return createDate; } }
        public DateTime ChangeDate { get { return changeDate; } set { changeDate = value; } }
        public int ClustersCount { get { return clustersCount; } set { clustersCount = value; } }
        public int FirstCluster { get { return firstCluster; } }

        static public int NameLength { get { return nameLength; } }
        static public int ExtensionLength { get { return extensionLength; } }

        static public int getSize()
        {
            return size;
        }

        static public int getFileSizeOffset()
        {
            int size = sizeof(byte) * nameLength +
                sizeof(byte) * extensionLength +
                sizeof(byte) * 2 +
                sizeof(byte) +
                sizeof(byte);
            return size;
        }



        static public uint readFileSize(BinaryReader r)
        {
            return r.ReadUInt32();
        }

        static public void writeFileSize(BinaryWriter w, int newSize)
        {
            w.Write((uint)newSize);
        }

        public RootRecord(BinaryReader r)
        {
            name = r.ReadBytes(sizeof(byte) * nameLength);
            extension = r.ReadBytes(sizeof(byte) * extensionLength);
            rights = new BitArray(r.ReadBytes(sizeof(byte) * 2));
            uid = r.ReadByte();
            guid = r.ReadByte();
            fileSize = r.ReadUInt32();
            createDate = DateTime.FromBinary(r.ReadInt64());
            changeDate = DateTime.FromBinary(r.ReadInt64());
            clustersCount = r.ReadInt32();
            firstCluster = r.ReadInt32();
        }

        public void writeRecord(BinaryWriter w)
        {
            w.Write(name);
            w.Write(extension);
            foreach(byte b in bitArrayToByteArray())
            {
                w.Write(b);
            }
            w.Write(uid);
            w.Write(guid);
            w.Write(fileSize);
            long date = createDate.ToBinary();
            w.Write(date);
            date = changeDate.ToBinary();
            w.Write(date);
            w.Write(clustersCount);
            w.Write(firstCluster); 
        }

        private byte[] bitArrayToByteArray()
        {
            byte[] byteArr = new byte[rights.Length / 8];
            rights.CopyTo(byteArr, 0);
            return byteArr;
        }


    }
}
