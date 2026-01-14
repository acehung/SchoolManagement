namespace School.UI
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panel1 = new Panel();
            btnmonhoc = new Button();
            btndiem = new Button();
            btngiaovien = new Button();
            btnhocsinh = new Button();
            btnlophoc = new Button();
            btnthongke = new Button();
            pnlnoidung = new Panel();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.RoyalBlue;
            panel1.Controls.Add(btnmonhoc);
            panel1.Controls.Add(btndiem);
            panel1.Controls.Add(btngiaovien);
            panel1.Controls.Add(btnhocsinh);
            panel1.Controls.Add(btnlophoc);
            panel1.Controls.Add(btnthongke);
            panel1.Dock = DockStyle.Left;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(218, 450);
            panel1.TabIndex = 0;
            // 
            // btnmonhoc
            // 
            btnmonhoc.Dock = DockStyle.Top;
            btnmonhoc.FlatStyle = FlatStyle.Flat;
            btnmonhoc.Location = new Point(0, 149);
            btnmonhoc.Name = "btnmonhoc";
            btnmonhoc.Size = new Size(218, 29);
            btnmonhoc.TabIndex = 0;
            btnmonhoc.Text = "Môn học";
            btnmonhoc.UseVisualStyleBackColor = true;
            btnmonhoc.Click += btnmonhoc_Click;
            // 
            // btndiem
            // 
            btndiem.Dock = DockStyle.Top;
            btndiem.FlatStyle = FlatStyle.Flat;
            btndiem.Location = new Point(0, 116);
            btndiem.Name = "btndiem";
            btndiem.Size = new Size(218, 33);
            btndiem.TabIndex = 0;
            btndiem.Text = "Điểm số";
            btndiem.UseVisualStyleBackColor = true;
            btndiem.Visible = false;
            btndiem.Click += btndiem_Click;
            // 
            // btngiaovien
            // 
            btngiaovien.Dock = DockStyle.Top;
            btngiaovien.FlatStyle = FlatStyle.Flat;
            btngiaovien.Location = new Point(0, 87);
            btngiaovien.Name = "btngiaovien";
            btngiaovien.Size = new Size(218, 29);
            btngiaovien.TabIndex = 4;
            btngiaovien.Text = "Giáo viên";
            btngiaovien.UseVisualStyleBackColor = true;
            btngiaovien.Click += btngiaovien_Click;
            // 
            // btnhocsinh
            // 
            btnhocsinh.Dock = DockStyle.Top;
            btnhocsinh.FlatStyle = FlatStyle.Flat;
            btnhocsinh.Location = new Point(0, 58);
            btnhocsinh.Name = "btnhocsinh";
            btnhocsinh.Size = new Size(218, 29);
            btnhocsinh.TabIndex = 1;
            btnhocsinh.Text = "Học sinh";
            btnhocsinh.UseVisualStyleBackColor = true;
            btnhocsinh.Click += button1_Click;
            // 
            // btnlophoc
            // 
            btnlophoc.Dock = DockStyle.Top;
            btnlophoc.FlatStyle = FlatStyle.Flat;
            btnlophoc.Location = new Point(0, 29);
            btnlophoc.Name = "btnlophoc";
            btnlophoc.Size = new Size(218, 29);
            btnlophoc.TabIndex = 2;
            btnlophoc.Text = "Lớp học";
            btnlophoc.UseVisualStyleBackColor = true;
            btnlophoc.Click += btnlophoc_Click;
            // 
            // btnthongke
            // 
            btnthongke.Dock = DockStyle.Top;
            btnthongke.FlatStyle = FlatStyle.Flat;
            btnthongke.Location = new Point(0, 0);
            btnthongke.Name = "btnthongke";
            btnthongke.Size = new Size(218, 29);
            btnthongke.TabIndex = 3;
            btnthongke.Text = "Thống kê";
            btnthongke.UseVisualStyleBackColor = true;
            btnthongke.Click += btnthongke_Click;
            // 
            // pnlnoidung
            // 
            pnlnoidung.BackColor = SystemColors.MenuHighlight;
            pnlnoidung.Dock = DockStyle.Fill;
            pnlnoidung.Location = new Point(218, 0);
            pnlnoidung.Name = "pnlnoidung";
            pnlnoidung.Size = new Size(582, 450);
            pnlnoidung.TabIndex = 1;
            pnlnoidung.Paint += pnlnoidung_Paint;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Azure;
            ClientSize = new Size(800, 450);
            Controls.Add(pnlnoidung);
            Controls.Add(panel1);
            Name = "Form1";
            Text = "Quản lí trường học";
            Load += Form1_Load;
            panel1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Button btnhocsinh;
        private Button btnlophoc;
        private Button btnthongke;
        private Button btngiaovien;
        private Panel pnlnoidung;
        private Button btndiem;
        private Button btnmonhoc;
    }
}
