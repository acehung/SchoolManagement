using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using School.BLL;
using School.DAL.Models;
using School.DAL;

namespace School.UI
{
    public partial class frmclass : Form
    {
        private List<Class> _dataGoc = new List<Class>();
        private teacherservice _teacherService;
        private readonly classservice _classService;
        private readonly SchoolContext _context;
        private int _selectedClassId = -1;

        public frmclass()
        {
            InitializeComponent();

            // Initialize services with proper dependency injection
            _context = new SchoolContext();
            var teacherRepository = new teacherrepository(_context);
            _teacherService = new teacherservice(teacherRepository);
            _classService = new classservice(_context);
        }

        private async void frmclass_Load(object sender, EventArgs e)
        {
            try
            {
                // Initialize grade combobox
                if (cboGrade.Items.Count == 0)
                {
                    cboGrade.Items.Add("10");
                    cboGrade.Items.Add("11");
                    cboGrade.Items.Add("12");
                    cboGrade.SelectedIndex = -1;
                }

                // Load teachers first
                await LoadTeachersToComboBox();
                
                // Then load classes
                var listfromDB = await _classService.GetAll();
                _dataGoc = new List<Class>(listfromDB);
                await LoadClassesAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading classes: " + ex.Message);
            }

        }

        private async Task LoadTeachersToComboBox()
        {
            try
            {
                var listTeacher = await _teacherService.GetAllteachersAsync();
                // FIX: Corrected null check logic
                if (listTeacher == null || listTeacher.Count == 0)
                {
                    MessageBox.Show("Chưa có giáo viên nào được lưu. Hãy qua form Giáo viên thêm trước!");
                    return;
                }
                cboGVCN.DataSource = new List<Teacher>(listTeacher);
                cboGVCN.DisplayMember = "FullName";
                cboGVCN.ValueMember = "TeacherId";
                cboGVCN.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải giáo viên: {ex.Message}");
            }
        }

        private async Task LoadClassesAsync()
        {
            try
            {
                var classes = await _classService.GetAll();
                dgvclass.DataSource = null; // Clear first to prevent lag
                
                // Create a list to display with teacher names
                var displayList = classes.Select(c => new
                {
                    c.ClassId,
                    c.ClassName,
                    c.GradeLevel,
                    c.SchoolYear,
                    c.HomeroomTeacherId,
                    HomeroomTeacherName = c.HomeroomTeacher?.FullName ?? "N/A"
                }).ToList();
                
                dgvclass.DataSource = displayList;

                // Adjust column widths and visibility
                if (dgvclass.Columns.Contains("HomeroomTeacher"))
                    dgvclass.Columns["HomeroomTeacher"].Visible = false;
                if (dgvclass.Columns.Contains("Students"))
                    dgvclass.Columns["Students"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading classes: {ex.Message}");
            }
        }

        private void dgvclass_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                try
                {
                    var row = dgvclass.Rows[e.RowIndex];

                    if (row.Cells["ClassId"].Value != null)
                    {
                        _selectedClassId = Convert.ToInt32(row.Cells["ClassId"].Value);
                    }

                    if (row.Cells["ClassName"].Value != null)
                    {
                        txtClassName.Text = row.Cells["ClassName"].Value.ToString();
                    }

                    if (row.Cells["GradeLevel"].Value != null)
                    {
                        cboGrade.Text = row.Cells["GradeLevel"].Value.ToString();
                    }

                    if (row.Cells["SchoolYear"].Value != null)
                    {
                        txtSchoolYear.Text = row.Cells["SchoolYear"].Value.ToString();
                    }

                    if (row.Cells["HomeroomTeacherId"].Value != null && row.Cells["HomeroomTeacherId"].Value != DBNull.Value)
                    {
                        // Unsubscribe to prevent event loop
                        cboGVCN.SelectedIndexChanged -= cboGVCN_SelectedIndexChanged;
                        cboGVCN.SelectedValue = row.Cells["HomeroomTeacherId"].Value;
                        cboGVCN.SelectedIndexChanged += cboGVCN_SelectedIndexChanged;
                    }
                    else
                    {
                        cboGVCN.SelectedIndex = -1;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error selecting class: {ex.Message}");
                }
            }
        }

