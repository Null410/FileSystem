using System;
using System.IO;
using System.Windows.Forms;

namespace FileSystem
{
    public partial class Users : Form
    {
        FileSystem FS;
        byte guid;
        public Users(FileSystem fileSystem)
        {
            InitializeComponent();
            login_tb.MaxLength = UserInfo.LoginLength;
            FS = fileSystem;
            setParameters();
            checkRoot();
        }

        private void setParameters()
        {
            login_tb.Clear();
            password_tb.Clear();
            user_info_l.Text = "Возможно добавить пользователей: " 
                + (FS.UserMaxCount - FS.UserCount);
            uid_cb.Items.Clear();
            guid_cb.Items.Clear();
            dataGridView1.Rows.Clear();
            dataGridView1.Rows.Add(FS.UserCount);
            //считать из файла пользователей и добавить информацию
            using (FileStream fs = File.Open(FS.VolumePath, FileMode.Open))
            {
                BinaryReader r = new BinaryReader(fs);
                //смещение до файла пользовательской информации
                r.BaseStream.Seek(FS.DataPosition, SeekOrigin.Begin);
                byte Count = FS.UserCount;
                while (Count > 0)
                {
                    int i = FS.UserCount - Count;
                    UserInfo user = new UserInfo(r);
                    //продолжаем цикл, если пустая запись
                    if (FileSystem.compareByteArray(user.Login, new byte[UserInfo.LoginLength])) continue;
                    //записываем информацию
                    if (user.UID != 0) uid_cb.Items.Add(user.UID);
                    dataGridView1[0, i].Value = user.UID;
                    dataGridView1[1, i].Value = user.GUID;
                    dataGridView1[2, i].Value = System.Text.Encoding.Default.GetString(user.Login);
                    --Count;
                }
                //смещение до файла групп
                r.BaseStream.Seek(FS.DataPosition + FS.SB.ClusterSize, SeekOrigin.Begin);
                Count = FS.GroupCount;
                while (Count > 0)
                {
                    GroupInfo group = new GroupInfo(r);
                    //группы не удаляются => записи распологаются последовательно
                    //записываем информацию
                    guid_cb.Items.Add(group.GUID);
                    --Count;
                }
            }
            guid_cb.SelectedIndex = 0;
            if (uid_cb.Items.Count == 0)
            {
                remove_btn.Enabled = false;
            }
            else
            {
                remove_btn.Enabled = true;
                uid_cb.SelectedIndex = 0;
            }
        }

        private void checkRoot()
        {
            if (FS.User.UID == 0) return;
            //иначе удалить панель
            splitContainer1.Panel2Collapsed = true;
        }
        public byte ReturnUserCount { get; set; }

        private void add_btn_Click(object sender, EventArgs e)
        {
            if (!checkAdd()) return;
            guid = byte.Parse(guid_cb.Text);
            FS.addUser(guid, login_tb.Text, password_tb.Text);
            setParameters();
        }

        private void login_tb_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = CreateVolume.checkKey(e.KeyChar);
        }

        private void password_tb_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = CreateVolume.checkKey(e.KeyChar);
        }

        private bool checkAdd()
        {
            if (FS.UserMaxCount == FS.UserCount)
            {
                MessageBox.Show("Создано максимально возможное число пользователей!",
                   "Ошибка",
                   MessageBoxButtons.OK,
                   MessageBoxIcon.Error);
                return false;
            }

            if (login_tb.Text.Length == 0)
            {
                MessageBox.Show("Введите логин пользователя!",
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return false;
            }

            if (password_tb.Text.Length < 5)
            {
                MessageBox.Show("Пароль должен содержать не менее 5 символов!",
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return false;
            }

            //проверка на существование пользователя с таким именем
            if (FS.findUser(login_tb.Text) != null)
            {
                MessageBox.Show("Пользователь с даным логином уже существует!",
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return false;
            } 

            return true;
        }

        private void uid_cb_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = true;
        }

        private void guid_cb_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = true;
        }

        private void Users_FormClosing(object sender, FormClosingEventArgs e)
        {
            ReturnUserCount = FS.UserCount;
            DialogResult = DialogResult.OK;
        }

        private void remove_btn_Click(object sender, EventArgs e)
        {
            //удалить пользователя с выбранным UID
            FS.removeUser((byte)uid_cb.SelectedItem);
            setParameters();
        }
    }
}
