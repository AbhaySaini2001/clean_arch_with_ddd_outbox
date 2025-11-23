using System;
using System.Collections.Generic;
using System.Text;

namespace SchoolERP.Application.Common.Pagination
{
    public class QueryFilters
    {
        public string? Search { get; set; }               // Name, Email, Phone
        public string? City { get; set; }
        public string? State { get; set; }

        public int? Gender { get; set; }                  // Enum (Male/Female/Other)
        public int? GradeLevel { get; set; }              // Enum Grade

        // Date Filters
        public DateTime? CreatedFrom { get; set; }
        public DateTime? CreatedTo { get; set; }
    }
}
