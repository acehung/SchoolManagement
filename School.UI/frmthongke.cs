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
using System.IO;
using OfficeOpenXml;

namespace School.UI
{
    public partial class frmthongke : Form
    {
        private readonly School.BLL.scoreservice _scoreService;
        private readonly School.DAL.classrepository _classRepository;
        private readonly School.DAL.subjectrepository _subjectRepository;
        private readonly SchoolContext _context;

        public frmthongke()
        {
            InitializeComponent();

            // Initialize services with proper dependency injection
            _context = new SchoolContext();
            _scoreService = new School.BLL.scoreservice();
            _classRepository = new classrepository(_context);
            _subjectRepository = new subjectrepository(_context);
        }

        private async void frmthongke_Load(object sender, EventArgs e)
        {
            try
            {
                await LoadComboBoxesAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading data: {ex.Message}");
            }
        }

        private async Task LoadComboBoxesAsync()
        {
            try
            {
                // Load classes
                var classes = await _classRepository.GetAll();
                if (classes != null && classes.Count > 0)
                {
                    cboloptk.DataSource = new List<Class>(classes);
                    cboloptk.DisplayMember = "ClassName";
                    cboloptk.ValueMember = "ClassId";
                    cboloptk.SelectedIndex = -1;

                    cboLop.DataSource = new List<Class>(classes);
                    cboLop.DisplayMember = "ClassName";
                    cboLop.ValueMember = "ClassId";
                    cboLop.SelectedIndex = -1;
                }
                else
                {
                    MessageBox.Show("Không có lớp nào trong hệ thống.");
                }

                // Load subjects
                var subjects = await _subjectRepository.GetAllsubjectsAsync();
                if (subjects != null && subjects.Count > 0)
                {
                    cbomontk.DataSource = new List<Subject>(subjects);
                    cbomontk.DisplayMember = "SubjectName";
                    cbomontk.ValueMember = "SubjectId";
                    cbomontk.SelectedIndex = -1;

                    cbosubject.DataSource = new List<Subject>(subjects);
                    cbosubject.DisplayMember = "SubjectName";
                    cbosubject.ValueMember = "SubjectId";
                    cbosubject.SelectedIndex = -1;
                }
                else
                {
                    MessageBox.Show("Không có môn học nào trong hệ thống.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải dữ liệu: {ex.Message}");
            }
        }

        private async void btnXemThongKe_Click(object sender, EventArgs e)
        {
            try
            {

                if (cboloptk.SelectedValue == null || cbomontk.SelectedValue == null)
                {
                    MessageBox.Show("Vui lòng chọn lớp và môn học.");
                    return;
                }

                // Parse values safely
                if (!int.TryParse(cboloptk.SelectedValue.ToString(), out int classId) ||
                    !int.TryParse(cbomontk.SelectedValue.ToString(), out int subjectId))
                {
                    MessageBox.Show("Lỗi: Không thể lấy ID lớp hoặc môn học.");
                    return;
                }

                var ketQua = await _scoreService.GetThongKeHocLuc(classId, subjectId);

                if (ketQua == null || ketQua.Count == 0)
                {
                    MessageBox.Show("Chưa có dữ liệu điểm!");
                    dgvketqua.DataSource = null;
                    lblnhanxet.Text = "Chưa có dữ liệu.";
                    return;
                }

                dgvketqua.DataSource = new List<ThongKeResult>(ketQua);

                // Format headers
                if (dgvketqua.Columns.Contains("Xeploai"))
                    dgvketqua.Columns["Xeploai"].HeaderText = "Xếp loại";
                if (dgvketqua.Columns.Contains("SoLuong"))
                    dgvketqua.Columns["SoLuong"].HeaderText = "Số lượng";
                if (dgvketqua.Columns.Contains("Tyle"))
                    dgvketqua.Columns["Tyle"].HeaderText = "Tỷ lệ (%)";

                // Generate comment
                GenerateComment(ketQua);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}\n\nDetails: {ex.InnerException?.Message}");
            }
        }

        private void GenerateComment(List<ThongKeResult> data)
        {
            try
            {
                var gioi = data.FirstOrDefault(x => x.Xeploai == "Giỏi");
                var yeu = data.FirstOrDefault(x => x.Xeploai == "Yếu");

                if (gioi == null || yeu == null)
                {
                    lblnhanxet.Text = "Không đủ dữ liệu để nhận xét.";
                    return;
                }

                if (gioi.SoLuong > yeu.SoLuong)
                {
                    lblnhanxet.Text = "Lớp có thành tích Tốt.";
                }
                else
                {
                    lblnhanxet.Text = "Lớp cần cố gắng thêm.";
                }
            }
            catch (Exception ex)
            {
                lblnhanxet.Text = $"Lỗi khi tạo nhận xét: {ex.Message}";
            }
        }

