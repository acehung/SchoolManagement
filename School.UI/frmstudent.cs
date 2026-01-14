using School.BLL;
using School.DAL;
using School.DAL.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
namespace School.UI
{
    public partial class frmstudent : Form
    {
        private const bool V = true;
        private List<Student> _studentservicesGoc = new List<Student>();
        private readonly sstudentservice _studentService;
        private readonly classservice _classService;
        private readonly SchoolContext _context;
        private int _id = 0;

        public frmstudent(sstudentservice studentService, SchoolContext context)
        {
            InitializeComponent();
            _studentService = studentService;
            _context = context;
            _classService = new classservice(_context);
        }

        private async void frmstudent_Load(object sender, EventArgs e)
        {
            try
            {
                // Load classes to combobox
                await LoadClasstoComboBox();

                // Load students
                var listfromDB = await _studentService.GetAllStudentsAsync();
                _studentservicesGoc = new List<Student>(listfromDB);
                dataGridView1.DataSource = listfromDB;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading students: " + ex.Message);
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                // 1. Lấy dòng hiện tại
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];


                if (row.Cells["StudentId"].Value != null)
                {
                    _id = Convert.ToInt32(row.Cells["StudentId"].Value);
                }


                txthoten.Text = row.Cells["FullName"].Value?.ToString();


                if (row.Cells["DateOfBirth"].Value != null)
                {

                    var dateVal = row.Cells["DateOfBirth"].Value;
                    if (dateVal is DateOnly d)
                        dtpngaysinh.Value = d.ToDateTime(TimeOnly.MinValue);
                    else if (dateVal is DateTime dt)
                        dtpngaysinh.Value = dt;
                }


                string sex = row.Cells["Sex"].Value?.ToString();
                if (sex == "Nam") rdonam.Checked = true;
                else rdonu.Checked = true;
            }

        }

        private async void btnluu_Click(object sender, EventArgs e)
        {
            Student student = new Student();
            student.FullName = txthoten.Text;
            student.DateOfBirth = DateOnly.FromDateTime(dtpngaysinh.Value);
            student.Sex = rdonam.Checked ? "Nam" : "Nữ";

            string ketqua = await _studentService.AddStudentAsync(student);
            MessageBox.Show(ketqua);

            if (ketqua == "Thêm thành công!")
            {
                var students = await _studentService.GetAllStudentsAsync();
                dataGridView1.DataSource = students;
            }
        }

        private void panelstudent_Paint(object sender, PaintEventArgs e)
        {

        }

        private async void btnsua_Click(object sender, EventArgs e)
        {
            if (_id == 0)
            {
                MessageBox.Show("Vui lòng chọn học sinh cần sửa!");
                return;
            }

            if (string.IsNullOrWhiteSpace(txthoten.Text))
            {
                MessageBox.Show("Vui lòng nhập tên học sinh.");
                return;
            }

            var student = new Student();
            student.StudentId = _id;
            student.FullName = txthoten.Text;
            student.DateOfBirth = DateOnly.FromDateTime(dtpngaysinh.Value);
            student.Sex = rdonam.Checked ? "Nam" : "Nữ";

            // Add ClassId update
            if (cbolophoc.SelectedValue != null && int.TryParse(cbolophoc.SelectedValue.ToString(), out int classId))
            {
                student.ClassId = classId;
            }

            string ketqua = await _studentService.UpdateStudent(student);
            MessageBox.Show(ketqua);

            if (ketqua == "Cập nhật thành công!")
            {
                frmstudent_Load(sender, e);
                btnhuy_Click(sender, e);
            }
        }

        private async void btnxoa_Click(object sender, EventArgs e)
        {
            if (_id == 0)
            {
                MessageBox.Show("Vui lòng chọn học sinh cần xóa!");
                return;
            }

            var confirm = MessageBox.Show("Bạn có chắc muốn xóa không?", "Xác nhận", MessageBoxButtons.YesNo);
            if (confirm == DialogResult.Yes)
            {

                string ketqua = await _studentService.DeleteStudent(_id);

                MessageBox.Show(ketqua);


                _id = 0;
                frmstudent_Load(sender, e);


                btnhuy_Click(sender, e);
            }

        }

