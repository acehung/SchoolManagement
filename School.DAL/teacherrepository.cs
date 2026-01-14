using School.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace School.DAL
{
    public class teacherrepository
    {
        private readonly SchoolContext _context;
        public teacherrepository(SchoolContext context)
        {
            _context = context;
        }
        public async Task AddteacherAsync(Teacher teacher)
        {
            _context.Teachers.Add(teacher);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> Delete(int id)
        {
            try
            {
                var teacher = await _context.Teachers.FindAsync(id);
                if (teacher == null) return false;
                _context.Teachers.Remove(teacher);
                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<List<Teacher>> GetAllteachersAsync()
        {
            return await _context.Teachers.ToListAsync();
        }

        public async Task UpdateteacherAsync(Teacher teacher)
        {
            var existingTeacher = await _context.Teachers.FindAsync(teacher.TeacherId);
            if (existingTeacher != null)
            {
                existingTeacher.FullName = teacher.FullName;
                existingTeacher.PhoneNumber = teacher.PhoneNumber;
                existingTeacher.Email = teacher.Email;
                existingTeacher.SubjectId = teacher.SubjectId;
                _context.Teachers.Update(existingTeacher);
                await _context.SaveChangesAsync();
            }
            else
            {
                throw new InvalidOperationException($"Teacher with ID {teacher.TeacherId} not found.");
            }
        }
        public async Task<List<Teacher>> GetTeachersBySubjectIdAsync(int subjectId)
        {
            return await _context.Teachers
                                 .Where(t => t.SubjectId == subjectId)
                                 .ToListAsync();
        }
    }
}
