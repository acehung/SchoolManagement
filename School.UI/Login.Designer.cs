namespace School.UI
{
    partial class frmlogin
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
            label1 = new Label();
            txttaikhoan = new TextBox();
            label2 = new Label();
            txtmatkhau = new TextBox();
            btndangnhap = new Button();
            btnthoat = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(137, 136);
            label1.Name = "label1";
            label1.Size = new Size(71, 20);
            label1.TabIndex = 0;
            label1.Text = "Tài khoản";
            // 
            // txttaikhoan
            // 
            txttaikhoan.Location = new Point(247, 133);
            txttaikhoan.Name = "txttaikhoan";
            txttaikhoan.Size = new Size(125, 27);
            txttaikhoan.TabIndex = 1;
            txttaikhoan.TextChanged += txttaikhoan_TextChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(138, 183);
            label2.Name = "label2";
            label2.Size = new Size(70, 20);
            label2.TabIndex = 2;
            label2.Text = "Mật khẩu";
            // 
            // txtmatkhau
            // 
            txtmatkhau.Location = new Point(247, 180);
            txtmatkhau.Name = "txtmatkhau";
            txtmatkhau.Size = new Size(125, 27);
            txtmatkhau.TabIndex = 3;
            // 
            // btndangnhap
            // 
            btndangnhap.Location = new Point(79, 274);
            btndangnhap.Name = "btndangnhap";
            btndangnhap.Size = new Size(129, 47);
            btndangnhap.TabIndex = 4;
            btndangnhap.Text = "Đăng nhập";
            btndangnhap.UseVisualStyleBackColor = true;
            btndangnhap.Click += btndangnhap_Click;
            // 
            // btnthoat
            // 
            btnthoat.Location = new Point(252, 269);
            btnthoat.Name = "btnthoat";
            btnthoat.Size = new Size(139, 52);
            btnthoat.TabIndex = 5;
            btnthoat.Text = "Thoát";
            btnthoat.UseVisualStyleBackColor = true;
            btnthoat.Click += btnthoat_Click;
            // 
            // frmlogin
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImageLayout = ImageLayout.Center;
            ClientSize = new Size(800, 450);
            Controls.Add(btnthoat);
            Controls.Add(btndangnhap);
            Controls.Add(txtmatkhau);
            Controls.Add(label2);
            Controls.Add(txttaikhoan);
            Controls.Add(label1);
            Name = "frmlogin";
            Text = "Login";
            Click += btndangnhap_Click;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txttaikhoan;
        private Label label2;
        private TextBox txtmatkhau;
        private Button btndangnhap;
        private Button btnthoat;
    }
}