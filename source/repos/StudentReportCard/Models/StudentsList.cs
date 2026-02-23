using System;
using System.Collections.Generic;

namespace StudentReportCard.Models
{
    public partial class StudentsList
    {
        public StudentsList()
        {
            GradesLists = new HashSet<GradesList>();
        }

        public int Id { get; set; }
        public string? Name { get; set; }
        public string? GradeLevel { get; set; }

        public virtual ICollection<GradesList> GradesLists { get; set; }
    }
}
