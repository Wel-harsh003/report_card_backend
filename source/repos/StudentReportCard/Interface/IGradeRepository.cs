using StudentReportCard.Models;
using System.Diagnostics;

namespace StudentReportCard.Interface
{
    public interface IGradeRepository
    {
        // 1. Get all grades for a specific student (Combines Tables)
        // This will return the Grade + Subject Name + Student Name
        public Task<IEnumerable<GradesList>> GetGradesByStudentIdAsync(int studentId);

        // 2. Add a new grade
        public Task<GradesList> AddGradeAsync(GradesList grade);

        // 3. (Optional) Get all subjects to populate a dropdown in React
        public Task<IEnumerable<SubjectsList>> GetAllSubjectsAsync();
    }
}

