using Comp1551Coursework.Common.Enums;

namespace Comp1551Coursework.Data.Entities
{
    // Represents festival staff or volunteers using the Person base class.
    public class Crew : Person
    {
        // Constructors

        // Initialize inherited contact information and crew employment data.

        public Crew(int id, string fullName, GenderEnum? genderId, string telephone, string email, decimal hourlyRate, EmploymentTypeEnum employmentTypeId, int weeklyHours) : base(id, fullName, genderId, telephone, email)
        {
            HourlyRate = hourlyRate;
            EmploymentTypeId = employmentTypeId;
            WeeklyHours = weeklyHours;
        }


        // Properties

        // This subclass always reports the Crew role.
        public override PersonRoleEnum RoleId => PersonRoleEnum.Crew;
        // Private setters protect the stored hourly rate and employment properties.
        public decimal HourlyRate { get; private set; }
        public EmploymentTypeEnum EmploymentTypeId { get; private set; }
        public int WeeklyHours { get; private set; }


        // Methods

        // Overrides the base method to display crew information.
        public override string GetRoleDetails()
        {
            // Return the rate, employment type and hours on separate lines.
            return $"Hourly Rate: ${HourlyRate:F2}\n" +
                   $"Employment Type: {EmploymentTypeId}\n" +
                   $"Weekly Hours: {WeeklyHours}";
        }
    }
}
