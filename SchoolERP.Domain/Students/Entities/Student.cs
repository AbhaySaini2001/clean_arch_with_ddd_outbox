using SchoolERP.Domain.Common;
using SchoolERP.Domain.Events;
using SchoolERP.Domain.Students.ValueObjects;

namespace SchoolERP.Domain.Students.Entities
{
    public class Student : AggregateRoot
    {
        public PersonalInfo PersonalInfo { get; private set; }
        public ContactInfo ContactInfo { get; private set; }
        public GuardianInfo GuardianInfo { get; private set; }
        public AcademicInfo AcademicInfo { get; private set; }
        public Address Address { get; private set; }

        private Student() { } // EF Core

        private Student(
            PersonalInfo personalInfo,
            ContactInfo contactInfo,
            GuardianInfo guardianInfo,
            AcademicInfo academicInfo,
            Address address)
        {
            PersonalInfo = personalInfo;
            ContactInfo = contactInfo;
            GuardianInfo = guardianInfo;
            AcademicInfo = academicInfo;
            Address = address;

            AddDomainEvent(new StudentCreatedEvent(Id, ContactInfo.Email));
        }

        public static Student Create(
            PersonalInfo personalInfo,
            ContactInfo contactInfo,
            GuardianInfo guardianInfo,
            AcademicInfo academicInfo,
            Address address)
        {
            return new Student(
                personalInfo,
                contactInfo,
                guardianInfo,
                academicInfo,
                address);
        }
    }
}
