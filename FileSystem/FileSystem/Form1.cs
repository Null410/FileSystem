using System;
using System.IO;
using System.Windows.Forms;

namespace FileSystem
{
    public partial class Form1 : Form
    {
        string volumesPath = "Volumes.txt";
        public Form1()
        {
            InitializeComponent();
            setVolumsList();
        }

        private void setVolumsList()
        {
            volumesListBox.Items.Clear();
            if (!File.Exists(volumesPath)) 
            { 
                File.Create(volumesPath).Close();
                return;
            }

            int count = File.ReadAllLines(volumesPath).Length;
            //если не найдено ни одного тома
            if (count < 1) return;
            //считываем томы из файла
            StreamReader sr = new StreamReader(volumesPath);
            while (count > 0)
            {
                string path = sr.ReadLine();
                //добавляем в listBox, если файлы существуют
                if (File.Exists(path) && !volumesListBox.Items.Contains(path)) volumesListBox.Items.Add(path);
                --count;
            }
            sr.Close();
        }
        private void createVolum()
        {
            //форма для создания нового тома
            new CreateVolume(volumesPath).ShowDialog();
        }

        private void создатьТомToolStripMenuItem_Click(object sender, EventArgs e)
        {
            createVolum();
            setVolumsList();
        }

        private void выходToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void volumesListBox_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            int index = volumesListBox.IndexFromPoint(e.Location);
            if (index == -1) return;
            string path = volumesListBox.Items[index].ToString();
            this.Hide();
            new Authorization(path).ShowDialog();
            this.Show();
        }
    }
}
