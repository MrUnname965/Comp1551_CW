namespace Comp1551Coursework.Data.Entities
{
    // Represents one available music genre from the database lookup table.
    public class Genre
    {
        // Constructors

        // Initialize the database ID and readable genre name.
        public Genre(int id, string name)
        {
            Id = id;
            Name = name;
        }

        // Properties

        // Private setters protect the ID and name from direct changes.
        public int Id { get; private set; }
        public string Name { get; private set; }
    }
}
