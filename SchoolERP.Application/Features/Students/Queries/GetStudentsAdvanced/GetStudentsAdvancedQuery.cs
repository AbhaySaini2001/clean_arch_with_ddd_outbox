using MediatR;
using SchoolERP.Application.Common.Pagination;
using SchoolERP.Application.Features.Students.DTOs;

namespace SchoolERP.Application.Features.Students.Queries.GetStudentsAdvanced
{
    public class GetStudentsAdvancedQuery
       : PagedQuery, IRequest<PagedResult<StudentDto>>
    {
        public QueryFilters Filters { get; set; } = new();
        public SortOptions Sort { get; set; } = new();
    }
}