        private async void btnLuuDiem_Click(object sender, EventArgs e)
        {
            try
            {
                if (cboLop.SelectedValue == null || cbosubject.SelectedValue == null)
                {
                    MessageBox.Show("Vui lòng chọn Lớp và Môn học.");
                    return;
                }

                if (!int.TryParse(cbosubject.SelectedValue.ToString(), out int subjectId))
                {
                    MessageBox.Show("Lỗi: Không thể lấy ID môn học.");
                    return;
                }

                int savedCount = 0;
                int errorCount = 0;
                string errorMessage = "";

                foreach (DataGridViewRow row in dgvbangdiem.Rows)
                {
                    if (row.IsNewRow || row.Cells["StudentId"].Value == null)
                        continue;

                    if (!int.TryParse(row.Cells["StudentId"].Value.ToString(), out int studentId))
                        continue;

                    double? diem = null;

                    if (row.Cells["ScoreValue"].Value != null &&
                        double.TryParse(row.Cells["ScoreValue"].Value.ToString(), out double d))
                    {
                        if (d >= 0 && d <= 10)
                        {
                            diem = d;
                        }
                        else
                        {
                            errorCount++;
                            errorMessage += $"Học sinh ID {studentId}: Điểm phải từ 0-10\n";
                            continue;
                        }
                    }

                    try
                    {
                        await _scoreService.SaveScore(studentId, subjectId, diem);
                        savedCount++;
                    }
                    catch (Exception ex)
                    {
                        errorCount++;
                        errorMessage += $"Học sinh ID {studentId}: {ex.Message}\n";
                    }
                }

                string message = $"Lưu thành công! {savedCount} bản ghi được cập nhật.";
                if (errorCount > 0)
                {
                    message += $"\n\nLỗi: {errorCount} bản ghi\n{errorMessage}";
                }

                MessageBox.Show(message);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi: {ex.Message}\n\nChi tiết: {ex.InnerException?.Message}");
            }
        }

        private async void btnLayDanhSach_Click(object sender, EventArgs e)
        {
            try
            {
                if (cboLop.SelectedValue == null || cbosubject.SelectedValue == null)
                {
                    MessageBox.Show("Vui lòng chọn Lớp và Môn học!");
                    return;
                }

                // Parse class and subject IDs safely
                if (!int.TryParse(cboLop.SelectedValue.ToString(), out int classId) ||
                    !int.TryParse(cbosubject.SelectedValue.ToString(), out int subjectId))
                {
                    MessageBox.Show("Lỗi: Không thể lấy ID lớp hoặc môn học.");
                    return;
                }

                // Get student list with scores
                var data = await _scoreService.GetStudentListWithScores(classId, subjectId);

                if (data == null || data.Count == 0)
                {
                    MessageBox.Show("Chưa có học sinh trong lớp này.");
                    dgvbangdiem.DataSource = null;
                    return;
                }

                dgvbangdiem.DataSource = new List<School.BLL.StudentScoreDTO>(data);

                // Format column headers and set properties after binding
                if (dgvbangdiem.Columns.Contains("StudentId"))
                {
                    dgvbangdiem.Columns["StudentId"].HeaderText = "Mã HS";
                    dgvbangdiem.Columns["StudentId"].ReadOnly = true;
                }
                if (dgvbangdiem.Columns.Contains("StudentName"))
                {
                    dgvbangdiem.Columns["StudentName"].HeaderText = "Họ và Tên";
                    dgvbangdiem.Columns["StudentName"].ReadOnly = true;
                }
                if (dgvbangdiem.Columns.Contains("ScoreValue"))
                {
                    dgvbangdiem.Columns["ScoreValue"].HeaderText = "Điểm số";
                    dgvbangdiem.Columns["ScoreValue"].ReadOnly = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi lấy danh sách: {ex.Message}\n\nChi tiết: {ex.InnerException?.Message}");
            }
        }

        private void ExportToExcel(string path)
        {
            try
            {
                using (var package = new ExcelPackage())
                {
                    var worksheet = package.Workbook.Worksheets.Add("Thống kê");

                    // Add headers
                    for (int i = 0; i < dgvketqua.Columns.Count; i++)
                    {
                        worksheet.Cells[1, i + 1].Value = dgvketqua.Columns[i].HeaderText;
                        worksheet.Cells[1, i + 1].Style.Font.Bold = true;
                        worksheet.Cells[1, i + 1].Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                        worksheet.Cells[1, i + 1].Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);
                    }

                    // Add data
                    for (int i = 0; i < dgvketqua.Rows.Count; i++)
                    {
                        for (int j = 0; j < dgvketqua.Columns.Count; j++)
                        {
                            var cellValue = dgvketqua.Rows[i].Cells[j].Value;
                            if (cellValue != null)
                            {
                                worksheet.Cells[i + 2, j + 1].Value = cellValue.ToString();
                            }
                        }
                    }

                    // Auto-fit columns
                    worksheet.Cells.AutoFitColumns();

                    // Save the file
                    FileInfo fileInfo = new FileInfo(path);
                    package.SaveAs(fileInfo);

                    MessageBox.Show("Xuất file thành công!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi xuất file: {ex.Message}");
                throw;
            }
        }

        private void btnexport_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvketqua.Rows.Count == 0)
                {
                    MessageBox.Show("Không có dữ liệu để xuất.");
                    return;
                }
                using (SaveFileDialog sfd = new SaveFileDialog() { Filter = "Excel Workbook|*.xlsx", ValidateNames = true })
                {
                    if (sfd.ShowDialog() == DialogResult.OK)
                    {
                        ExportToExcel(sfd.FileName);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi xuất file: {ex.Message}");
            }
        }
    }
}