        private async void btnthem2_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtClassName.Text))
                {
                    MessageBox.Show("Vui lòng nhập tên lớp.");
                    return;
                }

                if (cboGrade.SelectedIndex < 0)
                {
                    MessageBox.Show("Vui lòng chọn khối lớp.");
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtSchoolYear.Text))
                {
                    MessageBox.Show("Vui lòng nhập niên khóa.");
                    return;
                }

                if (!int.TryParse(cboGrade.Text, out int gradeLevel))
                {
                    MessageBox.Show("Khối lớp phải là một số nguyên hợp lệ.");
                    return;
                }

                var newClass = new Class
                {
                    ClassName = txtClassName.Text,
                    GradeLevel = gradeLevel,
                    SchoolYear = txtSchoolYear.Text,
                    HomeroomTeacherId = cboGVCN.SelectedValue != null ? (int?)Convert.ToInt32(cboGVCN.SelectedValue) : null
                };

                bool result = await _classService.Add(newClass);
                if (result)
                {
                    MessageBox.Show("Thêm lớp thành công!");
                    await LoadTeachersToComboBox();
                    await LoadClassesAsync();
                    ClearForm();
                }
                else
                {
                    MessageBox.Show("Thêm lớp thất bại!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
        }

        private async void btnsua2_Click(object sender, EventArgs e)
        {
            try
            {
                if (_selectedClassId < 0)
                {
                    MessageBox.Show("Vui lòng chọn lớp để sửa.");
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtClassName.Text))
                {
                    MessageBox.Show("Vui lòng nhập tên lớp.");
                    return;
                }

                if (cboGrade.SelectedIndex < 0)
                {
                    MessageBox.Show("Vui lòng chọn khối lớp.");
                    return;
                }

                if (!int.TryParse(cboGrade.Text, out int gradeLevel))
                {
                    MessageBox.Show("Khối lớp phải là một số nguyên hợp lệ.");
                    return;
                }

                var updatedClass = new Class
                {
                    ClassId = _selectedClassId,
                    ClassName = txtClassName.Text,
                    GradeLevel = gradeLevel,
                    SchoolYear = txtSchoolYear.Text,
                    HomeroomTeacherId = cboGVCN.SelectedValue != null ? (int?)Convert.ToInt32(cboGVCN.SelectedValue) : null
                };

                bool result = await _classService.Update(updatedClass);
                if (result)
                {
                    MessageBox.Show("Cập nhật lớp thành công!");
                    await LoadTeachersToComboBox();
                    await LoadClassesAsync();
                    ClearForm();
                }
                else
                {
                    MessageBox.Show("Cập nhật lớp thất bại!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
        }

        private async void btnxoa2_Click(object sender, EventArgs e)
        {
            try
            {
                if (_selectedClassId < 0)
                {
                    MessageBox.Show("Vui lòng chọn lớp để xóa.");
                    return;
                }

                var confirm = MessageBox.Show("Bạn có chắc muốn xóa lớp này?", "Xác nhận Transaction", MessageBoxButtons.YesNo);
                if (confirm == DialogResult.Yes)
                {
                    bool result = await _classService.DeleteClassWithTransaction(_selectedClassId);
                    if (result)
                    {
                        MessageBox.Show("Xóa lớp thành công!");
                        await LoadTeachersToComboBox();
                        await LoadClassesAsync();
                        ClearForm();
                    }
                    else
                    {
                        MessageBox.Show("Xóa lớp thất bại!Dữ liệu đã được phục hồi");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
        }

        private void btnhuy_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private async void btnLuu_Click(object sender, EventArgs e)
        {
            if (_selectedClassId > 0)
            {
                await Task.Run(() => btnsua2_Click(sender, e));
            }
            else
            {
                await Task.Run(() => btnthem2_Click(sender, e));
            }
        }

        private async void btnsearch1_Click(object sender, EventArgs e)
        {
            try
            {
                string keyword = txtSearch.Text?.Trim() ?? "";

                
                if (string.IsNullOrEmpty(keyword))
                {
                    dgvclass.DataSource = _dataGoc;
                    MessageBox.Show("Vui lòng nhập từ khóa để tìm kiếm.");
                    return;
                }

                    var ketQua = _dataGoc.Where(c =>
        (c.ClassName != null && c.ClassName.ToLower().Contains(keyword)) || 
        (c.SchoolYear != null && c.SchoolYear.Contains(keyword))            
    ).ToList();
                dgvclass.DataSource = ketQua;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tìm kiếm: {ex.Message}");
            }
        }

        private void ClearForm()
        {
            _selectedClassId = -1;

            
            cboGVCN.SelectedIndexChanged -= cboGVCN_SelectedIndexChanged;

            txtClassName.Clear();
            txtSchoolYear.Clear();
            cboGrade.SelectedIndex = -1;
            cboGVCN.SelectedIndex = -1;

            
            cboGVCN.SelectedIndexChanged += cboGVCN_SelectedIndexChanged;
        }

        
        private void cboGVCN_SelectedIndexChanged(object sender, EventArgs e)
        {
           
        }
    }
}
