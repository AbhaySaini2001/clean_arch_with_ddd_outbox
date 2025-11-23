using MediatR;
using SchoolERP.Application.Features.Students.DTOs;

namespace SchoolERP.Application.Features.Students.Queries.GetStudentById
{
    public record GetStudentByIdQuery(Guid StudentId) : IRequest<StudentDto?>;
}
