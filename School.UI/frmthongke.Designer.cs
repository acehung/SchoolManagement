namespace School.UI
{
    partial class frmthongke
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
            tabControl1 = new TabControl();
            tabpage1 = new TabPage();
            panel1 = new Panel();
            btnluudiem = new Button();
            dgvbangdiem = new DataGridView();
            bntlaydanhsach = new Button();
            cbosubject = new ComboBox();
            label2 = new Label();
            cboLop = new ComboBox();
            label1 = new Label();
            tabPage2 = new TabPage();
            groupBox1 = new GroupBox();
            lblnhanxet = new Label();
            dgvketqua = new DataGridView();
            panel2 = new Panel();
            btnxemthongke = new Button();
            cbomontk = new ComboBox();
            label4 = new Label();
            cboloptk = new ComboBox();
            label3 = new Label();
            btnexport = new Button();
            tabControl1.SuspendLayout();
            tabpage1.SuspendLayout();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvbangdiem).BeginInit();
            tabPage2.SuspendLayout();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvketqua).BeginInit();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabpage1);
            tabControl1.Controls.Add(tabPage2);
            tabControl1.Dock = DockStyle.Fill;
            tabControl1.Location = new Point(0, 0);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(800, 450);
            tabControl1.TabIndex = 6;
            // 
            // tabpage1
            // 
            tabpage1.Controls.Add(panel1);
            tabpage1.Controls.Add(dgvbangdiem);
            tabpage1.Controls.Add(bntlaydanhsach);
            tabpage1.Controls.Add(cbosubject);
            tabpage1.Controls.Add(label2);
            tabpage1.Controls.Add(cboLop);
            tabpage1.Controls.Add(label1);
            tabpage1.Location = new Point(4, 29);
            tabpage1.Name = "tabpage1";
            tabpage1.Padding = new Padding(3);
            tabpage1.Size = new Size(792, 417);
            tabpage1.TabIndex = 0;
            tabpage1.Text = "Nhập điểm";
            tabpage1.UseVisualStyleBackColor = true;
            // 
            // panel1
            // 
            panel1.Controls.Add(btnluudiem);
            panel1.Dock = DockStyle.Right;
            panel1.Location = new Point(539, 3);
            panel1.Name = "panel1";
            panel1.Size = new Size(250, 223);
            panel1.TabIndex = 6;
            // 
            // btnluudiem
            // 
            btnluudiem.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnluudiem.Location = new Point(73, 80);
            btnluudiem.Name = "btnluudiem";
            btnluudiem.Size = new Size(94, 29);
            btnluudiem.TabIndex = 0;
            btnluudiem.Text = "Lưu điểm";
            btnluudiem.UseVisualStyleBackColor = true;
            btnluudiem.Click += btnLuuDiem_Click;
            // 
            // dgvbangdiem
            // 
            dgvbangdiem.AllowUserToAddRows = false;
            dgvbangdiem.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvbangdiem.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvbangdiem.Dock = DockStyle.Bottom;
            dgvbangdiem.Location = new Point(3, 226);
            dgvbangdiem.Name = "dgvbangdiem";
            dgvbangdiem.RowHeadersWidth = 51;
            dgvbangdiem.Size = new Size(786, 188);
            dgvbangdiem.TabIndex = 5;
            // 
            // bntlaydanhsach
            // 
            bntlaydanhsach.Cursor = Cursors.IBeam;
            bntlaydanhsach.Location = new Point(35, 116);
            bntlaydanhsach.Name = "bntlaydanhsach";
            bntlaydanhsach.Size = new Size(178, 29);
            bntlaydanhsach.TabIndex = 4;
            bntlaydanhsach.Text = "Lấy danh sách";
            bntlaydanhsach.UseVisualStyleBackColor = true;
            bntlaydanhsach.Click += btnLayDanhSach_Click;
            // 
            // cbosubject
            // 
            cbosubject.DropDownStyle = ComboBoxStyle.DropDownList;
            cbosubject.FormattingEnabled = true;
            cbosubject.Location = new Point(62, 57);
            cbosubject.Name = "cbosubject";
            cbosubject.Size = new Size(151, 28);
            cbosubject.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(17, 60);
            label2.Name = "label2";
            label2.Size = new Size(39, 20);
            label2.TabIndex = 2;
            label2.Text = "Môn";
            // 
            // cboLop
            // 
            cboLop.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLop.FormattingEnabled = true;
            cboLop.Location = new Point(62, 19);
            cboLop.Name = "cboLop";
            cboLop.Size = new Size(151, 28);
            cboLop.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(22, 19);
            label1.Name = "label1";
            label1.Size = new Size(34, 20);
            label1.TabIndex = 0;
            label1.Text = "Lớp";
            // 
            // tabPage2
            // 
            tabPage2.Controls.Add(groupBox1);
            tabPage2.Controls.Add(dgvketqua);
            tabPage2.Controls.Add(panel2);
            tabPage2.Location = new Point(4, 29);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(792, 417);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "Thống kê và xếp loại";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(lblnhanxet);
            groupBox1.Dock = DockStyle.Bottom;
            groupBox1.Location = new Point(3, 289);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(786, 125);
            groupBox1.TabIndex = 2;
            groupBox1.TabStop = false;
            groupBox1.Text = "Nhận xét";
            // 
            // lblnhanxet
            // 
            lblnhanxet.Dock = DockStyle.Fill;
            lblnhanxet.Location = new Point(3, 23);
            lblnhanxet.Name = "lblnhanxet";
            lblnhanxet.Size = new Size(780, 99);
            lblnhanxet.TabIndex = 0;
            lblnhanxet.Text = "label5";
            lblnhanxet.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // dgvketqua
            // 
            dgvketqua.AllowUserToAddRows = false;
            dgvketqua.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvketqua.BackgroundColor = SystemColors.ButtonHighlight;
            dgvketqua.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvketqua.Dock = DockStyle.Top;
            dgvketqua.Location = new Point(3, 128);
            dgvketqua.Name = "dgvketqua";
            dgvketqua.ReadOnly = true;
            dgvketqua.RowHeadersVisible = false;
            dgvketqua.RowHeadersWidth = 51;
            dgvketqua.Size = new Size(786, 188);
            dgvketqua.TabIndex = 1;
            // 
            // panel2
            // 
            panel2.Controls.Add(btnexport);
            panel2.Controls.Add(btnxemthongke);
            panel2.Controls.Add(cbomontk);
            panel2.Controls.Add(label4);
            panel2.Controls.Add(cboloptk);
            panel2.Controls.Add(label3);
            panel2.Dock = DockStyle.Top;
            panel2.Location = new Point(3, 3);
            panel2.Name = "panel2";
            panel2.Size = new Size(786, 125);
            panel2.TabIndex = 0;
            // 
            // btnxemthongke
            // 
            btnxemthongke.Location = new Point(486, 47);
            btnxemthongke.Name = "btnxemthongke";
            btnxemthongke.Size = new Size(94, 29);
            btnxemthongke.TabIndex = 4;
            btnxemthongke.Text = "Kết quả";
            btnxemthongke.UseVisualStyleBackColor = true;
            btnxemthongke.Click += btnXemThongKe_Click;
            // 
            // cbomontk
            // 
            cbomontk.FormattingEnabled = true;
            cbomontk.Location = new Point(290, 47);
            cbomontk.Name = "cbomontk";
            cbomontk.Size = new Size(151, 28);
            cbomontk.TabIndex = 3;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(303, 9);
            label4.Name = "label4";
            label4.Size = new Size(104, 20);
            label4.TabIndex = 2;
            label4.Text = "Thống kê môn";
            // 
            // cboloptk
            // 
            cboloptk.FormattingEnabled = true;
            cboloptk.Location = new Point(5, 47);
            cboloptk.Name = "cboloptk";
            cboloptk.Size = new Size(151, 28);
            cboloptk.TabIndex = 1;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(23, 9);
            label3.Name = "label3";
            label3.Size = new Size(96, 20);
            label3.TabIndex = 0;
            label3.Text = "Thống kê lớp";
            // 
            // btnexport
            // 
            btnexport.Location = new Point(607, 46);
            btnexport.Name = "btnexport";
            btnexport.Size = new Size(163, 29);
            btnexport.TabIndex = 5;
            btnexport.Text = "Export excels";
            btnexport.UseVisualStyleBackColor = true;
            btnexport.Click += btnexport_Click;
            // 
            // frmthongke
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(tabControl1);
            Name = "frmthongke";
            Text = "frmthongke";
            Load += frmthongke_Load;
            tabControl1.ResumeLayout(false);
            tabpage1.ResumeLayout(false);
            tabpage1.PerformLayout();
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvbangdiem).EndInit();
            tabPage2.ResumeLayout(false);
            groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvketqua).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private TabControl tabControl1;
        private TabPage tabpage1;
        private TabPage tabPage2;
        private ComboBox cbosubject;
        private Label label2;
        private ComboBox cboLop;
        private Label label1;
        private Button bntlaydanhsach;
        private Panel panel1;
        private DataGridView dgvbangdiem;
        private Button btnluudiem;
        private Panel panel2;
        private ComboBox cbomontk;
        private Label label4;
        private ComboBox cboloptk;
        private Label label3;
        private GroupBox groupBox1;
        private DataGridView dgvketqua;
        private Button btnxemthongke;
        private Label lblnhanxet;
        private Button btnexport;
    }
}