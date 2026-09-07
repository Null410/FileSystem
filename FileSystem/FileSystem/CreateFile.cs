using System;
using System.Collections;
using System.Linq;
using System.Windows.Forms;

namespace FileSystem
{
    public partial class CreateFile : Form
    {
        BitArray rights;
        FileSystem FS;
        int cluster;
        public CreateFile(FileSystem fileSystem)
        {
            InitializeComponent();
            name_tb.MaxLength = RootRecord.NameLength;
            extension_tb.MaxLength = RootRecord.ExtensionLength;
            this.FS = fileSystem;
            rights = new BitArray(16, false);
            setCreateParametrs();
        }

        public SyperBlock ReturnSB { get; set; }

        private void setCreateParametrs()
        {
            uid_tb.Text = Convert.ToString(FS.User.UID);
            guid_tb.Text = Convert.ToString(FS.User.GUID);
            size_tb.Text = "0";
            string date = DateTime.Now.ToString();
            create_tb.Text = date;
            change_tb.Text = date;
        }


        private void name_tb_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = true;
            if ("./?<>*|\\".Contains(e.KeyChar)) return;
            e.Handled = false;
        }

        //пробелы и латиница
        private void extension_tb_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = true;
            bool isLetter = (e.KeyChar >= 65 && e.KeyChar <= 90) || (e.KeyChar >= 97 && e.KeyChar <= 122);
            bool isBackSpase = (e.KeyChar == 8);
            if (isLetter || isBackSpase) e.Handled = false;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            long recordOffset;
            string name = name_tb.Text.Trim();
            name_tb.Text = name;
            if (name.Length == 0)
            {
                MessageBox.Show("Следует ввести имя файла!",
                   "Ошибка",
                   MessageBoxButtons.OK,
                   MessageBoxIcon.Error);
                return;
            }
            if (extension_tb.Text.Length != 0)
                recordOffset = FS.findRecordOffset(name + "." + extension_tb.Text);
                else recordOffset = FS.findRecordOffset(name);
                        
            //проверка наличия файла с таким полным именем! (имя + расширение)
            if (recordOffset != -1)
            {
                MessageBox.Show("Файл с заданным именем уже существует!",
                   "Ошибка",
                   MessageBoxButtons.OK,
                   MessageBoxIcon.Error);
                return;
            }

            cluster = FS.getFreeCluster();
            //создаём RootRecord
            getRigths();
            RootRecord newRecord = new RootRecord(name_tb.Text, extension_tb.Text,
                rights, FS.User.UID, FS.User.GUID, 0, DateTime.Now, 
                DateTime.Now, 1, cluster);

            FS.addRecord(newRecord);

            ReturnSB = FS.SB;
            DialogResult = DialogResult.OK;
            Close();
        }

        private void getRigths()
        {
            rights = new BitArray(16, false);
            rights[0] = ru_cb.Checked;
            rights[1] = wu_cb.Checked;
            rights[2] = xu_cb.Checked;

            rights[3] = rg_cb.Checked;
            rights[4] = wg_cb.Checked;
            rights[5] = xg_cb.Checked;

            rights[6] = ra_cb.Checked;
            rights[7] = wa_cb.Checked;
            rights[8] = xa_cb.Checked;

            rights[9] = read_only_cb.Checked;
            rights[10] = hidden_cb.Checked;

        }
    }
}
