using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using School.DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace School.DAL
{
    public class subjectrepository
    {
        private readonly SchoolContext _context;
        public subjectrepository(SchoolContext context)
        {
            _context = context;
        }
        public async Task<List<Subject>> GetAllsubjectsAsync()
        {
            return await _context.Subjects.ToListAsync();
        }
        public async Task<Subject?> GetsubjectByIdAsync(int subjectId)
        {
            return await _context.Subjects.FindAsync(subjectId);
        }
        public async Task AddsubjectAsync(Subject subject)
        {
            _context.Subjects.Add(subject);
            await _context.SaveChangesAsync();
        }
        public async Task UpdatesubjectAsync(Subject subject)
        {
            var existingSubject = await _context.Subjects.FindAsync(subject.SubjectId);
            if (existingSubject != null)
            {
                existingSubject.SubjectName = subject.SubjectName;
                existingSubject.LessonCount = subject.LessonCount;
                _context.Subjects.Update(existingSubject);
                await _context.SaveChangesAsync();
            }
            else
            {
                throw new InvalidOperationException($"Subject with ID {subject.SubjectId} not found.");
            }
        }
        public async Task DeletesubjectAsync(int subjectId)
        {
            var subject = await _context.Subjects
                .Include(s => s.Scores)
                .FirstOrDefaultAsync(s => s.SubjectId == subjectId);
            
            if (subject != null)
            {
                // Delete all scores related to this subject first
                _context.Scores.RemoveRange(subject.Scores);
                
                // Delete all teachers associated with this subject
                var teachers = await _context.Teachers
                    .Where(t => t.SubjectId == subjectId)
                    .ToListAsync();
                
                foreach (var teacher in teachers)
                {
                    teacher.SubjectId = null;
                    _context.Teachers.Update(teacher);
                }
                
                // Now delete the subject
                _context.Subjects.Remove(subject);
                await _context.SaveChangesAsync();
            }
        }
        public async Task<bool> Delete(int id)
        {
            try
            {
                var sv = await _context.Subjects.FindAsync(id);
                if (sv == null) return false;
                _context.Subjects.Remove(sv);
                await _context.SaveChangesAsync();
                return true;
            }
            catch { return false; }
        }
    }
}
