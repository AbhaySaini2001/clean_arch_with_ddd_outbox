using SchoolERP.Domain.Enums;

namespace SchoolERP.Application.Features.Students.DTOs
{
    public class StudentDto
    {
        public Guid Id { get; set; }

        // Personal Info
        public string FirstName { get; set; } = "";
        public string LastName { get; set; } = "";
        public DateTime DateOfBirth { get; set; }
        public Gender Gender { get; set; }

        // Contact Info
        public string Email { get; set; } = "";
        public string Phone { get; set; } = "";

        // Guardian Info
        public string FatherName { get; set; } = "";
        public string MotherName { get; set; } = "";
        public string GuardianPhone { get; set; } = "";

        // Academic Info
        public string RollNumber { get; set; } = "";
        public GradeLevel GradeLevel { get; set; }

        // Address
        public string Street { get; set; } = "";
        public string City { get; set; } = "";
        public string State { get; set; } = "";
        public string ZipCode { get; set; } = "";
    }
}
