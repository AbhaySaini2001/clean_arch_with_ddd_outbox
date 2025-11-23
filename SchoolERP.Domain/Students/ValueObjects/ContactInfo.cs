using SchoolERP.Domain.Common;

namespace SchoolERP.Domain.Students.ValueObjects
{
    public class ContactInfo : ValueObject
    {
        public string Email { get; }
        public string Phone { get; }

        private ContactInfo() { }

        public ContactInfo(string email, string phone)
        {
            Email = email;
            Phone = phone;
        }

        protected override IEnumerable<object> GetEqualityComponents()
        {
            yield return Email;
            yield return Phone;
        }
    }
}
