using Microsoft.EntityFrameworkCore;
using School.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace School.DAL
{
    public class classrepository
    {
        private readonly SchoolContext _context;

        public classrepository(SchoolContext context)
        {
            _context = context;
        }

        public async Task<List<Class>> GetAll()
        {
            
            return await _context.Classes
                                 .Include(c => c.HomeroomTeacher)
                                 .ToListAsync();
        }

        public async Task<bool> Add(Class c)
        {
            try { _context.Classes.Add(c); await _context.SaveChangesAsync(); return true; }
            catch { return false; }
        }

        public async Task<bool> Update(Class c)
        {
            try
            {
                var item = await _context.Classes.FindAsync(c.ClassId);
                if (item == null) return false;

                item.ClassName = c.ClassName;
                item.GradeLevel = c.GradeLevel;
                item.SchoolYear = c.SchoolYear;
                item.HomeroomTeacherId = c.HomeroomTeacherId;

                await _context.SaveChangesAsync();
                return true;
            }
            catch { return false; }
        }

        public async Task<bool> Delete(int id)
        {
            try
            {
                var item = await _context.Classes.FindAsync(id);
                if (item == null) return false;
                _context.Classes.Remove(item);
                await _context.SaveChangesAsync();
                return true;
            }
            catch { return false; }
        }

        public async Task<bool> DeleteWithTransaction(int id)
        {
            using (var transaction = await _context.Database.BeginTransactionAsync())
            {
                try
                {
                    // First, get the class
                    var classToDelete = await _context.Classes
                        .Include(c => c.Students)
                        .FirstOrDefaultAsync(c => c.ClassId == id);

                    if (classToDelete == null)
                    {
                        await transaction.RollbackAsync();
                        return false;
                    }

                    // Delete all scores associated with students in this class
                    var students = classToDelete.Students.ToList();
                    if (students.Count > 0)
                    {
                        var studentIds = students.Select(s => s.StudentId).ToList();
                        var scoresToDelete = await _context.Scores
                            .Where(sc => studentIds.Contains(sc.StudentId))
                            .ToListAsync();

                        if (scoresToDelete.Count > 0)
                        {
                            _context.Scores.RemoveRange(scoresToDelete);
                            await _context.SaveChangesAsync();
                        }

                        // Delete all students in this class
                        _context.Students.RemoveRange(students);
                        await _context.SaveChangesAsync();
                    }

                    // Finally, delete the class
                    _context.Classes.Remove(classToDelete);
                    await _context.SaveChangesAsync();

                    // Commit transaction
                    await transaction.CommitAsync();
                    return true;
                }
                catch (Exception)
                {
                    // Rollback on any error
                    await transaction.RollbackAsync();
                    return false;
                }
            }
        }
    }
}