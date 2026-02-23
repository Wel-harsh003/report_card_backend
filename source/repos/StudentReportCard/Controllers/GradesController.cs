using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using StudentReportCard.Interface;
using StudentReportCard.Models;
using System.Diagnostics;

namespace StudentReportCard.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GradesController : ControllerBase
    {
        private readonly IGradeRepository repository;

        public GradesController(IGradeRepository repository)
        {
            this.repository = repository;
        }

        // 2. GET: api/grades/student/1
        // This is the endpoint your React UI will call to get the report card.
        [HttpGet("student/{studentId}")]
        public async Task<ActionResult<GradesList>> GetGradesForStudent(int studentId)
        {
            var grades = await repository.GetGradesByStudentIdAsync(studentId);

            if (grades == null)
            {
                return NotFound();
            }

            return Ok(grades);
        }

        // 3. POST: api/grades
        // This is how you add a new grade from React.
        [HttpPost]
        public async Task<ActionResult<GradesList>> PostGrade(GradesList grade)
        {
            var newGrade = await repository.AddGradeAsync(grade);

            // Return 201 Created and the new grade data
            return CreatedAtAction(nameof(GetGradesForStudent), new { studentId = newGrade.StudentId }, newGrade);
        }

        // 4. GET: api/grades/subjects
        // Optional: Helper for your React Dropdown
        [HttpGet("subjects")]
        public async Task<ActionResult<IEnumerable<SubjectsList>>> GetSubjects()
        {
            var subjects = await repository.GetAllSubjectsAsync();
            return Ok(subjects);
        }
    }
}
