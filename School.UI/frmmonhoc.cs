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
    public partial class frmmonhoc : Form
    {
        private readonly School.BLL.teacherservice _teacherService;
        private readonly School.BLL.subjectservice _subjectService;
        private int _id = 0;

        public frmmonhoc(School.BLL.subjectservice subjectService, School.BLL.teacherservice teacherService)
        {
            InitializeComponent();
            _subjectService = subjectService;
            _teacherService = teacherService;
        }

        private async void frmmonhoc_Load(object sender, EventArgs e)
        {
            try
            {
                // Kiểm tra quyền người dùng
                CheckUserPermissions();

                // Load all teachers to combobox
                await LoadTeachertocombobox();
                
                // Load subjects to grid with teacher information
                await LoadSubjects();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        /// <summary>
        /// Kiểm tra quyền của người dùng hiện tại
        /// </summary>
        private void CheckUserPermissions()
        {
            if (Usersession.CurrentUser == null)
            {
                DisableAllButtons();
                MessageBox.Show("Bạn cần đăng nhập để sử dụng chức năng này.");
                return;
            }

            string userRole = Usersession.CurrentUser.Role?.ToLower() ?? "";

            // Định nghĩa quyền cho từng role
            bool canAdd = userRole == "admin" || userRole == "principal";
            bool canEdit = userRole == "admin" || userRole == "principal";
            bool canDelete = userRole == "admin" || userRole == "principal";
            bool canView = userRole == "admin" || userRole == "principal" || userRole == "teacher" || userRole == "student";

            // Thiết lập trạng thái button dựa trên quyền
            btnthem1.Enabled = canAdd;
            btnsua2.Enabled = canEdit;
            btnxoa3.Enabled = canDelete;
            btnluu.Enabled = canAdd || canEdit;
            dgvmonhoc.Enabled = canView;
        }

        /// <summary>
        /// Vô hiệu hóa tất cả button chỉnh sửa
        /// </summary>
        private void DisableAllButtons()
        {
            btnthem1.Enabled = false;
            btnsua2.Enabled = false;
            btnxoa3.Enabled = false;
            btnluu.Enabled = false;
            btntimkiem.Enabled = false;
        }

        /// <summary>
        /// Kiểm tra quyền thêm môn học
        /// </summary>
        private bool HasAddPermission()
        {
            if (Usersession.CurrentUser == null) return false;
            string userRole = Usersession.CurrentUser.Role?.ToLower() ?? "";
            return userRole == "admin" || userRole == "principal";
        }

        /// <summary>
        /// Kiểm tra quyền sửa môn học
        /// </summary>
        private bool HasEditPermission()
        {
            if (Usersession.CurrentUser == null) return false;
            string userRole = Usersession.CurrentUser.Role?.ToLower() ?? "";
            return userRole == "admin" || userRole == "principal";
        }

        /// <summary>
        /// Kiểm tra quyền xóa môn học
        /// </summary>
        private bool HasDeletePermission()
        {
            if (Usersession.CurrentUser == null) return false;
            string userRole = Usersession.CurrentUser.Role?.ToLower() ?? "";
            return userRole == "admin" || userRole == "principal";
        }

        private void txtmamonhoc_TextChanged(object sender, EventArgs e)
        {
        }

        private async void dgvmonhoc_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvmonhoc.Rows[e.RowIndex];
                
                if (row.Cells["SubjectId"].Value != null)
                {
                    _id = Convert.ToInt32(row.Cells["SubjectId"].Value);
                }
                if (row.Cells["SubjectName"].Value != null)
                {
                    txtmamonhoc.Text = row.Cells["SubjectName"].Value?.ToString();
                    txttenmonhoc.Text = row.Cells["SubjectName"].Value?.ToString();
                }
                if (row.Cells["LessonCount"].Value != null)
                {
                    txtsotiet.Text = row.Cells["LessonCount"].Value?.ToString();
                }

                try
                {
                    // Reload teachers to get latest data from frmgiaovien
                    await LoadTeachertocombobox();
                    
                    // Filter teachers by subject
                    var listTeachers = await _teacherService.GetAllteachersAsync();
                    var teachersBySubject = listTeachers.Where(t => t.SubjectId == _id).ToList();

                    if (teachersBySubject.Count > 0)
                    {
                        cbogiaovien.DataSource = new List<Teacher>(teachersBySubject);
                        cbogiaovien.DisplayMember = "FullName";
                        cbogiaovien.ValueMember = "TeacherId";
                        cbogiaovien.Enabled = true;
                    }
                    else
                    {
                        // Show all teachers if none assigned to this subject
                        var allTeachers = await _teacherService.GetAllteachersAsync();
                        cbogiaovien.DataSource = new List<Teacher>(allTeachers);
                        cbogiaovien.DisplayMember = "FullName";
                        cbogiaovien.ValueMember = "TeacherId";
                        cbogiaovien.SelectedIndex = -1;
                        cbogiaovien.Enabled = true;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading teachers: " + ex.Message);
                }
            }
        }

        private async void btnthem1_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txttenmonhoc.Text))
                {
                    MessageBox.Show("Vui lòng nhập tên môn học.");
                    return;
                }

                if (!int.TryParse(txtsotiet.Text, out int lessonCount))
                {
                    MessageBox.Show("Số tiết phải là một số nguyên hợp lệ.");
                    return;
                }

                var subject = new Subject
                {
                    SubjectName = txttenmonhoc.Text,
                    LessonCount = lessonCount
                };
                var ketqua = await _subjectService.AddsubjectAsync(subject);
                MessageBox.Show(ketqua);
                if (ketqua == "Thêm thành công!")
                {
                    // Reload data
                    await LoadSubjects();
                    await LoadTeachertocombobox();
                    ClearForm();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void ClearForm()
        {
            _id = 0;
            txtmamonhoc.Clear();
            txttenmonhoc.Clear();
            txtsotiet.Clear();
        }

        private async void btnsua2_Click(object sender, EventArgs e)
        {
            try
            {
                if (_id <= 0)
                {
                    MessageBox.Show("Vui lòng chọn một môn học để sửa.");
                    return;
                }

                if (string.IsNullOrWhiteSpace(txttenmonhoc.Text))
                {
                    MessageBox.Show("Vui lòng nhập tên môn học.");
                    return;
                }

                if (!int.TryParse(txtsotiet.Text, out int lessonCount))
                {
                    MessageBox.Show("Số tiết phải là một số nguyên hợp lệ.");
                    return;
                }

                var subject = new Subject
                {
                    SubjectId = _id,
                    SubjectName = txttenmonhoc.Text,
                    LessonCount = lessonCount
                };
                string ketqua = await _subjectService.Updatesubject(subject);
                MessageBox.Show(ketqua);
                if (ketqua == "Cập nhật thành công!")
                {
                    // Reload data
                    await LoadSubjects();
                    await LoadTeachertocombobox();
                    ClearForm();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private async void btnxoa3_Click(object sender, EventArgs e)
        {
            try
            {
                if (_id == 0)
                {
                    MessageBox.Show("Vui lòng chọn một môn học để xóa.");
                    return;
                }

                string ketqua = await _subjectService.DeletesubjectAsync(_id);
                MessageBox.Show(ketqua);
                if (ketqua == "Xóa thành công!")
                {
                    // Reload data
                    await LoadSubjects();
                    await LoadTeachertocombobox();
                    ClearForm();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnboqua_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private async void btnluu_Click(object sender, EventArgs e)
        {
            if (_id > 0)
            {
                await HandleUpdate();
            }
            else
            {
                await HandleAdd();
            }
        }

        private async Task HandleAdd()
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txttenmonhoc.Text))
                {
                    MessageBox.Show("Vui lòng nhập tên môn học.");
                    return;
                }

                if (!int.TryParse(txtsotiet.Text, out int lessonCount))
                {
                    MessageBox.Show("Số tiết phải là một số nguyên hợp lệ.");
                    return;
                }

                var subject = new Subject
                {
                    SubjectName = txttenmonhoc.Text,
                    LessonCount = lessonCount
                };
                var ketqua = await _subjectService.AddsubjectAsync(subject);
                MessageBox.Show(ketqua);
                if (ketqua == "Thêm thành công!")
                {
                    await LoadSubjects();
                    await LoadTeachertocombobox();
                    ClearForm();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private async Task HandleUpdate()
        {
            try
            {
                if (_id <= 0)
                {
                    MessageBox.Show("Vui lòng chọn một môn học để sửa.");
                    return;
                }

                if (string.IsNullOrWhiteSpace(txttenmonhoc.Text))
                {
                    MessageBox.Show("Vui lòng nhập tên môn học.");
                    return;
                }

                if (!int.TryParse(txtsotiet.Text, out int lessonCount))
                {
                    MessageBox.Show("Số tiết phải là một số nguyên hợp lệ.");
                    return;
                }

                var subject = new Subject
                {
                    SubjectId = _id,
                    SubjectName = txttenmonhoc.Text,
                    LessonCount = lessonCount
                };
                string ketqua = await _subjectService.Updatesubject(subject);
                MessageBox.Show(ketqua);
                if (ketqua == "Cập nhật thành công!")
                {
                    await LoadSubjects();
                    await LoadTeachertocombobox();
                    ClearForm();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private async void btntimkiem_Click(object sender, EventArgs e)
        {
            try
            {
                string keyword = txttimkiem.Text?.Trim() ?? "";

                // If no keyword provided, show message
                if (string.IsNullOrEmpty(keyword))
                {
                    MessageBox.Show("Vui lòng nhập tên môn học để tìm kiếm.");
                    return;
                }

                var searchResults = await _subjectService.SearchSubject(keyword);
                var teachers = await _teacherService.GetAllteachersAsync();

                if (searchResults != null && searchResults.Count > 0)
                {
                    // Add teacher info to search results
                    var resultsWithTeachers = searchResults.Select(s => new
                    {
                        s.SubjectId,
                        s.SubjectName,
                        s.LessonCount,
                        TeacherName = teachers
                            .Where(t => t.SubjectId == s.SubjectId)
                            .Select(t => t.FullName)
                            .FirstOrDefault() ?? "Chưa có"
                    }).ToList();
                    
                    dgvmonhoc.DataSource = resultsWithTeachers;
                    this.BeginInvoke(new Action(() => FormatDataGridView()));
                    MessageBox.Show($"Tìm thấy {searchResults.Count} kết quả.");
                }
                else
                {
                    MessageBox.Show("Không tìm thấy môn học nào khớp với tìm kiếm của bạn.");
                    dgvmonhoc.DataSource = null;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tìm kiếm: {ex.Message}");
            }
        }

        private void txtsotiet_TextChanged(object sender, EventArgs e)
        {
        }

        private void lbltimkiem_Click(object sender, EventArgs e)
        {

        }
        private async Task LoadTeachertocombobox()
        {
            try
            {
                var listTeachers = await _teacherService.GetAllteachersAsync();
                cbogiaovien.DataSource = new List<Teacher>(listTeachers);
                cbogiaovien.DisplayMember = "FullName";
                cbogiaovien.ValueMember = "TeacherId";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading teachers: " + ex.Message);
            }
        }

        private async Task LoadSubjects()
        {
            try
            {
                var subjects = await _subjectService.GetAllsubjectsAsync();
                var teachers = await _teacherService.GetAllteachersAsync();
                
                var subjectsWithTeachers = subjects.Select(s => new
                {
                    s.SubjectId,
                    s.SubjectName,
                    s.LessonCount,
                    TeacherName = teachers
                        .Where(t => t.SubjectId == s.SubjectId)
                        .Select(t => t.FullName)
                        .FirstOrDefault() ?? "Chưa có"
                }).ToList();
                
                dgvmonhoc.DataSource = subjectsWithTeachers;
                
                // Format columns after data binding
                this.BeginInvoke(new Action(() => FormatDataGridView()));
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void FormatDataGridView()
        {
            try
            {
                // Check if columns exist before formatting
                while (dgvmonhoc.Columns.Count == 0)
                {
                    System.Threading.Thread.Sleep(50);
                }

                // Set column headers
                if (dgvmonhoc.Columns.Contains("SubjectId"))
                {
                    dgvmonhoc.Columns["SubjectId"].HeaderText = "Mã Môn";
                    dgvmonhoc.Columns["SubjectId"].Width = 80;
                }
                
                if (dgvmonhoc.Columns.Contains("SubjectName"))
                {
                    dgvmonhoc.Columns["SubjectName"].HeaderText = "Tên Môn Học";
                    dgvmonhoc.Columns["SubjectName"].Width = 150;
                }
                
                if (dgvmonhoc.Columns.Contains("LessonCount"))
                {
                    dgvmonhoc.Columns["LessonCount"].HeaderText = "Số Tiết";
                    dgvmonhoc.Columns["LessonCount"].Width = 100;
                }
                
                if (dgvmonhoc.Columns.Contains("TeacherName"))
                {
                    dgvmonhoc.Columns["TeacherName"].HeaderText = "Giáo Viên";
                    dgvmonhoc.Columns["TeacherName"].Width = 150;
                }
                
                // Auto-size remaining space
                dgvmonhoc.AutoResizeRows();
            }
            catch (Exception ex)
            {
                // Silent fail - column formatting is not critical
                System.Diagnostics.Debug.WriteLine("Error formatting grid: " + ex.Message);
            }
        }

        private void cbogiaovien_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}

