using System;
using System.Collections;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace FileSystem
{
    public partial class OpenFile : Form
    {
        FileSystem FS;
        RootRecord rootRecord;
        long recordOffset;
        bool editRights;
        public OpenFile(FileSystem fileSystem, RootRecord record, long offset)
        {
            InitializeComponent();
            FS = fileSystem;
            rootRecord = record;
            recordOffset = offset;
            this.Text = FileSystem.getFileName(rootRecord.Name, rootRecord.Extension);
            getFileText();
            checkEditRights();
        }
        public SyperBlock ReturnSB { get; set; }

        private void getFileText()
        {
            richTextBox1.Clear();
            using (FileStream fs = File.Open(FS.VolumePath, FileMode.Open))
            {
                BinaryReader r = new BinaryReader(fs);
                uint size = rootRecord.FileSize;
                int nextCluster = rootRecord.FirstCluster;
                while (size != 0)
                {
                    //считали инофрмацию по текущему кластеру
                    richTextBox1.Text += Encoding.Default.GetString(FS.readCluster(r, ref size, nextCluster));
                    //получили номер следующего кластера
                    r.BaseStream.Seek(SyperBlock.getSize() + nextCluster * sizeof(int),
                        SeekOrigin.Begin);
                    nextCluster = r.ReadInt32();
                    //if (nextCluster == -1) break;
                };
            }
        }
        private void checkEditRights()
        {
            editRights = FS.checkWriteAccess(rootRecord);
            if (!editRights) button1.Hide();
            //"только чтение"
            if(rootRecord.Rights[9]) splitContainer1.Panel2Collapsed = true;
                else splitContainer1.Panel1Collapsed = true;

        }
        private void button1_Click(object sender, EventArgs e)
        {
            DateTime date = DateTime.Now;
            int firstCluster = rootRecord.FirstCluster;
            //считать данные из box
            byte[] text = Encoding.Default.GetBytes(richTextBox1.Text);
            int newSize = text.Length;
            int newClusterCount = newSize / FS.SB.ClusterSize;
            if (newSize % FS.SB.ClusterSize != 0 || newClusterCount==0) ++newClusterCount;

            //если размер уменьшился, очистить информацию в fat о лишних кластерах
            if (newClusterCount < rootRecord.ClustersCount)
            {
                FS.removeClusters(rootRecord.FirstCluster, newClusterCount);
            } 
            else
            {
                //если размер увеличился, то нужно выделить новые кластеры 
                if (newClusterCount > rootRecord.ClustersCount)
                {
                    int addClustersCount = newClusterCount - rootRecord.ClustersCount;
                    //если невозможо выделить нужное количество свободых кластеров
                    if (addClustersCount > FS.SB.FreeClustersCount)
                    {
                        MessageBox.Show("Недостаточно места для сохранения изменений файла!",
                        "Ошибка",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                        return;
                    }
                    //выделяем новые кластеры
                    FS.addClurters(rootRecord.FirstCluster, addClustersCount);
                }
            }
            rootRecord.ClustersCount = newClusterCount;
            rootRecord.FileSize = (uint)newSize;
            rootRecord.ChangeDate = date;

            int first = 0;
            int last = Math.Min(newSize, FS.SB.ClusterSize);
            int currentCluster = rootRecord.FirstCluster;
            int nextCluster;
            using (FileStream fs = File.Open(FS.VolumePath, FileMode.Open))
            {
                BinaryReader r = new BinaryReader(fs);
                BinaryWriter w = new BinaryWriter(fs);
                //запись данных
                while(true) 
                {
                    //находим следующий кластер
                    r.BaseStream.Seek(SyperBlock.getSize() + currentCluster * sizeof(int), 0);
                    nextCluster = r.ReadInt32();

                    //смещение на данные
                    w.BaseStream.Seek(FS.SB.FatByteSize + currentCluster * FS.SB.ClusterSize, 0);
                    w.BaseStream.Write(text, first, last);
                    newSize -= last;
                    if (newSize <= 0 || nextCluster == -1) break;
                    currentCluster = nextCluster;
                    first += last;
                    last = Math.Min(newSize, FS.SB.ClusterSize);
                }
                //перезапись в корневой каталог
                w.BaseStream.Seek(recordOffset, 0);
                rootRecord.writeRecord(w);
            }

            DialogResult = DialogResult.OK;
            ReturnSB = FS.SB;
            Close();
        }
        //добавить вторую кнопку "сохранить как" для режима "только для чтения"
        private void richTextBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !editRights;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            DateTime date = DateTime.Now;
            //считать данные из box
            byte[] text = Encoding.Default.GetBytes(richTextBox1.Text);
            int newSize = text.Length;
            int newClusterCount = newSize / FS.SB.ClusterSize;
            if (newSize % FS.SB.ClusterSize != 0) ++newClusterCount;

            //проверяем наличие места в корневом каталоге и свободных кластеров
            if (newClusterCount > FS.SB.FreeClustersCount)
            {
                MessageBox.Show("Недостаточно места для создания файла!",
                        "Ошибка",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                return;
            }
            //находим место в корневом каталоге
            long newRecordOffset = FS.findRecordPlace();
            if (newRecordOffset == -1)
            {
                MessageBox.Show("Создано максимально возможное число файлов!",
                       "Ошибка",
                       MessageBoxButtons.OK,
                       MessageBoxIcon.Error);
                return;
            }

            using (var form = new SaveAs(FS))
            {
                var result = form.ShowDialog();
                if (result != DialogResult.OK) return;
                
                int cluster = FS.getFreeCluster();
                BitArray rights = new BitArray(16, false);
                rights[0] = true;
                rights[1] = true;
                rights[2] = true;
                //создаем запись о пустом файле
                RootRecord newRecord = new RootRecord(form.ReturnName, form.ReturnEx,
                rights, FS.User.UID, FS.User.GUID, (uint)newSize, date, date, 1, cluster);
                
                if (newClusterCount > newRecord.ClustersCount)
                {
                    int addClustersCount = newClusterCount - newRecord.ClustersCount;
                    //выделяем новые кластеры
                    FS.addClurters(newRecord.FirstCluster, addClustersCount);
                }
                newRecord.ClustersCount = newClusterCount;

                int first = 0;
                int last = Math.Min(newSize, FS.SB.ClusterSize);
                int currentCluster = newRecord.FirstCluster;
                int nextCluster;
                using (FileStream fs = File.Open(FS.VolumePath, FileMode.Open))
                {
                    BinaryReader r = new BinaryReader(fs);
                    BinaryWriter w = new BinaryWriter(fs);
                    //запись данных
                    while (true)
                    {
                        //находим следующий кластер
                        r.BaseStream.Seek(SyperBlock.getSize() + currentCluster * sizeof(int), 0);
                        nextCluster = r.ReadInt32();
                        //смещение на данные
                        w.BaseStream.Seek(FS.SB.FatByteSize + currentCluster * FS.SB.ClusterSize, 0);
                        w.BaseStream.Write(text, first, last);
                        newSize -= last;
                        if (newSize <= 0 || nextCluster == -1) break;
                        currentCluster = nextCluster;
                        first += last;
                        last = Math.Min(newSize, FS.SB.ClusterSize);
                    }
                    //перезапись в корневой каталог
                    w.BaseStream.Seek(newRecordOffset, 0);
                    newRecord.writeRecord(w);
                }
                ++FS.SB.RecordCount;
                DialogResult = DialogResult.OK;
                ReturnSB = FS.SB;
                Close();
            }
        }
    }
}
