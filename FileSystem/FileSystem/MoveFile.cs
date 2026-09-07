using System;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace FileSystem
{
    public partial class MoveFile : Form
    {
        FileSystem FS;
        RootRecord currentRecord;
        long recordOffset;

        public MoveFile(FileSystem fileSystem, RootRecord record, long offset)
        {
            InitializeComponent();
            name_tb.MaxLength = RootRecord.NameLength;
            extension_tb.MaxLength = RootRecord.ExtensionLength;
            this.FS = fileSystem;
            currentRecord = record;
            recordOffset = offset;
            setParametrs();
        }

        public SyperBlock ReturnSB { get; set; }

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
            //проверка: поменялось ли что-то
            byte[] newName = FileSystem.alignName(name, RootRecord.NameLength);
            byte[] newExt = FileSystem.alignName(extension_tb.Text, RootRecord.ExtensionLength);
            if (FileSystem.compareByteArray(newName, currentRecord.Name) &&
                FileSystem.compareByteArray(newExt, currentRecord.Extension))
            {
                DialogResult = DialogResult.Cancel;
                Close();
                return;
            }

            long recOffset;
            if (extension_tb.Text.Length != 0)
                recOffset = FS.findRecordOffset(name_tb.Text + "." + extension_tb.Text);
            else recOffset = FS.findRecordOffset(name_tb.Text);
            

            //проверка наличия файла с таким полным именем! (имя + расширение)
            if (recOffset != -1)
            {
                DialogResult dr = MessageBox.Show("Файл уже существует! Заменить файл?",
                   "Ошибка",
                   MessageBoxButtons.YesNo,
                   MessageBoxIcon.Warning);

                if (dr == DialogResult.No) return;
                if (dr == DialogResult.Yes)
                {
                    //заменить файл (+ проверка доступа на запись)
                    if (!FS.removeRecord(recOffset))
                    {
                        MessageBox.Show("Недостаточно прав для замены файла!",
                            "Ошибка",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);
                        return;
                    }
                    //если произошло изменение вернуть SB
                    DialogResult = DialogResult.Yes;
                    ReturnSB = FS.SB;
                }
            }
            DialogResult = DialogResult.OK;
            currentRecord.Name = newName;
            currentRecord.Extension = newExt;

            using (FileStream fs = File.Open(FS.VolumePath, FileMode.Open))
            {
                BinaryWriter w = new BinaryWriter(fs);
                w.BaseStream.Seek(recordOffset, SeekOrigin.Begin);
                currentRecord.writeRecord(w);
            }
            Close();
        }
        
        private void setParametrs()
        {
            name_tb.Text = FileSystem.trimString(currentRecord.Name);
            extension_tb.Text = FileSystem.trimString(currentRecord.Extension);
            this.Text = "Перемещение файла: " +
                FileSystem.getFileName(currentRecord.Name, currentRecord.Extension);
        }

    }
}
