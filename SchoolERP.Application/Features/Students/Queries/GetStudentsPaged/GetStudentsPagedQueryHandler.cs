using MediatR;
using SchoolERP.Application.Abstractions.Persistence.Students;
using SchoolERP.Application.Common.Pagination;
using SchoolERP.Application.Features.Students.DTOs;

namespace SchoolERP.Application.Features.Students.Queries.GetStudentsPaged
{
    public class GetStudentsPagedQueryHandler(IStudentReadRepository readRepository)
                  : IRequestHandler<GetStudentsPagedQuery, PagedResult<StudentDto>>
    {
        private readonly IStudentReadRepository _readRepository = readRepository;

        public Task<PagedResult<StudentDto>> Handle(
            GetStudentsPagedQuery request,
            CancellationToken cancellationToken)
        {
            return _readRepository.GetPagedAsync(
                request.PageNumber,
                request.PageSize,
                cancellationToken);
        }
    }
}
