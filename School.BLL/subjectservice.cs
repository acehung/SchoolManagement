using School.DAL;
using School.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace School.BLL
{
    public class subjectservice
    {
        private readonly School.DAL.subjectrepository _subjectRepository;
        public subjectservice(School.DAL.subjectrepository subjectRepository)
        {
            _subjectRepository = subjectRepository;
        }
        public async Task<List<School.DAL.Models.Subject>> GetAllsubjectsAsync()
        {
            return await _subjectRepository.GetAllsubjectsAsync();
        }
        public async Task<string> AddsubjectAsync(School.DAL.Models.Subject subject)
        {
            if (string.IsNullOrEmpty(subject.SubjectName))
            {
                return "Subject name cannot be empty.";
            }
            try
            {
                await _subjectRepository.AddsubjectAsync(subject);
                return "Thêm thành công!";
            }
            catch (Exception ex)
            {
                return $"Lỗi khi lưu vào CSDL: {ex.InnerException?.Message ?? ex.Message}";
            }
        }
        public async Task<string> Updatesubject(School.DAL.Models.Subject subject)
        {
            if (subject == null || string.IsNullOrEmpty(subject.SubjectName))
            {
                return "Subject name cannot be empty.";
            }
            if (subject.SubjectId <= 0)
            {
                return "Invalid subject ID.";
            }
            try
            {
                await _subjectRepository.UpdatesubjectAsync(subject);
                return "Cập nhật thành công!";
            }
            catch (Exception ex)
            {
                return $"Lỗi khi cập nhật vào CSDL: {ex.InnerException?.Message ?? ex.Message}";
            }
        }
        public async Task<bool> Delete(int id)
        {
            return await _subjectRepository.Delete(id);
        }
        public async Task<string> DeletesubjectAsync(int subjectId)
        {
            try
            {
                await _subjectRepository.DeletesubjectAsync(subjectId);
                return "Xóa thành công!";
            }
            catch (Exception ex)
            {
                // Check if it's a foreign key constraint error
                if (ex.InnerException?.Message.Contains("REFERENCE constraint") == true ||
                    ex.InnerException?.Message.Contains("FK_") == true ||
                    ex.InnerException?.Message.Contains("DELETE") == true)
                {
                    return "Không thể xóa môn học này vì có dữ liệu liên quan (giáo viên hoặc điểm). Hệ thống sẽ tự động xóa các dữ liệu liên quan.";
                }
                return $"Lỗi khi xóa khỏi CSDL: {ex.InnerException?.Message ?? ex.Message}";
            }
        }
       public async Task<List<Subject>> SearchSubject(string keyword)
        {
            if (string.IsNullOrEmpty(keyword))
            {
                return await _subjectRepository.GetAllsubjectsAsync();
        
             }

            try
            {
                var subject = await _subjectRepository.GetAllsubjectsAsync();
                return subject.Where(s => s.SubjectName.Contains(keyword, StringComparison.OrdinalIgnoreCase)).ToList();
            }
            catch (Exception ex)
            {
                return new List<Subject>();
            }
        }
    }
}
