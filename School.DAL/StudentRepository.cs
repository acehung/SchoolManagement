using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using School .DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace School.DAL
{
    public class StudentRepository
    {
        private readonly SchoolContext _context;
        public StudentRepository(SchoolContext context)
        {
            _context = context;
        }
        public async Task<List<Student>> GetAllStudentsAsync()
        {
            return await _context.Students.ToListAsync();
        }
        public async Task<Student?> GetStudentByIdAsync(int studentId)
        {
            return await _context.Students.FindAsync(studentId);
        }
        public async Task AddStudentAsync(Student student)
        {
            _context.Students.Add(student);
            await _context.SaveChangesAsync();
        }
        public async Task UpdateStudentAsync(Student student)
        {
            var existingStudent = await _context.Students.FindAsync(student.StudentId);
            if (existingStudent != null)
            {
                existingStudent.FullName = student.FullName;
                existingStudent.DateOfBirth = student.DateOfBirth;
                existingStudent.Sex = student.Sex;
                existingStudent.ClassId = student.ClassId;
                _context.Students.Update(existingStudent);
                await _context.SaveChangesAsync();
            }
            else
            {
                throw new InvalidOperationException($"Student with ID {student.StudentId} not found.");
            }
        }
        public async Task DeleteStudentAsync(int studentId)
        {
            var student = await _context.Students.FindAsync(studentId);
            if (student != null)
            {
                _context.Students.Remove(student);
                await _context.SaveChangesAsync();
            }
        }
        public async Task<bool> Delete(int id)
        {
            try
            {
                var sv = await _context.Students.FindAsync(id);
                if (sv == null) return false;

                _context.Students.Remove(sv);
                await _context.SaveChangesAsync();
                return true;
            }
            catch { return false; }
        }
        public async Task<List<Student>> GetAll()
        {
            return await _context.Students
                                 .Include(s => s.Scores)
                                    .ThenInclude(sc => sc.Subject)
                                 .Include(s => s.Class)
                         .ToListAsync();
        }
    }
}
