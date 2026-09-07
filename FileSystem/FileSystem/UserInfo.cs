using System.IO;

namespace FileSystem
{
    public class UserInfo
    {
        //выровнено но 64
        byte uid;
        byte guid;
        byte[] login;
        byte[] password;

        const int loginLength = 30;
        const int passwordLength = 32;
        const int size = sizeof(byte) +
                sizeof(byte) +
                sizeof(byte) * loginLength +
                sizeof(byte) * passwordLength;
        public UserInfo(byte UID, byte GUID, string login, byte[] password)
        {
            this.login = FileSystem.alignName(login, loginLength);
            this.password = password;
            this.uid = UID;
            this.guid = GUID;
        }

        public byte UID { get { return uid; } }
        public byte GUID { get { return guid; } set { guid = value; } }
        public byte[] Login { get { return login; } }
        public byte[] Password { get { return password; } set { password = value; } }
         
        public static int LoginLength { get { return loginLength; } }
        public static int PasswordLength { get { return passwordLength; } }
        static public int getSize()
        {
             return size;
        }

        public UserInfo(BinaryReader r)
        {
            uid = r.ReadByte();
            guid = r.ReadByte();
            login = r.ReadBytes(sizeof(byte) * loginLength);
            password = r.ReadBytes(sizeof(byte) * passwordLength);
        }

        public void writeUserInfo(BinaryWriter w)
        {
            w.Write(uid);
            w.Write(guid);
            w.Write(login);
            w.Write(password);
        }

    }
}
