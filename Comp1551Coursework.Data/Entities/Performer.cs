using Comp1551Coursework.Common.Enums;

namespace Comp1551Coursework.Data.Entities
{
    // Represents a festival artist or DJ and inherits common contact fields.
    public class Performer : Person
    {
        // Constructors

        // Pass the common values to the Person constructor and store the fee.

        public Performer(int id, string fullName, GenderEnum? genderId, string telephone, string email, decimal fee) : base(id, fullName, genderId, telephone, email)
        {
            Fee = fee;
        }


        // Properties

        // The overridden role identifies this subclass as a Performer.
        public override PersonRoleEnum RoleId => PersonRoleEnum.Performer;
        public decimal Fee { get; private set; }
        // Keep the selected genres as objects containing IDs and names.
        // The collection represents the performer's many-to-many relationship.
        public List<Genre> Genres { get; private set; } = new List<Genre>();


        // Methods

        // Overrides the base method to display performer information.

        public override string GetRoleDetails()
        {
            // Collect the readable names of the linked genres.
            List<string> genreNames = new List<string>();

            foreach (Genre genre in Genres)
            {
                genreNames.Add(genre.Name);
            }

            // Format the fee to two decimal places and join the genre names.
            return $"Fee: ${Fee:F2}\n" +
                   $"Genres: {string.Join(", ", genreNames)}";
        }
    }
}
