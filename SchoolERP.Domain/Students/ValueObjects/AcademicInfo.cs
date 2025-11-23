using SchoolERP.Domain.Common;
using SchoolERP.Domain.Enums;

namespace SchoolERP.Domain.Students.ValueObjects
{
    public class AcademicInfo : ValueObject
    {
        public string RollNumber { get; }
        public GradeLevel GradeLevel { get; }

        private AcademicInfo() { }

        public AcademicInfo(string rollNumber, GradeLevel grade)
        {
            RollNumber = rollNumber;
            GradeLevel = grade;
        }

        protected override IEnumerable<object> GetEqualityComponents()
        {
            yield return RollNumber;
            yield return GradeLevel;
        }
    }
}
