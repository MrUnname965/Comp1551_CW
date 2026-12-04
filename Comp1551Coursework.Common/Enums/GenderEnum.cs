namespace Comp1551Coursework.Common.Enums
{
    // Selectable gender values stored in the database.
    // Not specified in the View layer is represented by a nullable GenderEnum rather than another enum value.
    // These values match the Genders lookup table.
    public enum GenderEnum
    {
        Male = 0,
        Female = 1,
        Other = 2
    }
}
