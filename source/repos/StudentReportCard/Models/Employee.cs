using System;
using System.Collections.Generic;

namespace StudentReportCard.Models
{
    public partial class Employee
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string? Address { get; set; }
        public decimal? Salary { get; set; }
        public string? Phone { get; set; }
    }
}
