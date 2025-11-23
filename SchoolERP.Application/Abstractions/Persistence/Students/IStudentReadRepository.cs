using SchoolERP.Application.Common.Pagination;
using SchoolERP.Application.Features.Students.DTOs;
using SchoolERP.Domain.Students.Entities;

namespace SchoolERP.Application.Abstractions.Persistence.Students
{
    public interface IStudentReadRepository
    {
        Task<StudentDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task<IReadOnlyList<StudentDto>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default);
        Task<PagedResult<StudentDto>> GetPagedAsync(int pageNumber, int pageSize, CancellationToken cancellationToken);
        Task<PagedResult<StudentDto>> GetAdvancedAsync(
                                                  QueryFilters filters,
                                                  SortOptions sort,
                                                  int pageNumber,
                                                  int pageSize,
                                                  CancellationToken cancellationToken);


    }
}
