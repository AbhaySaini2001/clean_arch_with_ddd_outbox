using MediatR;
using SchoolERP.Application.Features.Students.DTOs;
using SchoolERP.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace SchoolERP.Application.Features.Students.Commands.CreateStudent
{
    public record PersonalInfoInput(
        string FirstName,
        string LastName,
        DateTime DateOfBirth,
        Gender Gender);

    public record ContactInfoInput(
        string Email,
        string Phone);

    public record GuardianInfoInput(
        string FatherName,
        string MotherName,
        string GuardianPhone);

    public record AcademicInfoInput(
        string RollNumber,
        GradeLevel GradeLevel);

    public record AddressInput(
        string Street,
        string City,
        string State,
        string ZipCode);

    public record CreateStudentCommand(
        PersonalInfoInput PersonalInfo,
        ContactInfoInput ContactInfo,
        GuardianInfoInput GuardianInfo,
        AcademicInfoInput AcademicInfo,
        AddressInput Address
    ) : IRequest<CreateStudentResult>;
}
