using SchoolERP.Domain.Common;
using SchoolERP.Domain.Enums;

namespace SchoolERP.Domain.Students.ValueObjects
{
    public class PersonalInfo : ValueObject
    {
        public string FirstName { get; }
        public string LastName { get; }
        public DateTime DateOfBirth { get; }
        public Gender Gender { get; }

        private PersonalInfo() { }  // EF Core

        public PersonalInfo(string firstName, string lastName, DateTime dob, Gender gender)
        {
            FirstName = firstName;
            LastName = lastName;
            DateOfBirth = dob;
            Gender = gender;
        }

        protected override IEnumerable<object> GetEqualityComponents()
        {
            yield return FirstName;
            yield return LastName;
            yield return DateOfBirth;
            yield return Gender;
        }
    }
}
