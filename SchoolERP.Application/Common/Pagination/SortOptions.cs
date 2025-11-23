namespace SchoolERP.Application.Common.Pagination
{
    public class SortOptions
    {
        public string? SortBy { get; set; } = "CreatedAt";     
        public bool Desc { get; set; } = true;                 
    }
}
