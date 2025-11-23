using SchoolERP.Domain.Common;

namespace SchoolERP.Domain.Students.ValueObjects
{
    public class GuardianInfo : ValueObject
    {
        public string FatherName { get; }
        public string MotherName { get; }
        public string GuardianPhone { get; }

        private GuardianInfo() { }

        public GuardianInfo(string father, string mother, string phone)
        {
            FatherName = father;
            MotherName = mother;
            GuardianPhone = phone;
        }

        protected override IEnumerable<object> GetEqualityComponents()
        {
            yield return FatherName;
            yield return MotherName;
            yield return GuardianPhone;
        }
    }
}
