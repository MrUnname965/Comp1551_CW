namespace Comp1551Coursework.Common.Enums
{
    // Crew employment types (Full time and Part time)
    // Values match the EmploymentTypes lookup table in SQL Server.
    // Business logic layer applies different weekly hour limits to these values.
    public enum EmploymentTypeEnum
    {
        FullTime = 1,
        PartTime = 2
    }
}
