namespace Comp1551Coursework.Data.Entities
{
    // Represents one product category from the database lookup table.
    public class ProductCategory
    {
        // Constructors

        // Initialize the category ID and its display name.
        public ProductCategory(int id, string name)
        {
            Id = id;
            Name = name;
        }

        // Properties

        // The ID identifies the category when saving vendor-category links.
        public int Id { get; private set; }
        public string Name { get; private set; }
    }
}
