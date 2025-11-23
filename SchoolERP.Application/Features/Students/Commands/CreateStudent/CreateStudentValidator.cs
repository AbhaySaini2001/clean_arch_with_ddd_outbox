using FluentValidation; // Add this using directive

namespace SchoolERP.Application.Features.Students.Commands.CreateStudent
{
    public class CreateStudentValidator : AbstractValidator<CreateStudentCommand>
    {
        public CreateStudentValidator()
        {
            RuleFor(x => x.PersonalInfo.FirstName)
                .NotEmpty();

            RuleFor(x => x.ContactInfo.Email)
                .NotEmpty()
                .EmailAddress();

            RuleFor(x => x.AcademicInfo.RollNumber)
                .NotEmpty();
        }
    }
}
