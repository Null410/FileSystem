using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;

namespace FileSystem
{
    public partial class CreateVolume : Form
    {
        string volumesPath;
        static int k;
        public CreateVolume(string path)
        {
            InitializeComponent();
            volumesPath = path;
            k = 0;
        }
        static public bool checkKey(char key)
        {
            bool isDigit = Char.IsDigit(key);
            bool isLetter = (key >= 65 && key <= 90) || (key >= 97 && key <= 122);
            bool isBackSpase = (key == 8);
            if (isDigit || isLetter || isBackSpase) return false;
            return true;
        }
        private bool checkArg()
        {
            if (admin_password_tb.Text.Length < 5)
            {
                MessageBox.Show("Пароль должен содержать не менее 5 символов!",
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return false;
            }
            if (volume_name_tb.Text.Length == 0 || admin_login_tb.Text.Length == 0)
            {
                MessageBox.Show("Заполните все поля!",
                    "Ошибка", 
                    MessageBoxButtons.OK, 
                    MessageBoxIcon.Error);
                return false;
            }
            return true;
        }
        private void volume_name_tb_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = checkKey(e.KeyChar);
        }

        private void admin_login_tb_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = checkKey(e.KeyChar);
        }

        private void admin_password_tb_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = checkKey(e.KeyChar);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (!checkArg()) return;
            //создание тома если такого не существует
            List<string> volumes = new List<string>();
            using (var fs = new FileStream(volumesPath, FileMode.OpenOrCreate))
            //считываем томы из файла
            using (StreamReader sr = new StreamReader(fs))
            {
                string path = sr.ReadLine();
                while (path != null)
                {
                    //добавляем в list, если файлы существуют
                    if (File.Exists(path) && !volumes.Contains(path)) volumes.Add(path);
                    path = sr.ReadLine();
                }
            }

            string volumeName = volume_name_tb.Text;
            if (volumes.Contains(volumeName))
            {
                MessageBox.Show("Том с заданным названием уже существует!",
                   "Ошибка",
                   MessageBoxButtons.OK,
                   MessageBoxIcon.Error);
                return;
            }

            int volumeMbSize = (int)volume_size_ud.Value;

            //создаем файл нужного размера
            using (var fs1 = new FileStream(volumeName, FileMode.Create))
            {
                fs1.SetLength(volumeMbSize * 1024 * 1024);
                fs1.Close();
            }

            //запись данных в файл (класс FileSystem)
            ushort clusterSize = (ushort)clucter_size_ud.Value;
            //объект класса суперблока
            SyperBlock syperBlock = new SyperBlock(clusterSize, volumeMbSize);
            //получаем хеш пароля
            byte[] hashPassword = FileSystem.getSHA256(admin_password_tb.Text);
            //объект класса с данными администратора
            UserInfo userInfo = new UserInfo(0, 0, admin_login_tb.Text, hashPassword);
            
            FileSystem.createFileSystem(volumeName, syperBlock, userInfo);

            //добавляем запись о томе в файл
            File.AppendAllText(volumesPath, volumeName + "\n");
            Close();
        }

        private void clucter_size_ud_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = true;
        }

        private void clucter_size_ud_ValueChanged(object sender, EventArgs e)
        {
            ushort size = (ushort)clucter_size_ud.Value;
            if (size % 512 == 0) return;
            bool isUp = (size - 1) % 512 == 0;
            if (isUp)
            {
                ++k;
                clucter_size_ud.Value = (decimal)(512 * Math.Pow(2, k));
                return;
            }
            --k;
            clucter_size_ud.Value = (decimal)(512 * Math.Pow(2, k));
        }
    }
}
