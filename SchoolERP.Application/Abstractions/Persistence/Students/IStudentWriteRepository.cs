using SchoolERP.Domain.Students.Entities;

namespace SchoolERP.Application.Abstractions.Persistence.Students
{
    public interface IStudentWriteRepository
    {
        Task AddAsync(Student student, CancellationToken cancellationToken = default);
        Task UpdateAsync(Student student, CancellationToken cancellationToken = default);
        Task DeleteAsync(Student student, CancellationToken cancellationToken = default);
        Task<Student?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    }
}
