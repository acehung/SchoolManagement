using School.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace School.BLL
{
    public class sstudentservice
    {
        private readonly School.DAL.StudentRepository _studentRepository;
        public sstudentservice(School.DAL.StudentRepository studentRepository)
        {
            _studentRepository = studentRepository;
        }

        public async Task<List<School.DAL.Models.Student>> GetAllStudentsAsync()
        {
            // Use GetAll() which includes Scores and Subject data
            return await _studentRepository.GetAll();
        }

        public async Task<string> AddStudentAsync(School.DAL.Models.Student student)
        {
            if (string.IsNullOrEmpty(student.FullName))
            {
                return "Student name cannot be empty.";
            }
            
            try
            {
                await _studentRepository.AddStudentAsync(student);
                return "Thêm thành công!";
            }
            catch (Exception ex)
            {
                return $"Lỗi khi lưu vào CSDL: {ex.InnerException?.Message ?? ex.Message}";
            }
        }

        public async Task<string> UpdateStudent(Student student)
        {
            if (student == null || string.IsNullOrEmpty(student.FullName))
            {
                return "Student name cannot be empty.";
            }

            if (student.StudentId <= 0)
            {
                return "Invalid student ID.";
            }
            
            try
            {
                await _studentRepository.UpdateStudentAsync(student);
                return "Cập nhật thành công!";
            }
            catch (Exception ex)
            {
                return $"Lỗi khi cập nhật vào CSDL: {ex.InnerException?.Message ?? ex.Message}";
            }
        }

        public async Task<string> DeleteStudent(int studentId)
        {
            if (studentId <= 0)
            {
                return "Invalid student ID.";
            }

            try
            {
                await _studentRepository.DeleteStudentAsync(studentId);
                return "Xóa thành công!";
            }
            catch (Exception ex)
            {
                return $"Lỗi khi xóa từ CSDL: {ex.InnerException?.Message ?? ex.Message}";
            }
        }

        public async Task<List<Student>> SearchStudent(string keyword)
        {
            if (string.IsNullOrEmpty(keyword))
            {
                // Use GetAll() which includes Scores
                return await _studentRepository.GetAll();
            }

            try
            {
                var students = await _studentRepository.GetAll();
                return students.Where(s => s.FullName.Contains(keyword, StringComparison.OrdinalIgnoreCase)).ToList();
            }
            catch (Exception ex)
            {
                return new List<Student>();
            }
        }
    }
}
