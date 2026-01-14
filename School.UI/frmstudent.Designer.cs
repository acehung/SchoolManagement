namespace School.UI
{
    partial class frmstudent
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
            panelstudent = new Panel();
            dataGridView1 = new DataGridView();
            btnhuy = new Button();
            btnxoa = new Button();
            btnsua = new Button();
            btnluu = new Button();
            btnthem = new Button();
            btntimkiem = new Button();
            txttimkiem = new TextBox();
            groupBox1 = new GroupBox();
            cbolophoc = new ComboBox();
            rdonu = new RadioButton();
            rdonam = new RadioButton();
            dtpngaysinh = new DateTimePicker();
            txthoten = new TextBox();
            lblhoten = new Label();
            txtmahs = new TextBox();
            lblmahs = new Label();
            panelstudent.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // panelstudent
            // 
            panelstudent.Controls.Add(dataGridView1);
            panelstudent.Controls.Add(btnhuy);
            panelstudent.Controls.Add(btnxoa);
            panelstudent.Controls.Add(btnsua);
            panelstudent.Controls.Add(btnluu);
            panelstudent.Controls.Add(btnthem);
            panelstudent.Controls.Add(btntimkiem);
            panelstudent.Controls.Add(txttimkiem);
            panelstudent.Dock = DockStyle.Top;
            panelstudent.Location = new Point(0, 0);
            panelstudent.Name = "panelstudent";
            panelstudent.Size = new Size(1201, 323);
            panelstudent.TabIndex = 0;
            panelstudent.Paint += panelstudent_Paint;
            // 
            // dataGridView1
            // 
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Dock = DockStyle.Right;
            dataGridView1.Location = new Point(341, 0);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.Size = new Size(860, 323);
            dataGridView1.TabIndex = 7;
            dataGridView1.CellClick += dataGridView1_CellContentClick;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick_1;
            dataGridView1.CellFormatting += dataGridView1_CellFormatting;
            // 
            // btnhuy
            // 
            btnhuy.Location = new Point(48, 277);
            btnhuy.Name = "btnhuy";
            btnhuy.Size = new Size(94, 29);
            btnhuy.TabIndex = 6;
            btnhuy.Text = "Hủy";
            btnhuy.UseVisualStyleBackColor = true;
            btnhuy.Click += btnhuy_Click;
            // 
            // btnxoa
            // 
            btnxoa.Location = new Point(48, 184);
            btnxoa.Name = "btnxoa";
            btnxoa.Size = new Size(94, 29);
            btnxoa.TabIndex = 5;
            btnxoa.Text = "Xóa";
            btnxoa.UseVisualStyleBackColor = true;
            btnxoa.Click += btnxoa_Click;
            // 
            // btnsua
            // 
            btnsua.Location = new Point(48, 132);
            btnsua.Name = "btnsua";
            btnsua.Size = new Size(94, 29);
            btnsua.TabIndex = 4;
            btnsua.Text = "Sửa";
            btnsua.UseVisualStyleBackColor = true;
            btnsua.Click += btnsua_Click;
            // 
            // btnluu
            // 
            btnluu.Location = new Point(48, 230);
            btnluu.Name = "btnluu";
            btnluu.Size = new Size(94, 29);
            btnluu.TabIndex = 3;
            btnluu.Text = "Lưu";
            btnluu.UseVisualStyleBackColor = true;
            btnluu.Click += btnluu_Click;
            // 
            // btnthem
            // 
            btnthem.Location = new Point(48, 84);
            btnthem.Name = "btnthem";
            btnthem.Size = new Size(94, 29);
            btnthem.TabIndex = 2;
            btnthem.Text = "Thêm";
            btnthem.UseVisualStyleBackColor = true;
            btnthem.Click += btnthem_Click;
            // 
            // btntimkiem
            // 
            btntimkiem.Location = new Point(48, 32);
            btntimkiem.Name = "btntimkiem";
            btntimkiem.Size = new Size(94, 29);
            btntimkiem.TabIndex = 1;
            btntimkiem.Text = "Tìm kiếm";
            btntimkiem.UseVisualStyleBackColor = true;
            btntimkiem.Click += btntimkiem_Click;
            // 
            // txttimkiem
            // 
            txttimkiem.Location = new Point(184, 34);
            txttimkiem.Name = "txttimkiem";
            txttimkiem.Size = new Size(125, 27);
            txttimkiem.TabIndex = 0;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(cbolophoc);
            groupBox1.Controls.Add(rdonu);
            groupBox1.Controls.Add(rdonam);
            groupBox1.Controls.Add(dtpngaysinh);
            groupBox1.Controls.Add(txthoten);
            groupBox1.Controls.Add(lblhoten);
            groupBox1.Controls.Add(txtmahs);
            groupBox1.Controls.Add(lblmahs);
            groupBox1.Location = new Point(0, 329);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(788, 117);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            groupBox1.Text = "Thông tin sinh viên";
            // 
            // cbolophoc
            // 
            cbolophoc.FormattingEnabled = true;
            cbolophoc.Location = new Point(546, 35);
            cbolophoc.Name = "cbolophoc";
            cbolophoc.Size = new Size(151, 28);
            cbolophoc.TabIndex = 7;
            cbolophoc.Text = "lớp học";
            cbolophoc.SelectedIndexChanged += cbolophoc_SelectedIndexChanged;
            // 
            // rdonu
            // 
            rdonu.AutoSize = true;
            rdonu.Location = new Point(317, 77);
            rdonu.Name = "rdonu";
            rdonu.Size = new Size(47, 24);
            rdonu.TabIndex = 6;
            rdonu.TabStop = true;
            rdonu.Text = "nữ";
            rdonu.UseVisualStyleBackColor = true;
            // 
            // rdonam
            // 
            rdonam.AutoSize = true;
            rdonam.Location = new Point(236, 77);
            rdonam.Name = "rdonam";
            rdonam.Size = new Size(59, 24);
            rdonam.TabIndex = 5;
            rdonam.TabStop = true;
            rdonam.Text = "nam";
            rdonam.UseVisualStyleBackColor = true;
            // 
            // dtpngaysinh
            // 
            dtpngaysinh.Location = new Point(236, 35);
            dtpngaysinh.Name = "dtpngaysinh";
            dtpngaysinh.Size = new Size(250, 27);
            dtpngaysinh.TabIndex = 4;
            // 
            // txthoten
            // 
            txthoten.Location = new Point(66, 72);
            txthoten.Name = "txthoten";
            txthoten.Size = new Size(125, 27);
            txthoten.TabIndex = 3;
            // 
            // lblhoten
            // 
            lblhoten.AutoSize = true;
            lblhoten.Location = new Point(6, 79);
            lblhoten.Name = "lblhoten";
            lblhoten.Size = new Size(54, 20);
            lblhoten.TabIndex = 2;
            lblhoten.Text = "Họ tên";
            // 
            // txtmahs
            // 
            txtmahs.Location = new Point(66, 35);
            txtmahs.Name = "txtmahs";
            txtmahs.Size = new Size(125, 27);
            txtmahs.TabIndex = 1;
            // 
            // lblmahs
            // 
            lblmahs.AutoSize = true;
            lblmahs.Location = new Point(12, 38);
            lblmahs.Name = "lblmahs";
            lblmahs.Size = new Size(48, 20);
            lblmahs.TabIndex = 0;
            lblmahs.Text = "Mã hs";
            // 
            // frmstudent
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1201, 450);
            Controls.Add(groupBox1);
            Controls.Add(panelstudent);
            Name = "frmstudent";
            Text = " Quản lí học sinh";
            Load += frmstudent_Load;
            panelstudent.ResumeLayout(false);
            panelstudent.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelstudent;
        private Button btntimkiem;
        private TextBox txttimkiem;
        private Button btnhuy;
        private Button btnxoa;
        private Button btnsua;
        private Button btnluu;
        private Button btnthem;
        private DataGridView dataGridView1;
        private GroupBox groupBox1;
        private DateTimePicker dtpngaysinh;
        private TextBox txthoten;
        private Label lblhoten;
        private TextBox txtmahs;
        private Label lblmahs;
        private RadioButton rdonam;
        private ComboBox cbolophoc;
        private RadioButton rdonu;
    }
}