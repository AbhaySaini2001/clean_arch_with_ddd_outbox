using SchoolERP.Api.Models.Students;
using SchoolERP.Domain.Enums;
using Swashbuckle.AspNetCore.Filters;


namespace SchoolERP.Api.SwaggerExamples
{
    public class CreateStudentRequestExample : IExamplesProvider<CreateStudentRequest>
    {
        public CreateStudentRequest GetExamples()
        {
            return new CreateStudentRequest
            {
                FirstName = "Aditi",
                LastName = "Saini",
                DateOfBirth = new DateTime(2012, 05, 17),
                Gender = Gender.Female,
                Email = "aditi@example.com",
                Phone = "9876543210",
                FatherName = "Rajesh Saini",
                MotherName = "Kiran Saini",
                GuardianPhone = "9876543210",
                RollNumber = "STD-001",
                GradeLevel = GradeLevel.Grade6,
                Street = "123 Main St",
                City = "Delhi",
                State = "Delhi",
                ZipCode = "110001"
            };
        }
    }
}
