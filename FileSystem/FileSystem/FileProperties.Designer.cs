namespace FileSystem
{
    partial class FileProperties
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.button1 = new System.Windows.Forms.Button();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.name_tb = new System.Windows.Forms.TextBox();
            this.uid_tb = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.extension_tb = new System.Windows.Forms.TextBox();
            this.panel2 = new System.Windows.Forms.Panel();
            this.label15 = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.xa_cb = new System.Windows.Forms.CheckBox();
            this.xg_cb = new System.Windows.Forms.CheckBox();
            this.wa_cb = new System.Windows.Forms.CheckBox();
            this.wg_cb = new System.Windows.Forms.CheckBox();
            this.xu_cb = new System.Windows.Forms.CheckBox();
            this.ra_cb = new System.Windows.Forms.CheckBox();
            this.wu_cb = new System.Windows.Forms.CheckBox();
            this.rg_cb = new System.Windows.Forms.CheckBox();
            this.ru_cb = new System.Windows.Forms.CheckBox();
            this.label12 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.guid_tb = new System.Windows.Forms.TextBox();
            this.size_tb = new System.Windows.Forms.TextBox();
            this.create_tb = new System.Windows.Forms.TextBox();
            this.change_tb = new System.Windows.Forms.TextBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.system_cb = new System.Windows.Forms.CheckBox();
            this.hidden_cb = new System.Windows.Forms.CheckBox();
            this.read_only_cb = new System.Windows.Forms.CheckBox();
            this.tableLayoutPanel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(12, 354);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(298, 23);
            this.button1.TabIndex = 4;
            this.button1.Text = "Изменить";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(3, 150);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(92, 13);
            this.label7.TabIndex = 10;
            this.label7.Text = "Дата изменения";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(3, 125);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(84, 13);
            this.label6.TabIndex = 9;
            this.label6.Text = "Дата создания";
            // 
            // name_tb
            // 
            this.name_tb.Location = new System.Drawing.Point(121, 3);
            this.name_tb.MaxLength = 27;
            this.name_tb.Name = "name_tb";
            this.name_tb.ReadOnly = true;
            this.name_tb.Size = new System.Drawing.Size(174, 20);
            this.name_tb.TabIndex = 8;
            // 
            // uid_tb
            // 
            this.uid_tb.Location = new System.Drawing.Point(121, 53);
            this.uid_tb.Name = "uid_tb";
            this.uid_tb.ReadOnly = true;
            this.uid_tb.Size = new System.Drawing.Size(174, 20);
            this.uid_tb.TabIndex = 6;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(3, 100);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(81, 13);
            this.label5.TabIndex = 5;
            this.label5.Text = "Размер файла";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(3, 75);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(73, 13);
            this.label4.TabIndex = 3;
            this.label4.Text = "GUID группы";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(3, 50);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(83, 13);
            this.label3.TabIndex = 2;
            this.label3.Text = "UID владельца";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(3, 25);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(70, 13);
            this.label2.TabIndex = 1;
            this.label2.Text = "Расширение";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(3, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(64, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Имя файла";
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 2;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 39.59732F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 60.40268F));
            this.tableLayoutPanel1.Controls.Add(this.extension_tb, 1, 1);
            this.tableLayoutPanel1.Controls.Add(this.label1, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.panel2, 1, 8);
            this.tableLayoutPanel1.Controls.Add(this.label2, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.label3, 0, 2);
            this.tableLayoutPanel1.Controls.Add(this.label4, 0, 3);
            this.tableLayoutPanel1.Controls.Add(this.label5, 0, 4);
            this.tableLayoutPanel1.Controls.Add(this.name_tb, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this.label6, 0, 5);
            this.tableLayoutPanel1.Controls.Add(this.label7, 0, 6);
            this.tableLayoutPanel1.Controls.Add(this.label8, 0, 7);
            this.tableLayoutPanel1.Controls.Add(this.label9, 0, 8);
            this.tableLayoutPanel1.Controls.Add(this.uid_tb, 1, 2);
            this.tableLayoutPanel1.Controls.Add(this.guid_tb, 1, 3);
            this.tableLayoutPanel1.Controls.Add(this.size_tb, 1, 4);
            this.tableLayoutPanel1.Controls.Add(this.create_tb, 1, 5);
            this.tableLayoutPanel1.Controls.Add(this.change_tb, 1, 6);
            this.tableLayoutPanel1.Controls.Add(this.panel1, 1, 7);
            this.tableLayoutPanel1.Location = new System.Drawing.Point(12, 23);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 9;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 64F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(298, 325);
            this.tableLayoutPanel1.TabIndex = 3;
            // 
            // extension_tb
            // 
            this.extension_tb.Location = new System.Drawing.Point(121, 28);
            this.extension_tb.MaxLength = 5;
            this.extension_tb.Name = "extension_tb";
            this.extension_tb.ReadOnly = true;
            this.extension_tb.Size = new System.Drawing.Size(174, 20);
            this.extension_tb.TabIndex = 9;
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.label15);
            this.panel2.Controls.Add(this.label14);
            this.panel2.Controls.Add(this.label13);
            this.panel2.Controls.Add(this.xa_cb);
            this.panel2.Controls.Add(this.xg_cb);
            this.panel2.Controls.Add(this.wa_cb);
            this.panel2.Controls.Add(this.wg_cb);
            this.panel2.Controls.Add(this.xu_cb);
            this.panel2.Controls.Add(this.ra_cb);
            this.panel2.Controls.Add(this.wu_cb);
            this.panel2.Controls.Add(this.rg_cb);
            this.panel2.Controls.Add(this.ru_cb);
            this.panel2.Controls.Add(this.label12);
            this.panel2.Controls.Add(this.label11);
            this.panel2.Controls.Add(this.label10);
            this.panel2.Location = new System.Drawing.Point(121, 242);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(174, 80);
            this.panel2.TabIndex = 5;
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Location = new System.Drawing.Point(63, 60);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(70, 13);
            this.label15.TabIndex = 3;
            this.label15.Text = "Выполнение";
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Location = new System.Drawing.Point(63, 40);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(44, 13);
            this.label14.TabIndex = 3;
            this.label14.Text = "Запись";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(63, 20);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(44, 13);
            this.label13.TabIndex = 3;
            this.label13.Text = "Чтение";
            // 
            // xa_cb
            // 
            this.xa_cb.AutoSize = true;
            this.xa_cb.Location = new System.Drawing.Point(46, 60);
            this.xa_cb.Name = "xa_cb";
            this.xa_cb.Size = new System.Drawing.Size(15, 14);
            this.xa_cb.TabIndex = 2;
            this.xa_cb.UseVisualStyleBackColor = true;
            // 
            // xg_cb
            // 
            this.xg_cb.AutoSize = true;
            this.xg_cb.Location = new System.Drawing.Point(25, 60);
            this.xg_cb.Name = "xg_cb";
            this.xg_cb.Size = new System.Drawing.Size(15, 14);
            this.xg_cb.TabIndex = 2;
            this.xg_cb.UseVisualStyleBackColor = true;
            // 
            // wa_cb
            // 
            this.wa_cb.AutoSize = true;
            this.wa_cb.Location = new System.Drawing.Point(46, 40);
            this.wa_cb.Name = "wa_cb";
            this.wa_cb.Size = new System.Drawing.Size(15, 14);
            this.wa_cb.TabIndex = 2;
            this.wa_cb.UseVisualStyleBackColor = true;
            // 
            // wg_cb
            // 
            this.wg_cb.AutoSize = true;
            this.wg_cb.Location = new System.Drawing.Point(25, 40);
            this.wg_cb.Name = "wg_cb";
            this.wg_cb.Size = new System.Drawing.Size(15, 14);
            this.wg_cb.TabIndex = 2;
            this.wg_cb.UseVisualStyleBackColor = true;
            // 
            // xu_cb
            // 
            this.xu_cb.AutoSize = true;
            this.xu_cb.Location = new System.Drawing.Point(4, 60);
            this.xu_cb.Name = "xu_cb";
            this.xu_cb.Size = new System.Drawing.Size(15, 14);
            this.xu_cb.TabIndex = 2;
            this.xu_cb.UseVisualStyleBackColor = true;
            // 
            // ra_cb
            // 
            this.ra_cb.AutoSize = true;
            this.ra_cb.Location = new System.Drawing.Point(46, 20);
            this.ra_cb.Name = "ra_cb";
            this.ra_cb.Size = new System.Drawing.Size(15, 14);
            this.ra_cb.TabIndex = 2;
            this.ra_cb.UseVisualStyleBackColor = true;
            // 
            // wu_cb
            // 
            this.wu_cb.AutoSize = true;
            this.wu_cb.Location = new System.Drawing.Point(4, 40);
            this.wu_cb.Name = "wu_cb";
            this.wu_cb.Size = new System.Drawing.Size(15, 14);
            this.wu_cb.TabIndex = 2;
            this.wu_cb.UseVisualStyleBackColor = true;
            // 
            // rg_cb
            // 
            this.rg_cb.AutoSize = true;
            this.rg_cb.Location = new System.Drawing.Point(25, 20);
            this.rg_cb.Name = "rg_cb";
            this.rg_cb.Size = new System.Drawing.Size(15, 14);
            this.rg_cb.TabIndex = 2;
            this.rg_cb.UseVisualStyleBackColor = true;
            // 
            // ru_cb
            // 
            this.ru_cb.AutoSize = true;
            this.ru_cb.Location = new System.Drawing.Point(4, 20);
            this.ru_cb.Name = "ru_cb";
            this.ru_cb.Size = new System.Drawing.Size(15, 14);
            this.ru_cb.TabIndex = 2;
            this.ru_cb.UseVisualStyleBackColor = true;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(46, 4);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(14, 13);
            this.label12.TabIndex = 0;
            this.label12.Text = "A";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(25, 4);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(15, 13);
            this.label11.TabIndex = 0;
            this.label11.Text = "G";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(4, 4);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(15, 13);
            this.label10.TabIndex = 0;
            this.label10.Text = "U";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(3, 175);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(55, 13);
            this.label8.TabIndex = 11;
            this.label8.Text = "Атрибуты";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(3, 239);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(82, 13);
            this.label9.TabIndex = 12;
            this.label9.Text = "Права доступа";
            // 
            // guid_tb
            // 
            this.guid_tb.Location = new System.Drawing.Point(121, 78);
            this.guid_tb.Name = "guid_tb";
            this.guid_tb.ReadOnly = true;
            this.guid_tb.Size = new System.Drawing.Size(174, 20);
            this.guid_tb.TabIndex = 6;
            // 
            // size_tb
            // 
            this.size_tb.Location = new System.Drawing.Point(121, 103);
            this.size_tb.Name = "size_tb";
            this.size_tb.ReadOnly = true;
            this.size_tb.Size = new System.Drawing.Size(174, 20);
            this.size_tb.TabIndex = 6;
            // 
            // create_tb
            // 
            this.create_tb.Location = new System.Drawing.Point(121, 128);
            this.create_tb.Name = "create_tb";
            this.create_tb.ReadOnly = true;
            this.create_tb.Size = new System.Drawing.Size(174, 20);
            this.create_tb.TabIndex = 6;
            // 
            // change_tb
            // 
            this.change_tb.Location = new System.Drawing.Point(121, 153);
            this.change_tb.Name = "change_tb";
            this.change_tb.ReadOnly = true;
            this.change_tb.Size = new System.Drawing.Size(174, 20);
            this.change_tb.TabIndex = 6;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.system_cb);
            this.panel1.Controls.Add(this.hidden_cb);
            this.panel1.Controls.Add(this.read_only_cb);
            this.panel1.Location = new System.Drawing.Point(121, 178);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(174, 58);
            this.panel1.TabIndex = 5;
            // 
            // system_cb
            // 
            this.system_cb.AutoSize = true;
            this.system_cb.Location = new System.Drawing.Point(4, 40);
            this.system_cb.Name = "system_cb";
            this.system_cb.Size = new System.Drawing.Size(84, 17);
            this.system_cb.TabIndex = 1;
            this.system_cb.Text = "Системный";
            this.system_cb.UseVisualStyleBackColor = true;
            // 
            // hidden_cb
            // 
            this.hidden_cb.AutoSize = true;
            this.hidden_cb.Location = new System.Drawing.Point(4, 21);
            this.hidden_cb.Name = "hidden_cb";
            this.hidden_cb.Size = new System.Drawing.Size(72, 17);
            this.hidden_cb.TabIndex = 1;
            this.hidden_cb.Text = "Скрытый";
            this.hidden_cb.UseVisualStyleBackColor = true;
            // 
            // read_only_cb
            // 
            this.read_only_cb.AutoSize = true;
            this.read_only_cb.Location = new System.Drawing.Point(4, 2);
            this.read_only_cb.Name = "read_only_cb";
            this.read_only_cb.Size = new System.Drawing.Size(100, 17);
            this.read_only_cb.TabIndex = 0;
            this.read_only_cb.Text = "Только чтение";
            this.read_only_cb.UseVisualStyleBackColor = true;
            // 
            // FileProperties
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(324, 390);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.tableLayoutPanel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FileProperties";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Свойства";
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox name_tb;
        private System.Windows.Forms.TextBox uid_tb;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.TextBox extension_tb;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.CheckBox xa_cb;
        private System.Windows.Forms.CheckBox xg_cb;
        private System.Windows.Forms.CheckBox wa_cb;
        private System.Windows.Forms.CheckBox wg_cb;
        private System.Windows.Forms.CheckBox xu_cb;
        private System.Windows.Forms.CheckBox ra_cb;
        private System.Windows.Forms.CheckBox wu_cb;
        private System.Windows.Forms.CheckBox rg_cb;
        private System.Windows.Forms.CheckBox ru_cb;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox guid_tb;
        private System.Windows.Forms.TextBox size_tb;
        private System.Windows.Forms.TextBox create_tb;
        private System.Windows.Forms.TextBox change_tb;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.CheckBox system_cb;
        private System.Windows.Forms.CheckBox hidden_cb;
        private System.Windows.Forms.CheckBox read_only_cb;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label label13;
    }
}