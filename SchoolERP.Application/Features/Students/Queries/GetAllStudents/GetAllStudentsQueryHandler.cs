using MediatR;
using SchoolERP.Application.Abstractions.Persistence.Students;
using SchoolERP.Application.Features.Students.DTOs;

namespace SchoolERP.Application.Features.Students.Queries.GetAllStudents
{
    public class GetAllStudentsQueryHandler
       : IRequestHandler<GetAllStudentsQuery, List<StudentDto>>
    {
        private readonly IStudentReadRepository _readRepository;

        public GetAllStudentsQueryHandler(IStudentReadRepository readRepository)
        {
            _readRepository = readRepository;
        }

        public async Task<List<StudentDto>> Handle(
            GetAllStudentsQuery request,
            CancellationToken cancellationToken)
        {
            var students = await _readRepository.GetAllAsync(cancellationToken);

            return [.. students.Select(student => new StudentDto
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

            })];
        }
    }
}
