namespace School.UI

{
    using School.BLL;
    using School.DAL;
    using School.DAL.Models;

    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var context = new SchoolContext();
            var repository = new StudentRepository(context);
            var service = new sstudentservice(repository);
            Openfrmstudent(new frmstudent(service, context));
        }
        private Form currentfrmstudent = null;

        private void Openfrmstudent(Form frmstudent)
        {
            if (this.pnlnoidung.Controls.Count > 0)
                this.pnlnoidung.Controls.RemoveAt(0);
            frmstudent.TopLevel = false;
            frmstudent.FormBorderStyle = FormBorderStyle.None;
            frmstudent.Dock = DockStyle.Fill;
            this.pnlnoidung.Controls.Add(frmstudent);
            this.pnlnoidung.Tag = frmstudent;
            frmstudent.Show();
        }

        private void btnmonhoc_Click(object sender, EventArgs e)
        {
            var context = new SchoolContext();
            var subjectRepository = new subjectrepository(context);
            var subjectService = new subjectservice(subjectRepository);
            
            var teacherRepository = new teacherrepository(context);
            var teacherService = new teacherservice(teacherRepository);
            
            Openfrmmonhoc(new frmmonhoc(subjectService, teacherService));
        }
        private void Openfrmmonhoc(Form frmmonhoc)
        {
            if (this.pnlnoidung.Controls.Count > 0)
                this.pnlnoidung.Controls.RemoveAt(0);
            frmmonhoc.TopLevel = false;
            frmmonhoc.FormBorderStyle = FormBorderStyle.None;
            frmmonhoc.Dock = DockStyle.Fill;
            this.pnlnoidung.Controls.Add(frmmonhoc);
            this.pnlnoidung.Tag = frmmonhoc;
            frmmonhoc.Show();
        }

        private void btnlophoc_Click(object sender, EventArgs e)
        {
            Openfrmclass(new frmclass());
        }
        private void Openfrmclass(Form frmclass)
        {
            if (this.pnlnoidung.Controls.Count > 0)
                this.pnlnoidung.Controls.RemoveAt(0);
            frmclass.TopLevel = false;
            frmclass.FormBorderStyle = FormBorderStyle.None;
            frmclass.Dock = DockStyle.Fill;
            this.pnlnoidung.Controls.Add(frmclass);
            this.pnlnoidung.Tag = frmclass;
            frmclass.Show();
        }

        private void btndiem_Click(object sender, EventArgs e)
        {

        }

        private void btnthongke_Click(object sender, EventArgs e)
        {
            Openfrmthongke(new frmthongke());

        }
        private void Openfrmthongke(Form frmthongke)
        {
            if (this.pnlnoidung.Controls.Count > 0)
                this.pnlnoidung.Controls.RemoveAt(0);
            frmthongke.TopLevel = false;
            frmthongke.FormBorderStyle = FormBorderStyle.None;
            frmthongke.Dock = DockStyle.Fill;
            this.pnlnoidung.Controls.Add(frmthongke);
            this.pnlnoidung.Tag = frmthongke;
            frmthongke.Show();
        }

        private void btngiaovien_Click(object sender, EventArgs e)
        {
            Openfrmgiaovien(new frmgiaovien());
        }
        private void Openfrmgiaovien(Form frmgiaovien)
        {
            if (this.pnlnoidung.Controls.Count > 0)
                this.pnlnoidung.Controls.RemoveAt(0);
            frmgiaovien.TopLevel = false;
            frmgiaovien.FormBorderStyle = FormBorderStyle.None;
            frmgiaovien.Dock = DockStyle.Fill;
            this.pnlnoidung.Controls.Add(frmgiaovien);
            this.pnlnoidung.Tag = frmgiaovien;
            frmgiaovien.Show();
        }

        private void pnlnoidung_Paint(object sender, PaintEventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            
            if (Usersession.CurrentUser == null)
            {
                return;
            }

            string role = Usersession.CurrentUser.Role ?? "";
            string fullName = Usersession.CurrentUser.FullName ?? Usersession.CurrentUser.Username;

            this.Text = $"Hệ Thống Quản Lý Trường Học - Xin chào {fullName} ({role})";
            
            if (role == "Student")
            {
                btnlophoc.Enabled = false;
                btngiaovien.Enabled = false;
                btnmonhoc.Enabled = false;
                btnhocsinh.Enabled =true;
                btnthongke.Enabled = false;
            }
            else if (role == "Admin")
            {
                btnthongke.Enabled = true;
            }
            else if (role == "Teacher")
            {
                btnlophoc.Enabled = false;
                btngiaovien.Enabled = true;
                btnmonhoc.Enabled = false;
                btnhocsinh.Enabled = false;
                btnthongke.Enabled = true;
            }
        }
    }
}