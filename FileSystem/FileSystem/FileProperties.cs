using System;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace FileSystem
{
    public partial class FileProperties : Form
    {
        FileSystem FS;
        string fullName;
        RootRecord currentRecord;
        long recordOffset;

        public FileProperties(FileSystem fileSystem, string filename)
        {
            InitializeComponent();
            this.FS = fileSystem;
            fullName = filename;
            getFile();
            setParametrs();
            checkEditRights();
        }

        public void getFile()
        {
            recordOffset = FS.findRecordOffset(fullName);
            using (FileStream fs = File.Open(FS.VolumePath, FileMode.Open))
            {
                BinaryReader r = new BinaryReader(fs);
                r.BaseStream.Seek(recordOffset, SeekOrigin.Begin);
                currentRecord = new RootRecord(r);
            }
        }

        private void setParametrs()
        {
            name_tb.Text = Encoding.Default.GetString(currentRecord.Name);
            extension_tb.Text = Encoding.Default.GetString(currentRecord.Extension);
            uid_tb.Text = Convert.ToString(currentRecord.UID);
            guid_tb.Text = Convert.ToString(currentRecord.GUID);
            size_tb.Text = Convert.ToString(currentRecord.FileSize);
            create_tb.Text = currentRecord.CreateDate.ToString();
            change_tb.Text = currentRecord.ChangeDate.ToString();
            
            ru_cb.Checked = currentRecord.Rights[0];
            wu_cb.Checked = currentRecord.Rights[1];
            xu_cb.Checked = currentRecord.Rights[2];

            rg_cb.Checked = currentRecord.Rights[3];
            wg_cb.Checked = currentRecord.Rights[4];
            xg_cb.Checked = currentRecord.Rights[5];

            ra_cb.Checked = currentRecord.Rights[6];
            wa_cb.Checked = currentRecord.Rights[7];
            xa_cb.Checked = currentRecord.Rights[8];

            read_only_cb.Checked = currentRecord.Rights[9];
            hidden_cb.Checked = currentRecord.Rights[10];
            system_cb.Checked = currentRecord.Rights[11];
        }

        private void checkEditRights()
        {
            system_cb.Enabled = false;
            //button1.Show();
            //если файл системный, пользователь не владелец и не админ
            if (FS.User.UID != currentRecord.UID && 
                FS.User.UID != 0 ||
                currentRecord.Rights[11])
            {
                button1.Hide();
                panel1.Enabled = false;
                panel2.Enabled = false;
            }
            
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //изменить запись
            getRigths();
            using (FileStream fs = File.Open(FS.VolumePath, FileMode.Open))
            {
                BinaryWriter w = new BinaryWriter(fs);
                w.BaseStream.Seek(recordOffset, SeekOrigin.Begin);
                currentRecord.writeRecord(w);
            }
            Close();
        }

        private void getRigths()
        {
            currentRecord.Rights[0] = ru_cb.Checked;
            currentRecord.Rights[1] = wu_cb.Checked;
            currentRecord.Rights[2] = xu_cb.Checked;

            currentRecord.Rights[3] = rg_cb.Checked;
            currentRecord.Rights[4] = wg_cb.Checked;
            currentRecord.Rights[5] = xg_cb.Checked;

            currentRecord.Rights[6] = ra_cb.Checked;
            currentRecord.Rights[7] = wa_cb.Checked;
            currentRecord.Rights[8] = xa_cb.Checked;

            currentRecord.Rights[9] = read_only_cb.Checked;
            currentRecord.Rights[10] = hidden_cb.Checked;
            currentRecord.Rights[11] = system_cb.Checked;

        }

    }
}
