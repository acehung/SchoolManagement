namespace School.UI
{
    partial class frmgiaovien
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
            groupBox1 = new GroupBox();
            cboSubject = new ComboBox();
            btnhuy = new Button();
            btnluu = new Button();
            btnxoa = new Button();
            btnsua = new Button();
            btnthem = new Button();
            txtphonenumber = new TextBox();
            label3 = new Label();
            txtFullname = new TextBox();
            label2 = new Label();
            txtTeacherID = new TextBox();
            label1 = new Label();
            btnsearch = new Button();
            txtSearch = new TextBox();
            dataGridView1 = new DataGridView();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(cboSubject);
            groupBox1.Controls.Add(btnhuy);
            groupBox1.Controls.Add(btnluu);
            groupBox1.Controls.Add(btnxoa);
            groupBox1.Controls.Add(btnsua);
            groupBox1.Controls.Add(btnthem);
            groupBox1.Controls.Add(txtphonenumber);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(txtFullname);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(txtTeacherID);
            groupBox1.Controls.Add(label1);
            groupBox1.Dock = DockStyle.Left;
            groupBox1.Location = new Point(0, 0);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(244, 450);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            groupBox1.Text = "Thông tin Giáo viên";
            // 
            // cboSubject
            // 
            cboSubject.FormattingEnabled = true;
            cboSubject.Location = new Point(31, 175);
            cboSubject.Name = "cboSubject";
            cboSubject.Size = new Size(151, 28);
            cboSubject.TabIndex = 2;
            cboSubject.Text = "Chuyên môn";
            // 
            // btnhuy
            // 
            btnhuy.BackColor = Color.FromArgb(255, 224, 192);
            btnhuy.Location = new Point(68, 346);
            btnhuy.Name = "btnhuy";
            btnhuy.Size = new Size(94, 29);
            btnhuy.TabIndex = 6;
            btnhuy.Text = "Hủy";
            btnhuy.UseVisualStyleBackColor = false;
            // 
            // btnluu
            // 
            btnluu.BackColor = Color.Blue;
            btnluu.Location = new Point(131, 311);
            btnluu.Name = "btnluu";
            btnluu.Size = new Size(94, 29);
            btnluu.TabIndex = 5;
            btnluu.Text = "Lưu";
            btnluu.UseVisualStyleBackColor = false;
            btnluu.Click += btnluu_Click;
            // 
            // btnxoa
            // 
            btnxoa.BackColor = Color.Lime;
            btnxoa.Location = new Point(6, 311);
            btnxoa.Name = "btnxoa";
            btnxoa.Size = new Size(94, 29);
            btnxoa.TabIndex = 4;
            btnxoa.Text = "Xóa";
            btnxoa.UseVisualStyleBackColor = false;
            btnxoa.Click += btnxoa_Click;
            // 
            // btnsua
            // 
            btnsua.BackColor = Color.FromArgb(255, 255, 128);
            btnsua.Location = new Point(131, 258);
            btnsua.Name = "btnsua";
            btnsua.Size = new Size(94, 29);
            btnsua.TabIndex = 2;
            btnsua.Text = "Sửa";
            btnsua.UseVisualStyleBackColor = false;
            btnsua.Click += btnsua_Click;
            // 
            // btnthem
            // 
            btnthem.BackColor = Color.Red;
            btnthem.Cursor = Cursors.Cross;
            btnthem.ForeColor = Color.Black;
            btnthem.Location = new Point(4, 258);
            btnthem.Name = "btnthem";
            btnthem.Size = new Size(94, 29);
            btnthem.TabIndex = 3;
            btnthem.Text = "Thêm";
            btnthem.UseVisualStyleBackColor = false;
            btnthem.Click += btnthem_Click;
            // 
            // txtphonenumber
            // 
            txtphonenumber.Location = new Point(110, 123);
            txtphonenumber.Name = "txtphonenumber";
            txtphonenumber.Size = new Size(125, 27);
            txtphonenumber.TabIndex = 2;
            txtphonenumber.TextChanged += txtphonenumber_TextChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(4, 130);
            label3.Name = "label3";
            label3.Size = new Size(100, 20);
            label3.TabIndex = 2;
            label3.Text = "Số điên thoại:";
            // 
            // txtFullname
            // 
            txtFullname.Location = new Point(110, 85);
            txtFullname.Name = "txtFullname";
            txtFullname.Size = new Size(125, 27);
            txtFullname.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 88);
            label2.Name = "label2";
            label2.Size = new Size(76, 20);
            label2.TabIndex = 2;
            label2.Text = "Họ và tên:";
            // 
            // txtTeacherID
            // 
            txtTeacherID.Location = new Point(110, 35);
            txtTeacherID.Name = "txtTeacherID";
            txtTeacherID.Size = new Size(125, 27);
            txtTeacherID.TabIndex = 2;
            txtTeacherID.TextChanged += txtTeacherID_TextChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(6, 42);
            label1.Name = "label1";
            label1.Size = new Size(98, 20);
            label1.TabIndex = 2;
            label1.Text = "Mã giáo viên:";
            // 
            // btnsearch
            // 
            btnsearch.Location = new Point(410, 79);
            btnsearch.Name = "btnsearch";
            btnsearch.Size = new Size(94, 29);
            btnsearch.TabIndex = 2;
            btnsearch.Text = "Tìm kiếm";
            btnsearch.UseVisualStyleBackColor = true;
            btnsearch.Click += btnsearch_Click;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(537, 79);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(125, 27);
            txtSearch.TabIndex = 3;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Dock = DockStyle.Bottom;
            dataGridView1.Location = new Point(244, 262);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(556, 188);
            dataGridView1.TabIndex = 4;
            dataGridView1.CellClick += dataGridView1_CellContentClick;
            // 
            // frmgiaovien
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dataGridView1);
            Controls.Add(txtSearch);
            Controls.Add(btnsearch);
            Controls.Add(groupBox1);
            Name = "frmgiaovien";
            Text = "Quản lí giáo viên";
            Load += frmgiaovien_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox groupBox1;
        private Label label1;
        private TextBox txtphonenumber;
        private Label label3;
        private TextBox txtFullname;
        private Label label2;
        private TextBox txtTeacherID;
        private ComboBox cboSubject;
        private Button btnhuy;
        private Button btnluu;
        private Button btnxoa;
        private Button btnsua;
        private Button btnthem;
        private Button btnsearch;
        private TextBox txtSearch;
        private DataGridView dataGridView1;
    }
}