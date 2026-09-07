using System.IO;

namespace FileSystem
{
    class GroupInfo
    {
        byte guid;
        byte[] name;

        const int nameLength = 15;
        const int size = sizeof(byte) +
                sizeof(byte) * nameLength;


        public GroupInfo(byte guid, string name)
        {
            this.guid = guid;
            this.name = FileSystem.alignName(name, nameLength);
        }
        public GroupInfo(BinaryReader r)
        {
            guid = r.ReadByte();
            name = r.ReadBytes(sizeof(byte) * nameLength);
        }

        public byte GUID { get { return guid; } }
        public byte[] Name { get { return name; } }

        static public int NameLength { get { return nameLength; } }

        public void setName(string name)
        {
            this.name = FileSystem.alignName(name, nameLength);
        }
        static public int getSize()
        {
            return size;
        }

        public void writeGroupInfo(BinaryWriter w)
        {
            w.Write(guid);
            w.Write(name);
        }
    }
}
