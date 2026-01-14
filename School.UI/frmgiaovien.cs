using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using School.DAL.Models;
using School.BLL;
using School.DAL;

namespace School.UI
{
    public partial class frmgiaovien : Form
    {
        private List<Teacher> _listTeacherGoc = new List<Teacher>();
        private readonly School.BLL.teacherservice _teacherService;
        private readonly School.BLL.subjectservice _subjectService;
        private int _id = 0;

        public frmgiaovien()
        {
            InitializeComponent();
            var context = new SchoolContext();
            var teacherRepository = new teacherrepository(context);
            _teacherService = new teacherservice(teacherRepository);

            var subjectRepository = new subjectrepository(context);
            _subjectService = new subjectservice(subjectRepository);
        }

        private async void frmgiaovien_Load(object sender, EventArgs e)
        {
            try
            {
                var listfromDB = await _teacherService.GetAllteachersAsync();
                _listTeacherGoc = new List<Teacher>(listfromDB);
                await LoadTeachersAsync();
                await LoadSubjectsAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading data: " + ex.Message);
            }
        }

        private async Task LoadSubjectsAsync()
        {
            try
            {
                var listSubjects = await _subjectService.GetAllsubjectsAsync();
                cboSubject.DataSource = listSubjects;
                cboSubject.DisplayMember = "SubjectName";
                cboSubject.ValueMember = "SubjectId";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading subjects: {ex.Message}");
            }
        }

        private async Task LoadTeachersAsync()
        {
            try
            {
                List<School.DAL.Models.Teacher> teachers = await _teacherService.GetAllteachersAsync();
                dataGridView1.DataSource = new List<School.DAL.Models.Teacher>(teachers);

                
                if (dataGridView1.Columns.Contains("Subject"))
                    dataGridView1.Columns["Subject"].Visible = false;
                if (dataGridView1.Columns.Contains("Classes"))
                    dataGridView1.Columns["Classes"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading teachers: " + ex.Message);
            }
        }

        private void btnluu_Click(object sender, EventArgs e)
        {
            if (_id > 0)
            {
                btnsua_Click(sender, e);
            }
            else
            {
                btnthem_Click(sender, e);
            }
        }

        private void txtTeacherID_TextChanged(object sender, EventArgs e)
        {
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                if (row.Cells["TeacherId"].Value != null)
                {
                    _id = Convert.ToInt32(row.Cells["TeacherId"].Value);
                }
                if (row.Cells["FullName"].Value != null)
                {
                    txtTeacherID.Text = row.Cells["FullName"].Value?.ToString();
                    txtFullname.Text = row.Cells["FullName"].Value?.ToString();
                }
                if (row.Cells["PhoneNumber"].Value != null)
                {
                    txtphonenumber.Text = row.Cells["PhoneNumber"].Value?.ToString();
                }
                if (row.Cells["SubjectId"].Value != null)
                {
                    cboSubject.SelectedValue = row.Cells["SubjectId"].Value;
                }
            }
        }

        private void txtphonenumber_TextChanged(object sender, EventArgs e)
        {
        }

        private async void btnthem_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtFullname.Text))
                {
                    MessageBox.Show("Vui lòng nhập tên giáo viên.");
                    return;
                }

                int? subjectId = null;
                if (cboSubject.SelectedValue != null)
                {
                    subjectId = Convert.ToInt32(cboSubject.SelectedValue);
                }

                var teacher = new School.DAL.Models.Teacher
                {
                    FullName = txtFullname.Text,
                    PhoneNumber = txtphonenumber.Text,
                    SubjectId = subjectId
                };
                var ketqua = await _teacherService.AddteacherAsync(teacher);
                MessageBox.Show(ketqua);
                if (ketqua == "Thêm thành công!")
                {
                    await LoadTeachersAsync();
                    ClearForm();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private async void btnsua_Click(object sender, EventArgs e)
        {
            try
            {
                if (_id <= 0)
                {
                    MessageBox.Show("Vui lòng chọn giáo viên để cập nhật.");
                    return;
                }
                if (string.IsNullOrWhiteSpace(txtFullname.Text))
                {
                    MessageBox.Show("Vui lòng nhập tên giáo viên.");
                    return;
                }

                int? subjectId = null;
                if (cboSubject.SelectedValue != null)
                {
                    subjectId = Convert.ToInt32(cboSubject.SelectedValue);
                }

                var teacher = new School.DAL.Models.Teacher
                {
                    TeacherId = _id,
                    FullName = txtFullname.Text,
                    PhoneNumber = txtphonenumber.Text,
                    SubjectId = subjectId
                };
                var ketqua = await _teacherService.Updateteacher(teacher);
                MessageBox.Show(ketqua);
                if (ketqua == "Cập nhật thành công!")
                {
                    await LoadTeachersAsync();
                    ClearForm();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private async void btnxoa_Click(object sender, EventArgs e)
        {
            try
            {
                if (_id <= 0)
                {
                    MessageBox.Show("Vui lòng chọn giáo viên để xóa.");
                    return;
                }
                var ketqua = await _teacherService.Deleteteacher(_id);
                MessageBox.Show(ketqua);
                if (ketqua == "Xóa thành công!")
                {
                    await LoadTeachersAsync();
                    ClearForm();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private async void btnsearch_Click(object sender, EventArgs e)
        {
            {
               
                string keyword = txtSearch.Text.Trim().ToLower();

              
                if (string.IsNullOrEmpty(keyword))
                {
                    dataGridView1.DataSource = _listTeacherGoc;
                    return;
                }

               
                var ketqua = _listTeacherGoc.Where(t =>
                    (t.FullName != null && t.FullName.ToLower().Contains(keyword)) ||
                    (t.PhoneNumber != null && t.PhoneNumber.Contains(keyword)) ||    
                    (t.Email != null && t.Email.ToLower().Contains(keyword))          
                ).ToList();

                
                dataGridView1.DataSource = ketqua;
            }
        }

        private void ClearForm()
        {
            _id = 0;
            txtTeacherID.Clear();
            txtFullname.Clear();
            txtphonenumber.Clear();
            cboSubject.SelectedIndex = -1;
        }

        private void cboSubject_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
