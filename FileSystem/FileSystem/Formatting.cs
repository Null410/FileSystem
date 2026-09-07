using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;

namespace FileSystem
{
    public partial class Formatting : Form
    {
        string volumeName;
        static int k;
        UserInfo user;
        public Formatting(string volume, UserInfo userInfo)
        {
            InitializeComponent();
            volumeName = volume;
            user = userInfo;
            this.volume_name_tb.Text = volume;
            k = 0;
        }

        private bool checkArg()
        {
            if (admin_password_tb.Text.Length < 5 ||
                admin_login_tb.Text.Length == 0)
            {
                return false;
            }
            if (!FileSystem.compareByteArray(FileSystem.getSHA256(admin_password_tb.Text), 
                user.Password)) return false;
            return true;
        }

        private void admin_login_tb_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = CreateVolume.checkKey(e.KeyChar);
        }

        private void admin_password_tb_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = CreateVolume.checkKey(e.KeyChar);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (!checkArg())
            {
                MessageBox.Show("Неверный логин или пароль администратора!",
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            int volumeMbSize = (int)volume_size_ud.Value;
            ushort clusterSize = (ushort)clucter_size_ud.Value;
            //объект класса суперблока
            SyperBlock syperBlock = new SyperBlock(clusterSize, volumeMbSize);
            //создаем файл нужного размера
            using (var fs = new FileStream(volumeName, FileMode.Create))
            {
                fs.SetLength(volumeMbSize * 1024 * 1024);
                fs.Close();
            }
            FileSystem.createFileSystem(volumeName, syperBlock, user);
            DialogResult = DialogResult.OK;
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
