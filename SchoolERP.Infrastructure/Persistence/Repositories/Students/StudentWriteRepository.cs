using SchoolERP.Application.Abstractions.Persistence.Students;
using SchoolERP.Domain.Students.Entities;
using SchoolERP.Infrastructure.Persistence.Data;
using Microsoft.EntityFrameworkCore;

namespace SchoolERP.Infrastructure.Persistence.Repositories.Students
{
    public class StudentWriteRepository(
        SchoolDbContext context
       )
        : IStudentWriteRepository
    {
        private readonly SchoolDbContext _context = context;

        public async Task AddAsync(Student student, CancellationToken cancellationToken = default)
        {
            await _context.Students.AddAsync(student, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
        }

        public Task UpdateAsync(Student student, CancellationToken cancellationToken = default)
        {
            _context.Students.Update(student);
            return Task.CompletedTask;
        }

        public Task DeleteAsync(Student student, CancellationToken cancellationToken = default)
        {
            _context.Students.Remove(student);
            return Task.CompletedTask;
        }

        public Task<Student?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return _context.Students
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken: cancellationToken);
        }
    }

}
