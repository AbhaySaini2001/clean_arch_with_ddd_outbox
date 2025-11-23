using SchoolERP.Domain.Common;

namespace SchoolERP.Domain.Students.ValueObjects
{
    public class Address : ValueObject
    {
        public string Street { get; }
        public string City { get; }
        public string State { get; }
        public string ZipCode { get; }

        private Address() { }

        public Address(string street, string city, string state, string zip)
        {
            Street = street;
            City = city;
            State = state;
            ZipCode = zip;
        }

        protected override IEnumerable<object> GetEqualityComponents()
        {
            yield return Street;
            yield return City;
            yield return State;
            yield return ZipCode;
        }
    }
}
