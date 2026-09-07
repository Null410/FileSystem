using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace FileSystem
{
    public partial class Groups : Form
    {
        FileSystem FS;
        public Groups(FileSystem fileSystem)
        {
            InitializeComponent();
            FS = fileSystem;
            setParameters();
            checkRoot();
        }

        private void setParameters()
        {
            name_tb.Clear();
            
            group_info_l.Text = "Возможно добавить групп: "
                + (FS.GroupMaxCount - FS.GroupCount);
            
            dataGridView1.Rows.Clear();
            dataGridView1.Rows.Add(FS.GroupCount);
            //считать из файла групп и добавить информацию
            using (FileStream fs = File.Open(FS.VolumePath, FileMode.Open))
            {
                BinaryReader r = new BinaryReader(fs);
                
                //смещение до файла групп
                r.BaseStream.Seek(FS.DataPosition + FS.SB.ClusterSize, SeekOrigin.Begin);
                byte Count = FS.GroupCount;
                while (Count > 0)
                {
                    int i = FS.GroupCount - Count;
                    GroupInfo group = new GroupInfo(r);
                    //группы не удаляются => записи распологаются последовательно
                    //записываем информацию
                    dataGridView1[0, i].Value = group.GUID;
                    dataGridView1[1, i].Value = Encoding.Default.GetString(group.Name);
                    --Count;
                }
            }
        }

        private void checkRoot()
        {
            if (FS.User.UID == 0) return;
            //иначе удалить панель
            splitContainer1.Panel2Collapsed = true;
        }
        public byte ReturnGroupCount { get; set; }

        private bool checkAdd()
        {
            if (FS.GroupMaxCount == FS.GroupCount)
            {
                MessageBox.Show("Создано максимально возможное число групп!",
                   "Ошибка",
                   MessageBoxButtons.OK,
                   MessageBoxIcon.Error);
                return false;
            }

            if (name_tb.Text.Length == 0)
            {
                MessageBox.Show("Введите название групы!",
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return false;
            }
            return true;
        }

        private void add_btn_Click(object sender, EventArgs e)
        {
            if (!checkAdd()) return;
            if (!FS.addGroup(trimString(name_tb.Text)))
            {
                MessageBox.Show("Группа с таким название уже существует!",
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }
        setParameters();
        }

        private void name_tb_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = true;
            if ("/?<>*|\\".Contains(e.KeyChar)) return;
            e.Handled = false;
        }

        private string trimString(string name)
        {
            int length = name.Length;
            for (; length > 0; length--)
            {
                if (name[length - 1] != 32) break;
            }
            return name.Substring(0, length);
        }
    }
}
