using MediatR;
using SchoolERP.Application.Common.Pagination;
using SchoolERP.Application.Features.Students.DTOs;

namespace SchoolERP.Application.Features.Students.Queries.GetStudentsPaged
{
    public class GetStudentsPagedQuery : PagedQuery, IRequest<PagedResult<StudentDto>>
    {
    }
}
