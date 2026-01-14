using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using School.DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace School.DAL
{
    public class ScoreRepository
    {
        private readonly SchoolContext _context;
        public ScoreRepository() { _context = new SchoolContext(); }

        /// <summary>
        /// Get all scores for a class and subject
        /// </summary>
        public async Task<List<double>> GetScoresByClassAndSubject(int classId, int subjectId)
        {
            return await _context.Scores
                                 .Include(s => s.Student)
                                 .Where(s => s.Student.ClassId == classId
                                          && s.SubjectId == subjectId
                                          && s.ScoreValue != null)
                                 .Select(s => s.ScoreValue.Value)
                                 .ToListAsync();
        }

        /// <summary>
        /// Save or update a score
        /// </summary>
        public async Task SaveScore(int studentId, int subjectId, double? scoreValue)
        {
            try
            {
                // Validate that student and subject exist
                var studentExists = await _context.Students.AnyAsync(s => s.StudentId == studentId);
                var subjectExists = await _context.Subjects.AnyAsync(s => s.SubjectId == subjectId);

                if (!studentExists)
                {
                    throw new InvalidOperationException($"Student with ID {studentId} does not exist.");
                }

                if (!subjectExists)
                {
                    throw new InvalidOperationException($"Subject with ID {subjectId} does not exist.");
                }

                var existingScore = await _context.Scores
                    .FirstOrDefaultAsync(s => s.StudentId == studentId && s.SubjectId == subjectId);

                if (existingScore != null)
                {
                    existingScore.ScoreValue = scoreValue;
                    _context.Scores.Update(existingScore);
                }
                else if (scoreValue != null)
                {
                    _context.Scores.Add(new Score 
                    {
                        StudentId = studentId,
                        SubjectId = subjectId,
                        ScoreValue = scoreValue,
                        Term = "1"
                    });
                }
                
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException($"Error saving score: {ex.InnerException?.Message ?? ex.Message}", ex);
            }
        }

        /// <summary>
        /// Get student list with their scores for a class and subject
        /// </summary>
        public async Task<List<StudentScoreDTO>> GetStudentListWithScores(int classId, int subjectId)
        {
            // Use proper LINQ query that can be translated to SQL
            return await _context.Students
                .Where(s => s.ClassId == classId)
                .Include(s => s.Scores)
                .Select(s => new StudentScoreDTO
                {
                    StudentId = s.StudentId,
                    FullName = s.FullName,
                    Diem = s.Scores
                            .Where(sc => sc.SubjectId == subjectId)
                            .Select(sc => sc.ScoreValue)
                            .FirstOrDefault()
                })
                .ToListAsync();
        }
    }

   
    public class StudentScoreDTO
    {
        public int StudentId { get; set; }
        public string FullName { get; set; }
        public double? Diem { get; set; }
    }
}
