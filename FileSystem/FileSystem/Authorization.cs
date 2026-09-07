using System;
using System.IO;
using System.Windows.Forms;

namespace FileSystem
{
    public partial class Authorization : Form
    {
        string path;
        FileSystem FS;
        public Authorization(string path)
        {
            InitializeComponent();
            this.Text = "Вход в систему: " + path;
            if (!File.Exists(path)) Close();
            this.path = path;
            FS = new FileSystem(path);
            login_tb.MaxLength = UserInfo.LoginLength;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            bool incorrect = password_tb.Text.Length < 5 || login_tb.Text.Length == 0;
            if (incorrect || !enterSystem(login_tb.Text, password_tb.Text))
            {
                MessageBox.Show("Проверьте данные и повторите попытку!",
                    "Ошибка авторизации",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }
            login_tb.Clear();
            password_tb.Clear();
            this.Hide();
            new SystemForm(FS).ShowDialog();
            this.Show();

        }

        private bool enterSystem(string login, string password)
        {
            
            //находим пользователя
            UserInfo user = FS.findUser(login);
            //если пользователь не существует выходим
            if (user == null) return false;
            //если пользователь существует, проверяем данные
            //FileSystem.alignName(password, UserInfo.PasswordLength)
            byte[] pas = FileSystem.getSHA256(password);
            if (FileSystem.compareByteArray(user.Password, pas))
            {
                FS.User = user;
                return true;
            }
            return false;
        }

        private void login_tb_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = CreateVolume.checkKey(e.KeyChar);
        }

        private void password_tb_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = CreateVolume.checkKey(e.KeyChar);
        }
    }
}
