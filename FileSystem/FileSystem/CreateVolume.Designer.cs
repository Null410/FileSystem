namespace FileSystem
{
    partial class CreateVolume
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
            this.clucter_size_ud = new System.Windows.Forms.NumericUpDown();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.label1 = new System.Windows.Forms.Label();
            this.admin_login_tb = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.admin_password_tb = new System.Windows.Forms.TextBox();
            this.volume_size_ud = new System.Windows.Forms.NumericUpDown();
            this.volume_name_tb = new System.Windows.Forms.TextBox();
            this.button1 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.clucter_size_ud)).BeginInit();
            this.tableLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.volume_size_ud)).BeginInit();
            this.SuspendLayout();
            // 
            // clucter_size_ud
            // 
            this.clucter_size_ud.Location = new System.Drawing.Point(174, 63);
            this.clucter_size_ud.Maximum = new decimal(new int[] {
            32768,
            0,
            0,
            0});
            this.clucter_size_ud.Minimum = new decimal(new int[] {
            512,
            0,
            0,
            0});
            this.clucter_size_ud.Name = "clucter_size_ud";
            this.clucter_size_ud.Size = new System.Drawing.Size(120, 20);
            this.clucter_size_ud.TabIndex = 0;
            this.clucter_size_ud.Value = new decimal(new int[] {
            512,
            0,
            0,
            0});
            this.clucter_size_ud.ValueChanged += new System.EventHandler(this.clucter_size_ud_ValueChanged);
            this.clucter_size_ud.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.clucter_size_ud_KeyPress);
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 2;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 57.71812F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 42.28188F));
            this.tableLayoutPanel1.Controls.Add(this.label1, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.admin_login_tb, 1, 3);
            this.tableLayoutPanel1.Controls.Add(this.label2, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.label3, 0, 2);
            this.tableLayoutPanel1.Controls.Add(this.label4, 0, 3);
            this.tableLayoutPanel1.Controls.Add(this.label5, 0, 4);
            this.tableLayoutPanel1.Controls.Add(this.admin_password_tb, 1, 4);
            this.tableLayoutPanel1.Controls.Add(this.volume_size_ud, 1, 1);
            this.tableLayoutPanel1.Controls.Add(this.clucter_size_ud, 1, 2);
            this.tableLayoutPanel1.Controls.Add(this.volume_name_tb, 1, 0);
            this.tableLayoutPanel1.Location = new System.Drawing.Point(12, 12);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 5;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(298, 146);
            this.tableLayoutPanel1.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(3, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(57, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Название";
            // 
            // admin_login_tb
            // 
            this.admin_login_tb.Location = new System.Drawing.Point(174, 93);
            this.admin_login_tb.MaxLength = 30;
            this.admin_login_tb.Name = "admin_login_tb";
            this.admin_login_tb.Size = new System.Drawing.Size(120, 20);
            this.admin_login_tb.TabIndex = 4;
            this.admin_login_tb.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.admin_login_tb_KeyPress);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(3, 30);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(95, 13);
            this.label2.TabIndex = 1;
            this.label2.Text = "Размер тома, Мб";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(3, 60);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(108, 13);
            this.label3.TabIndex = 2;
            this.label3.Text = "Размер кластера, б";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(3, 90);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(125, 13);
            this.label4.TabIndex = 3;
            this.label4.Text = "Логин администратора";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(3, 120);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(140, 13);
            this.label5.TabIndex = 5;
            this.label5.Text = "Пароль админимстратора";
            // 
            // admin_password_tb
            // 
            this.admin_password_tb.Location = new System.Drawing.Point(174, 123);
            this.admin_password_tb.Name = "admin_password_tb";
            this.admin_password_tb.PasswordChar = '*';
            this.admin_password_tb.Size = new System.Drawing.Size(120, 20);
            this.admin_password_tb.TabIndex = 6;
            this.admin_password_tb.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.admin_password_tb_KeyPress);
            // 
            // volume_size_ud
            // 
            this.volume_size_ud.Location = new System.Drawing.Point(174, 33);
            this.volume_size_ud.Maximum = new decimal(new int[] {
            1023,
            0,
            0,
            0});
            this.volume_size_ud.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.volume_size_ud.Name = "volume_size_ud";
            this.volume_size_ud.Size = new System.Drawing.Size(120, 20);
            this.volume_size_ud.TabIndex = 7;
            this.volume_size_ud.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // volume_name_tb
            // 
            this.volume_name_tb.Location = new System.Drawing.Point(174, 3);
            this.volume_name_tb.MaxLength = 20;
            this.volume_name_tb.Name = "volume_name_tb";
            this.volume_name_tb.Size = new System.Drawing.Size(120, 20);
            this.volume_name_tb.TabIndex = 8;
            this.volume_name_tb.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.volume_name_tb_KeyPress);
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(12, 164);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(298, 23);
            this.button1.TabIndex = 2;
            this.button1.Text = "Создать";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // CreateVolume
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(321, 196);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.tableLayoutPanel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "CreateVolume";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Создать том";
            ((System.ComponentModel.ISupportInitialize)(this.clucter_size_ud)).EndInit();
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.volume_size_ud)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.NumericUpDown clucter_size_ud;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox admin_login_tb;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox admin_password_tb;
        private System.Windows.Forms.NumericUpDown volume_size_ud;
        private System.Windows.Forms.TextBox volume_name_tb;
        private System.Windows.Forms.Button button1;
    }
}