namespace School.UI
{
    partial class frmmonhoc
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
            grttm = new GroupBox();
            cbogiaovien = new ComboBox();
            btnboqua = new Button();
            btnluu = new Button();
            btnxoa3 = new Button();
            btnsua2 = new Button();
            btnthem1 = new Button();
            txtsotiet = new TextBox();
            label2 = new Label();
            txttenmonhoc = new TextBox();
            l = new Label();
            txtmamonhoc = new TextBox();
            label1 = new Label();
            pnlsearch = new Panel();
            dgvmonhoc = new DataGridView();
            btntimkiem = new Button();
            txttimkiem = new TextBox();
            lbltimkiem = new Label();
            grttm.SuspendLayout();
            pnlsearch.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvmonhoc).BeginInit();
            SuspendLayout();
            // 
            // grttm
            // 
            grttm.Controls.Add(cbogiaovien);
            grttm.Controls.Add(btnboqua);
            grttm.Controls.Add(btnluu);
            grttm.Controls.Add(btnxoa3);
            grttm.Controls.Add(btnsua2);
            grttm.Controls.Add(btnthem1);
            grttm.Controls.Add(txtsotiet);
            grttm.Controls.Add(label2);
            grttm.Controls.Add(txttenmonhoc);
            grttm.Controls.Add(l);
            grttm.Controls.Add(txtmamonhoc);
            grttm.Controls.Add(label1);
            grttm.Dock = DockStyle.Left;
            grttm.Location = new Point(0, 0);
            grttm.Name = "grttm";
            grttm.Size = new Size(384, 450);
            grttm.TabIndex = 0;
            grttm.TabStop = false;
            grttm.Text = "Thông tin môn học:";
            // 
            // cbogiaovien
            // 
            cbogiaovien.DropDownStyle = ComboBoxStyle.DropDownList;
            cbogiaovien.FormattingEnabled = true;
            cbogiaovien.Location = new Point(121, 188);
            cbogiaovien.Name = "cbogiaovien";
            cbogiaovien.Size = new Size(151, 28);
            cbogiaovien.TabIndex = 4;
            cbogiaovien.SelectedIndexChanged += cbogiaovien_SelectedIndexChanged;
            // 
            // btnboqua
            // 
            btnboqua.Location = new Point(234, 345);
            btnboqua.Name = "btnboqua";
            btnboqua.Size = new Size(94, 29);
            btnboqua.TabIndex = 1;
            btnboqua.Text = "Bỏ qua";
            btnboqua.UseVisualStyleBackColor = true;
            btnboqua.Click += btnboqua_Click;
            // 
            // btnluu
            // 
            btnluu.Location = new Point(21, 345);
            btnluu.Name = "btnluu";
            btnluu.Size = new Size(94, 29);
            btnluu.TabIndex = 1;
            btnluu.Text = "Lưu";
            btnluu.UseVisualStyleBackColor = true;
            btnluu.Click += btnluu_Click;
            // 
            // btnxoa3
            // 
            btnxoa3.Location = new Point(133, 274);
            btnxoa3.Name = "btnxoa3";
            btnxoa3.Size = new Size(89, 41);
            btnxoa3.TabIndex = 1;
            btnxoa3.Text = "Xóa";
            btnxoa3.UseVisualStyleBackColor = true;
            btnxoa3.Click += btnxoa3_Click;
            // 
            // btnsua2
            // 
            btnsua2.Location = new Point(234, 222);
            btnsua2.Name = "btnsua2";
            btnsua2.Size = new Size(94, 29);
            btnsua2.TabIndex = 1;
            btnsua2.Text = "Sửa";
            btnsua2.UseVisualStyleBackColor = true;
            btnsua2.Click += btnsua2_Click;
            // 
            // btnthem1
            // 
            btnthem1.Location = new Point(20, 222);
            btnthem1.Name = "btnthem1";
            btnthem1.Size = new Size(94, 29);
            btnthem1.TabIndex = 1;
            btnthem1.Text = "Thêm";
            btnthem1.UseVisualStyleBackColor = true;
            btnthem1.Click += btnthem1_Click;
            // 
            // txtsotiet
            // 
            txtsotiet.Location = new Point(121, 140);
            txtsotiet.Name = "txtsotiet";
            txtsotiet.Size = new Size(125, 27);
            txtsotiet.TabIndex = 1;
            txtsotiet.TextChanged += txtsotiet_TextChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(60, 140);
            label2.Name = "label2";
            label2.Size = new Size(55, 20);
            label2.TabIndex = 1;
            label2.Text = "Số tiết:";
            // 
            // txttenmonhoc
            // 
            txttenmonhoc.Location = new Point(121, 98);
            txttenmonhoc.Name = "txttenmonhoc";
            txttenmonhoc.Size = new Size(125, 27);
            txttenmonhoc.TabIndex = 1;
            // 
            // l
            // 
            l.AutoSize = true;
            l.Location = new Point(18, 98);
            l.Name = "l";
            l.Size = new Size(97, 20);
            l.TabIndex = 2;
            l.Text = "Tên môn học:";
            // 
            // txtmamonhoc
            // 
            txtmamonhoc.Location = new Point(121, 49);
            txtmamonhoc.Name = "txtmamonhoc";
            txtmamonhoc.Size = new Size(125, 27);
            txtmamonhoc.TabIndex = 1;
            txtmamonhoc.TextChanged += txtmamonhoc_TextChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(20, 56);
            label1.Name = "label1";
            label1.Size = new Size(95, 20);
            label1.TabIndex = 1;
            label1.Text = "Mã môn học:";
            // 
            // pnlsearch
            // 
            pnlsearch.Controls.Add(dgvmonhoc);
            pnlsearch.Controls.Add(btntimkiem);
            pnlsearch.Controls.Add(txttimkiem);
            pnlsearch.Controls.Add(lbltimkiem);
            pnlsearch.Dock = DockStyle.Fill;
            pnlsearch.Location = new Point(384, 0);
            pnlsearch.Name = "pnlsearch";
            pnlsearch.Size = new Size(416, 450);
            pnlsearch.TabIndex = 1;
            // 
            // dgvmonhoc
            // 
            dgvmonhoc.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvmonhoc.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvmonhoc.Dock = DockStyle.Bottom;
            dgvmonhoc.Location = new Point(0, 262);
            dgvmonhoc.MultiSelect = false;
            dgvmonhoc.Name = "dgvmonhoc";
            dgvmonhoc.ReadOnly = true;
            dgvmonhoc.RowHeadersWidth = 51;
            dgvmonhoc.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvmonhoc.Size = new Size(416, 188);
            dgvmonhoc.TabIndex = 3;
            dgvmonhoc.CellContentClick += dgvmonhoc_CellContentClick;
            // 
            // btntimkiem
            // 
            btntimkiem.Location = new Point(104, 129);
            btntimkiem.Name = "btntimkiem";
            btntimkiem.Size = new Size(94, 29);
            btntimkiem.TabIndex = 2;
            btntimkiem.Text = "Tìm kiếm";
            btntimkiem.UseVisualStyleBackColor = true;
            btntimkiem.Click += btntimkiem_Click;
            // 
            // txttimkiem
            // 
            txttimkiem.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txttimkiem.Location = new Point(173, 66);
            txttimkiem.Name = "txttimkiem";
            txttimkiem.Size = new Size(131, 27);
            txttimkiem.TabIndex = 1;
            txttimkiem.TextChanged += textBox1_TextChanged;
            // 
            // lbltimkiem
            // 
            lbltimkiem.AutoSize = true;
            lbltimkiem.Location = new Point(35, 73);
            lbltimkiem.Name = "lbltimkiem";
            lbltimkiem.Size = new Size(132, 20);
            lbltimkiem.TabIndex = 0;
            lbltimkiem.Text = "Tìm kiếm môn học";
            lbltimkiem.Click += lbltimkiem_Click;
            // 
            // frmmonhoc
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(pnlsearch);
            Controls.Add(grttm);
            Name = "frmmonhoc";
            Text = "frmmonhoc";
            Load += frmmonhoc_Load;
            grttm.ResumeLayout(false);
            grttm.PerformLayout();
            pnlsearch.ResumeLayout(false);
            pnlsearch.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvmonhoc).EndInit();
            ResumeLayout(false);
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            
        }

        #endregion

        private GroupBox grttm;
        private TextBox txtmamonhoc;
        private Label label1;
        private Button btnsua2;
        private Button btnthem1;
        private TextBox txtsotiet;
        private Label label2;
        private TextBox txttenmonhoc;
        private Label l;
        private Button btnxoa3;
        private Button btnboqua;
        private Button btnluu;
        private Panel pnlsearch;
        private TextBox txttimkiem;
        private Label lbltimkiem;
        private DataGridView dgvmonhoc;
        private Button btntimkiem;
        private ComboBox cbogiaovien;
    }
}