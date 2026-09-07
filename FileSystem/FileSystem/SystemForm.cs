using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace FileSystem
{

    public partial class SystemForm : Form
    {
        FileSystem fileSystem;
        ImageList imageList;
        public SystemForm(FileSystem FS)
        {
            InitializeComponent();
            fileSystem = FS;
            loadImage();
            setFileList();
        }

        private void loadImage()
        {
            imageList = new ImageList();
            byte size = 64;
            imageList.ImageSize = new Size(size, size);
            imageList.Images.Add(new Bitmap("default.png"));
            imageList.Images.Add(new Bitmap("hidden.png"));
            imageList.Images.Add(new Bitmap("system.png"));
            filesListView.LargeImageList = imageList;
            
        }

        private void setFileList()
        {
            filesListView.Items.Clear();
            bool withHidden = hideCheckBox.Checked;
            using (FileStream fs = File.Open(fileSystem.VolumePath, FileMode.Open))
            {
                BinaryReader r = new BinaryReader(fs);
                //смещаемся к корневому каталогу
                r.BaseStream.Seek(fileSystem.RootDirPosition, SeekOrigin.Begin);
                //число записей корневого
                int recordCount = fileSystem.SB.RecordCount;

                //считываем данные пока не проверили все записи
                while (recordCount > 0)
                {
                    RootRecord record = new RootRecord(r);
                    //продолжаем цикл, если пустая запись 
                    if (record.FirstCluster == 0) continue;
                    //скрытый ли файл и нужно ли его отображать?
                    --recordCount;
                    int imageIndex = 0;
                    if (record.Rights[10] && !withHidden) continue;

                    if (record.Rights[11]) imageIndex = 2;
                        else if (record.Rights[10]) imageIndex = 1;
                    //добавляем полное название файла
                    string file = FileSystem.getFileName(record.Name, record.Extension);
                    filesListView.Items.Add(file, imageIndex);
                }
            }

            int fileCount = Math.Min(fileSystem.SB.FreeClustersCount,
                fileSystem.SB.RootDirCount - fileSystem.SB.RecordCount);
            system_info_l.Text = "Свободно кластеров: " + fileSystem.SB.FreeClustersCount +
                "; Возможно создать файлов: " + fileCount;
        }

        private void hideCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            setFileList();
        }

        private void выходToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void открытьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //получить имя файла
            string fileName;
            if (filesListView.SelectedItems.Count == 0) return;
            fileName = filesListView.SelectedItems[0].Text;

            long recordOffset = fileSystem.findRecordOffset(fileName);
            if (recordOffset == -1) return;
            RootRecord openRecord;
            using (FileStream fs = File.Open(fileSystem.VolumePath, FileMode.Open))
            {
                BinaryReader r = new BinaryReader(fs);
                r.BaseStream.Seek(recordOffset, SeekOrigin.Begin);
                openRecord = new RootRecord(r);
            }
            //можно открыть если есть права на чтение
            if (!fileSystem.checkReadAccess(openRecord))
            {
                MessageBox.Show("Недостаточно прав для чтения файла!",
                   "Ошибка",
                   MessageBoxButtons.OK,
                   MessageBoxIcon.Error);
                return;
            }

            using (var form = new OpenFile(fileSystem, openRecord, recordOffset))
            {
                var result = form.ShowDialog();
                if (result != DialogResult.Cancel)
                {
                    fileSystem.SB = form.ReturnSB;
                    setFileList();
                }
            }

        }

        private void создатьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (fileSystem.SB.FreeClustersCount == 0 || 
                fileSystem.SB.RootDirCount == fileSystem.SB.RecordCount)
            {
                MessageBox.Show("Создано максимально возможное число файлов!",
                   "Ошибка",
                   MessageBoxButtons.OK,
                   MessageBoxIcon.Error);
                return;
            }

            using (var form = new CreateFile(fileSystem))
            {
                var result = form.ShowDialog();
                if (result == DialogResult.OK)
                {
                    fileSystem.SB = form.ReturnSB;
                    setFileList();
                }
            } 
        }

        private void пользователиToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (var form = new Users(fileSystem))
            {
                var result = form.ShowDialog();
                if (result == DialogResult.OK)
                {
                    fileSystem.UserCount = form.ReturnUserCount; 
                }
            }
        }

        private void группыToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (var form = new Groups(fileSystem))
            {
                var result = form.ShowDialog();
                if (result == DialogResult.OK)
                {
                    fileSystem.GroupCount = form.ReturnGroupCount;
                }
            }
        }

        private void удалитьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //получить имя файла
            string fileName;
            if (filesListView.SelectedItems.Count == 0) return;
            fileName = filesListView.SelectedItems[0].Text;
            //найти запись в корневом
            long recordOffset = fileSystem.findRecordOffset(fileName);
            if (recordOffset != -1)
            {
                //удалить
                if (!fileSystem.removeRecord(recordOffset))
                {
                    MessageBox.Show("Недостаточно прав для удаления файла!",
                   "Ошибка",
                   MessageBoxButtons.OK,
                   MessageBoxIcon.Error);
                   return;
                }
            }
            setFileList();
        }

        private void свойстваToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string fileName = "";
            if (filesListView.SelectedItems.Count == 0) return;
            fileName = filesListView.SelectedItems[0].Text;
            new FileProperties(fileSystem, fileName).ShowDialog();
            setFileList();
        }

        private void переместитьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //получить имя файла
            string fileName;
            if (filesListView.SelectedItems.Count == 0) return;
            fileName = filesListView.SelectedItems[0].Text;

            long recordOffset = fileSystem.findRecordOffset(fileName);
            if (recordOffset == -1) return;
            RootRecord moveRecord;
            using (FileStream fs = File.Open(fileSystem.VolumePath, FileMode.Open))
            {
                BinaryReader r = new BinaryReader(fs);
                r.BaseStream.Seek(recordOffset, SeekOrigin.Begin);
                moveRecord = new RootRecord(r);
            }
            //если файл системный
            //или нет разрешения на запись
            if (!fileSystem.checkWriteAccess(moveRecord))
            {
                MessageBox.Show("Недостаточно прав для перемещения файла!",
                   "Ошибка",
                   MessageBoxButtons.OK,
                   MessageBoxIcon.Error);
                return;
            }

            using (var form = new MoveFile(fileSystem, moveRecord, recordOffset))
            {
                var result = form.ShowDialog();
                if (result == DialogResult.Yes) fileSystem.SB = form.ReturnSB;
                if (result != DialogResult.Cancel) setFileList();
            }
            
        }

        private void форматированиеToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (fileSystem.User.UID != 0)
            {
                MessageBox.Show("Недостаточно прав администратора!",
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            using (var form = new Formatting(fileSystem.VolumePath, fileSystem.User))
            {
                var result = form.ShowDialog();
                if (result == DialogResult.OK)
                {
                    UserInfo admin = fileSystem.User;
                    fileSystem = new FileSystem(fileSystem.VolumePath);
                    fileSystem.User = admin;
                    setFileList();
                }
            }

        }
    }
}
