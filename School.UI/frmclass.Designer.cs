namespace School.UI
{
    partial class frmclass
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
        /// the contents of this method by hand.
        /// </summary>
        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            groupBox1 = new GroupBox();
            lblTeacher = new Label();
            btnhuy = new Button();
            btnLuu = new Button();
            btnxoa2 = new Button();
            btnsua2 = new Button();
            cboGVCN = new ComboBox();
            txtSchoolYear = new TextBox();
            label3 = new Label();
            cboGrade = new ComboBox();
            btnthem2 = new Button();
            txtClassName = new TextBox();
            label2 = new Label();
            txtClass = new TextBox();
            label1 = new Label();
            pnlData = new Panel();
            dgvclass = new DataGridView();
            txtSearch = new TextBox();
            btnsearch1 = new Button();
            groupBox1.SuspendLayout();
            pnlData.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvclass).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.BackColor = Color.FromArgb(240, 248, 255);
            groupBox1.Controls.Add(lblTeacher);
            groupBox1.Controls.Add(btnhuy);
            groupBox1.Controls.Add(btnLuu);
            groupBox1.Controls.Add(btnxoa2);
            groupBox1.Controls.Add(btnsua2);
            groupBox1.Controls.Add(cboGVCN);
            groupBox1.Controls.Add(txtSchoolYear);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(cboGrade);
            groupBox1.Controls.Add(btnthem2);
            groupBox1.Controls.Add(txtClassName);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(txtClass);
            groupBox1.Controls.Add(label1);
            groupBox1.Dock = DockStyle.Left;
            groupBox1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            groupBox1.ForeColor = Color.FromArgb(0, 102, 204);
            groupBox1.Location = new Point(0, 0);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(12);
            groupBox1.Size = new Size(280, 500);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = " Thông tin lớp học:";
            // 
            // lblTeacher
            // 
            lblTeacher.AutoSize = true;
            lblTeacher.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTeacher.Location = new Point(12, 238);
            lblTeacher.Name = "lblTeacher";
            lblTeacher.Size = new Size(151, 20);
            lblTeacher.TabIndex = 10;
            lblTeacher.Text = "Giáo viên chủ nhiệm";
            // 
            // btnhuy
            // 
            btnhuy.BackColor = Color.FromArgb(220, 220, 220);
            btnhuy.FlatStyle = FlatStyle.Flat;
            btnhuy.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnhuy.ForeColor = Color.Black;
            btnhuy.Location = new Point(140, 430);
            btnhuy.Name = "btnhuy";
            btnhuy.Size = new Size(120, 35);
            btnhuy.TabIndex = 2;
            btnhuy.Text = " Hủy";
            btnhuy.UseVisualStyleBackColor = false;
            btnhuy.Click += btnhuy_Click;
            // 
            // btnLuu
            // 
            btnLuu.BackColor = Color.FromArgb(76, 175, 80);
            btnLuu.FlatStyle = FlatStyle.Flat;
            btnLuu.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnLuu.ForeColor = Color.White;
            btnLuu.Location = new Point(140, 385);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new Size(120, 35);
            btnLuu.TabIndex = 3;
            btnLuu.Text = " Lưu";
            btnLuu.UseVisualStyleBackColor = false;
            btnLuu.Click += btnLuu_Click;
            // 
            // btnxoa2
            // 
            btnxoa2.BackColor = Color.FromArgb(244, 67, 54);
            btnxoa2.FlatStyle = FlatStyle.Flat;
            btnxoa2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnxoa2.ForeColor = Color.White;
            btnxoa2.Location = new Point(12, 385);
            btnxoa2.Name = "btnxoa2";
            btnxoa2.Size = new Size(120, 35);
            btnxoa2.TabIndex = 4;
            btnxoa2.Text = " Xóa";
            btnxoa2.UseVisualStyleBackColor = false;
            btnxoa2.Click += btnxoa2_Click;
            // 
            // btnsua2
            // 
            btnsua2.BackColor = Color.FromArgb(255, 193, 7);
            btnsua2.FlatStyle = FlatStyle.Flat;
            btnsua2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnsua2.ForeColor = Color.White;
            btnsua2.Location = new Point(140, 340);
            btnsua2.Name = "btnsua2";
            btnsua2.Size = new Size(120, 35);
            btnsua2.TabIndex = 5;
            btnsua2.Text = " Sửa";
            btnsua2.UseVisualStyleBackColor = false;
            btnsua2.Click += btnsua2_Click;
            // 
            // cboGVCN
            // 
            cboGVCN.DropDownStyle = ComboBoxStyle.DropDownList;
            cboGVCN.FormattingEnabled = true;
            cboGVCN.Location = new Point(12, 265);
            cboGVCN.Name = "cboGVCN";
            cboGVCN.Size = new Size(248, 28);
            cboGVCN.TabIndex = 1;
            cboGVCN.SelectedIndexChanged += cboGVCN_SelectedIndexChanged;
            // 
            // txtSchoolYear
            // 
            txtSchoolYear.BorderStyle = BorderStyle.FixedSingle;
            txtSchoolYear.Location = new Point(12, 215);
            txtSchoolYear.Name = "txtSchoolYear";
            txtSchoolYear.Size = new Size(248, 27);
            txtSchoolYear.TabIndex = 1;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label3.Location = new Point(12, 190);
            label3.Name = "label3";
            label3.Size = new Size(80, 20);
            label3.TabIndex = 1;
            label3.Text = "Niên khóa";
            // 
            // cboGrade
            // 
            cboGrade.DropDownStyle = ComboBoxStyle.DropDownList;
            cboGrade.FormattingEnabled = true;
            cboGrade.Items.AddRange(new object[] { "10", "11", "12" });
            cboGrade.Location = new Point(12, 160);
            cboGrade.Name = "cboGrade";
            cboGrade.Size = new Size(248, 28);
            cboGrade.TabIndex = 1;
            // 
            // btnthem2
            // 
            btnthem2.BackColor = Color.FromArgb(33, 150, 243);
            btnthem2.FlatStyle = FlatStyle.Flat;
            btnthem2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnthem2.ForeColor = Color.White;
            btnthem2.Location = new Point(12, 340);
            btnthem2.Name = "btnthem2";
            btnthem2.Size = new Size(120, 35);
            btnthem2.TabIndex = 1;
            btnthem2.Text = "Thêm";
            btnthem2.UseVisualStyleBackColor = false;
            btnthem2.Click += btnthem2_Click;
            // 
            // txtClassName
            // 
            txtClassName.BorderStyle = BorderStyle.FixedSingle;
            txtClassName.Location = new Point(12, 110);
            txtClassName.Name = "txtClassName";
            txtClassName.Size = new Size(248, 27);
            txtClassName.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label2.Location = new Point(12, 85);
            label2.Name = "label2";
            label2.Size = new Size(60, 20);
            label2.TabIndex = 1;
            label2.Text = "Tên lớp";
            // 
            // txtClass
            // 
            txtClass.BorderStyle = BorderStyle.FixedSingle;
            txtClass.Enabled = false;
            txtClass.Location = new Point(12, 55);
            txtClass.Name = "txtClass";
            txtClass.Size = new Size(248, 27);
            txtClass.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label1.Location = new Point(12, 30);
            label1.Name = "label1";
            label1.Size = new Size(65, 20);
            label1.TabIndex = 1;
            label1.Text = "Mã lớp :";
            // 
            // pnlData
            // 
            pnlData.BackColor = Color.White;
            pnlData.Controls.Add(dgvclass);
            pnlData.Controls.Add(txtSearch);
            pnlData.Controls.Add(btnsearch1);
            pnlData.Dock = DockStyle.Fill;
            pnlData.Location = new Point(280, 0);
            pnlData.Name = "pnlData";
            pnlData.Padding = new Padding(15);
            pnlData.Size = new Size(520, 500);
            pnlData.TabIndex = 1;
            // 
            // dgvclass
            // 
            dgvclass.AllowUserToAddRows = false;
            dgvclass.AllowUserToDeleteRows = false;
            dgvclass.BackgroundColor = Color.White;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(33, 150, 243);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvclass.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvclass.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvclass.Dock = DockStyle.Fill;
            dgvclass.Location = new Point(15, 15);
            dgvclass.Name = "dgvclass";
            dgvclass.RowHeadersWidth = 25;
            dgvclass.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvclass.Size = new Size(490, 470);
            dgvclass.TabIndex = 2;
            dgvclass.CellClick += dgvclass_CellContentClick;
            // 
            // txtSearch
            // 
            txtSearch.BorderStyle = BorderStyle.FixedSingle;
            txtSearch.Font = new Font("Segoe UI", 9F);
            txtSearch.Location = new Point(160, 15);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Nhập tên lớp hoặc năm học...";
            txtSearch.Size = new Size(200, 27);
            txtSearch.TabIndex = 1;
            // 
            // btnsearch1
            // 
            btnsearch1.BackColor = Color.FromArgb(0, 150, 136);
            btnsearch1.FlatStyle = FlatStyle.Flat;
            btnsearch1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnsearch1.ForeColor = Color.White;
            btnsearch1.Location = new Point(370, 13);
            btnsearch1.Name = "btnsearch1";
            btnsearch1.Size = new Size(120, 28);
            btnsearch1.TabIndex = 0;
            btnsearch1.Text = "🔍 Tìm kiếm";
            btnsearch1.UseVisualStyleBackColor = false;
            btnsearch1.Click += btnsearch1_Click;
            // 
            // frmclass
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 500);
            Controls.Add(pnlData);
            Controls.Add(groupBox1);
            Font = new Font("Segoe UI", 9.75F);
            Name = "frmclass";
            Text = "📚 Quản Lý Lớp Học";
            Load += frmclass_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            pnlData.ResumeLayout(false);
            pnlData.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvclass).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private Label label2;
        private TextBox txtClass;
        private Label label1;
        private TextBox txtClassName;
        private Button btnxoa2;
        private Button btnsua2;
        private ComboBox cboGVCN;
        private TextBox txtSchoolYear;
        private Label label3;
        private ComboBox cboGrade;
        private Button btnthem2;
        private Button btnhuy;
        private Button btnLuu;
        private Panel pnlData;
        private DataGridView dgvclass;
        private TextBox txtSearch;
        private Button btnsearch1;
        private Label lblTeacher;
    }
}
