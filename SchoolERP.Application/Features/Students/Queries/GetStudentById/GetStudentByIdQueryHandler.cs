using MediatR;
using SchoolERP.Application.Abstractions.Persistence.Students;
using SchoolERP.Application.Features.Students.DTOs;

namespace SchoolERP.Application.Features.Students.Queries.GetStudentById
{
    public class GetStudentByIdQueryHandler(IStudentReadRepository readRepository)
                  : IRequestHandler<GetStudentByIdQuery, StudentDto?>
    {
        private readonly IStudentReadRepository _readRepository = readRepository;

        public async Task<StudentDto?> Handle(
            GetStudentByIdQuery request,
            CancellationToken cancellationToken)
        {
            var student = await _readRepository.GetByIdAsync(request.StudentId, cancellationToken);

            if (student is null)
                return null;

            return new StudentDto
            {
                Id = student.Id,

                FirstName = student.FirstName,
                LastName = student.LastName,
                Gender = student.Gender,
                DateOfBirth = student.DateOfBirth,

                Email = student.Email,
                Phone = student.Phone,

                FatherName = student.FatherName,
                MotherName = student.MotherName,
                GuardianPhone = student.GuardianPhone,

                RollNumber = student.RollNumber,
                GradeLevel = student.GradeLevel,

                Street = student.Street,
                City = student.City,
                State = student.State,
                ZipCode = student.ZipCode,
            };
        }
    }
}
