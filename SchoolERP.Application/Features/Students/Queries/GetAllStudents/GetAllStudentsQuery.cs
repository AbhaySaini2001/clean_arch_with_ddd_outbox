using MediatR;
using SchoolERP.Application.Features.Students.DTOs;

namespace SchoolERP.Application.Features.Students.Queries.GetAllStudents
{
    public record GetAllStudentsQuery : IRequest<List<StudentDto>>;
}