        private async void btnthem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txthoten.Text))
            {
                MessageBox.Show("Vui lòng nhập tên học sinh.");
                return;
            }

            
            if (cbolophoc.SelectedIndex == -1 || cbolophoc.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn lớp học!");
                return;
            }

            
            var student = new Student();
            student.FullName = txthoten.Text;
            student.DateOfBirth = DateOnly.FromDateTime(dtpngaysinh.Value);
            student.Sex = rdonam.Checked ? "Nam" : "Nữ";

            
            try
            {
                student.ClassId = Convert.ToInt32(cbolophoc.SelectedValue);
            }
            catch
            {
                MessageBox.Show("Lỗi chọn lớp (Giá trị ID không hợp lệ).");
                return;
            }

            
            string ketqua = await _studentService.AddStudentAsync(student);
            MessageBox.Show(ketqua);

            if (ketqua == "Thêm thành công!")
            {
                
                var students = await _studentService.GetAllStudentsAsync();

                 

                dataGridView1.DataSource = students;

                
                btnhuy_Click(sender, e);
            }
        }

        private async void btntimkiem_Click(object sender, EventArgs e)
        {
            try
            {
                string keyword = txttimkiem.Text?.Trim() ?? "";


                if (string.IsNullOrEmpty(keyword))
                {
                    dataGridView1.DataSource = _studentservicesGoc;
                    return;

                }

                var ketqua = _studentservicesGoc.Where(t => t.FullName != null && t.FullName.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0).ToList();
                dataGridView1.DataSource = ketqua;



            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tìm kiếm: {ex.Message}");
            }
        }

        private async void btnhuy_Click(object sender, EventArgs e)
        {
            txthoten.Text = "";
            dtpngaysinh.Value = DateTime.Now;
            rdonam.Checked = true;
            cbolophoc.SelectedIndex = -1;

            // Reset ID đang chọn
            _id = 0;
        }

        private void dataGridView1_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dataGridView1_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dataGridView1.Columns[e.ColumnIndex].Name == "Scores" && e.Value != null)
            {

                var listScores = e.Value as ICollection<School.DAL.Models.Score>;

                if (listScores != null && listScores.Count > 0)
                {

                    var chuoiDiem = string.Join(" | ", listScores.Select(s =>
                        $"{s.Subject?.SubjectName ?? "Môn?"}: {s.ScoreValue}"));


                    e.Value = chuoiDiem;
                    e.FormattingApplied = true;
                }
                else
                {
                    e.Value = "Chưa có điểm";
                }
            }
            if (dataGridView1.Columns[e.ColumnIndex].Name == "Class" && e.Value != null)
            {
                
                var lopHoc = e.Value as School.DAL.Models.Class;

                if (lopHoc != null)
                {
                   
                    e.Value = lopHoc.ClassName;
                    e.FormattingApplied = true;
                }
            }
        }

        private void cbolophoc_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbolophoc.SelectedValue != null && int.TryParse(cbolophoc.SelectedValue.ToString(), out int classId))
            {
                
                var danhSachLoc = _studentservicesGoc.Where(s => s.ClassId == classId).ToList();


                dataGridView1.DataSource = danhSachLoc;
            }
            else
            {
                
                dataGridView1.DataSource = _studentservicesGoc;
            }
        }

        protected override void OnVisibleChanged(EventArgs e)
        {
            base.OnVisibleChanged(e);
          
        }

        private async void RefreshClassComboBox()
        {
            try
            {
                await LoadClasstoComboBox();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error refreshing classes: " + ex.Message);
            }
        }

        private async Task LoadClasstoComboBox()
        {
            try
            {
                var classes = await _classService.GetAll();
                
                // Store current selection if exists
                var currentSelection = cbolophoc.SelectedValue;
                
                cbolophoc.DataSource = new List<Class>(classes);
                cbolophoc.DisplayMember = "ClassName";
                cbolophoc.ValueMember = "ClassId";
                
                // Restore selection if it still exists
                if (currentSelection != null && classes.Any(c => c.ClassId.ToString() == currentSelection.ToString()))
                {
                    cbolophoc.SelectedValue = currentSelection;
                }
                else
                {
                    cbolophoc.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải danh sách lớp: " + ex.Message);
            }
        }
    }
}
