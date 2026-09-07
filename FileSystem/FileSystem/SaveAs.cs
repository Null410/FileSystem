using System;
using System.Linq;
using System.Windows.Forms;

namespace FileSystem
{
    public partial class SaveAs : Form
    {
        FileSystem FS;

        public SaveAs(FileSystem fileSystem)
        {
            InitializeComponent();
            name_tb.MaxLength = RootRecord.NameLength;
            extension_tb.MaxLength = RootRecord.ExtensionLength;
            this.FS = fileSystem;
        }

        public string ReturnName { get; set; }
        public string ReturnEx { get; set; }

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
            string name = name_tb.Text.Trim();
            name_tb.Text = name;
            if (name.Length == 0)
            {
                MessageBox.Show("Неверный путь. Введите имя файла!",
                   "Ошибка",
                   MessageBoxButtons.OK,
                   MessageBoxIcon.Error);
                return;
            }
            
            long recOffset;
            if (extension_tb.Text.Length != 0)
                recOffset = FS.findRecordOffset(name_tb.Text + "." + extension_tb.Text);
            else recOffset = FS.findRecordOffset(name_tb.Text);
            
            //проверка наличия файла с таким полным именем! (имя + расширение)
            if (recOffset != -1)
            {
                DialogResult dr = MessageBox.Show("Файл уже существует!",
                   "Ошибка",
                   MessageBoxButtons.OK,
                   MessageBoxIcon.Error);
                return;
               
            }

            DialogResult = DialogResult.OK;
            ReturnName = name;
            ReturnEx = extension_tb.Text;
            Close();
        }

    }
}
