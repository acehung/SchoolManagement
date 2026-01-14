using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using School.DAL.Models;
using School.DAL;
namespace School.BLL
{
    public class teacherservice
    {
        private readonly School.DAL.teacherrepository _teacherRepository;
        public teacherservice(School.DAL.teacherrepository teacherRepository)
        {
            _teacherRepository = teacherRepository;
        }
        public async Task<List<School.DAL.Models.Teacher>> GetAllteachersAsync()
        {
            return await _teacherRepository.GetAllteachersAsync();
        }
        public async Task<string> AddteacherAsync(School.DAL.Models.Teacher teacher)
        {
            if (string.IsNullOrEmpty(teacher.FullName))
            {
                return "Teacher name cannot be empty.";
            }
            try
            {
                await _teacherRepository.AddteacherAsync(teacher);
                return "Thêm thành công!";
            }
            catch (Exception ex)
            {
                return $"Lỗi khi lưu vào CSDL: {ex.InnerException?.Message ?? ex.Message}";
            }
        }
        public async Task<bool> Delete(int id)
        {
            return await _teacherRepository.Delete(id);
        }
        public async Task<string> Updateteacher(School.DAL.Models.Teacher teacher)
        {
            if (teacher == null || string.IsNullOrEmpty(teacher.FullName))
            {
                return "Teacher name cannot be empty.";
            }
            if (teacher.TeacherId <= 0)
            {
                return "Invalid teacher ID.";
            }
            try
            {
                await _teacherRepository.UpdateteacherAsync(teacher);
                return "Cập nhật thành công!";
            }
            catch (Exception ex)
            {
                return $"Lỗi khi cập nhật vào CSDL: {ex.InnerException?.Message ?? ex.Message}";
            }
        }
        public async Task<string> Deleteteacher(int id)
        {
            try
            {
                bool result = await _teacherRepository.Delete(id);
                if (result)
                {
                    return "Xóa thành công!";
                }
                else
                {
                    return "Không tìm thấy giáo viên để xóa.";
                }
            }
            catch (Exception ex)
            {
                // Check if it's a foreign key constraint error
                if (ex.InnerException?.Message.Contains("REFERENCE constraint") == true ||
                    ex.InnerException?.Message.Contains("FK_Class_Teacher") == true ||
                    ex.InnerException?.Message.Contains("HomeroomTeacherId") == true)
                {
                    return "Không thể xóa giáo viên này vì giáo viên đang là giáo viên chủ nhiệm của một lớp. Vui lòng cập nhật thông tin lớp trước.";
                }
                return $"Lỗi khi xóa khỏi CSDL: {ex.InnerException?.Message ?? ex.Message}";
            }
        }
        public async Task<List<Teacher>> SearchTeacher(string keyword)
        {
            var allTeachers = await _teacherRepository.GetAllteachersAsync();
            return allTeachers
                .Where(t => t.FullName.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                            (t.Email != null && t.Email.Contains(keyword, StringComparison.OrdinalIgnoreCase)) ||
                            (t.PhoneNumber != null && t.PhoneNumber.Contains(keyword, StringComparison.OrdinalIgnoreCase)))
                .ToList();
        }
        public async Task<Teacher?> GetTeacherBySubjectId(int subjectId)
        {
            var allTeachers = await _teacherRepository.GetAllteachersAsync();
            return allTeachers.FirstOrDefault(t => t.SubjectId == subjectId);
        }
        
    }
}
