using Microsoft.EntityFrameworkCore; // CRITICAL: This enables .Include() and .ToListAsync()
using StudentReportCard.Interface;
using StudentReportCard.Models;

using System.Diagnostics;

namespace StudentReportCard.Repository
{
    public class GradeRepository : IGradeRepository
    {
        // We need the Database Context to talk to SQL
        private readonly MyDBContext context;

        // Constructor Injection
        public GradeRepository(MyDBContext context)
        {
            this.context = context;
        }

        // 1. THE "COMBINE TABLES" METHOD
        public async Task<IEnumerable<GradesList>> GetGradesByStudentIdAsync(int studentId)
        {
            // SQL Equivalent: 
            // SELECT * FROM Grades 
            // JOIN Subjects ON Grades.SubjectId = Subjects.Id
            // JOIN Students ON Grades.StudentId = Students.Id
            // WHERE StudentId = @studentId

            return await context.GradesLists
                .Where(g => g.StudentId == studentId) // Filter by the Student ID you sent from React
                .Include(g => g.Subject)              // <--- THIS JOINS THE SUBJECT TABLE
                .Include(g => g.Student)              // <--- THIS JOINS THE STUDENT TABLE
                .ToListAsync();
        }

        // 2. Add a new Grade
        public async Task<GradesList> AddGradeAsync(GradesList grade)
        {
            context.GradesLists.Add(grade);
            await context.SaveChangesAsync(); // Saves changes to the SQL Database
            return grade;
        }

        // 3. Get list of subjects (for React dropdowns)
        public async Task<IEnumerable<SubjectsList>> GetAllSubjectsAsync()
        {
            return await context.SubjectsLists.ToListAsync();
        }
    }
}