namespace SchoolERP.Api.Models.Students
{
    public class StudentFilterRequest
    {
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;

        public string? Search { get; set; }
        public int? Gender { get; set; }
        public int? GradeLevel { get; set; }
        public string? City { get; set; }
        public string? State { get; set; }

        public string? SortBy { get; set; } = "CreatedAt";
        public bool Desc { get; set; } = true;
    }
}
