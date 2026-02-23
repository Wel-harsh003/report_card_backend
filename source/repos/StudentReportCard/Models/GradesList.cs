using System;
using System.Collections.Generic;

namespace StudentReportCard.Models
{
    public partial class GradesList
    {
        public int Id { get; set; }
        public int? Score { get; set; }

        //Foreign key
        public int? StudentId { get; set; }
        public int? SubjectId { get; set; }

        //Grade class has both an int StudentId AND a StudentsList Student object
        //StudentId is for the Database (the number 1, 2, 3)
        //Student is for .NET (so you can access the name "Alice" directly without writing a manual JOIN query)
        public virtual StudentsList? Student { get; set; }
        public virtual SubjectsList? Subject { get; set; }
    }
}
