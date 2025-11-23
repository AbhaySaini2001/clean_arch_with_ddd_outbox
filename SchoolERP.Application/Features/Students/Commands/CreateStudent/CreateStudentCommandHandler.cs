using MediatR;
using SchoolERP.Application.Abstractions.Persistence.Students;
using SchoolERP.Application.Features.Students.DTOs;
using SchoolERP.Domain.Students.Entities;
using SchoolERP.Domain.Students.ValueObjects;
using System;
using System.Collections.Generic;
using System.Text;

namespace SchoolERP.Application.Features.Students.Commands.CreateStudent
{
    public class CreateStudentCommandHandler(IStudentWriteRepository writeRepository)
                : IRequestHandler<CreateStudentCommand, CreateStudentResult>
    {
        private readonly IStudentWriteRepository _writeRepository = writeRepository;

        public async Task<CreateStudentResult> Handle(
            CreateStudentCommand request,
            CancellationToken cancellationToken)
        {
            var student = Student.Create(
                new PersonalInfo(
                    request.PersonalInfo.FirstName,
                    request.PersonalInfo.LastName,
                    request.PersonalInfo.DateOfBirth,
                    request.PersonalInfo.Gender),

                new ContactInfo(
                    request.ContactInfo.Email,
                    request.ContactInfo.Phone),

                new GuardianInfo(
                    request.GuardianInfo.FatherName,
                    request.GuardianInfo.MotherName,
                    request.GuardianInfo.GuardianPhone),

                new AcademicInfo(
                    request.AcademicInfo.RollNumber,
                    request.AcademicInfo.GradeLevel),

                new Address(
                    request.Address.Street,
                    request.Address.City,
                    request.Address.State,
                    request.Address.ZipCode)
            );

            await _writeRepository.AddAsync(student, cancellationToken);

            return new CreateStudentResult(student.Id);
        }
    }
}
