using Comp1551Coursework.Common.Enums;

namespace Comp1551Coursework.Data.Entities
{
    // Represents a festival stall vendor and inherits the common person data.
    public class Vendor : Person
    {
        // Constructors

        // Initialize common contact fields through the base constructor.
        public Vendor(int id, string fullName, GenderEnum? genderId, string telephone, string email, string vendorName) : base(id, fullName, genderId, telephone, email)
        {
            VendorName = vendorName;
        }


        // Properties

        // The overridden role identifies this person as a Vendor.
        public override PersonRoleEnum RoleId => PersonRoleEnum.Vendor;
        public string VendorName { get; private set; }
        // Store the linked product category objects for the vendor.
        // The business layer validates the required category count before saving.
        public List<ProductCategory> Categories { get; private set; } = new List<ProductCategory>();


        // Methods

        // Overrides the base method to display vendor information.
        public override string GetRoleDetails()
        {
            // Collect the names of the linked product categories.
            List<string> categoryNames = new List<string>();

            foreach (ProductCategory category in Categories)
            {
                categoryNames.Add(category.Name);
            }

            // Return the business name and a category list.
            return $"Vendor Name: {VendorName}\n" +
                   $"Product Categories: {string.Join(", ", categoryNames)}";
        }
    }
}
