using Comp1551Coursework.Common.Enums;

namespace Comp1551Coursework.Data.Entities
{
    // Abstract base class for a person.
    // Defines common information shared by all three roles.
    public abstract class Person
    {
        // Constructors
        protected Person(int id, string fullName, GenderEnum? genderId, string telephone, string email)
        {
            Id = id;
            FullName = fullName;
            GenderId = genderId;
            Telephone = telephone;
            Email = email;
        }


        // Properties

        // Private setters prevent callers from assigning contact properties directly.
        // The business service validates the object before database writes.

        public int Id { get; private set; }
        public string FullName { get; private set; }
        // Gender is nullable because the user may leave it unspecified.
        public GenderEnum? GenderId { get; private set; }
        public string Telephone { get; private set; }
        public string Email { get; private set; }
        // Each subclass must provide its own role enum.
        public abstract PersonRoleEnum RoleId { get; }


        // Methods

        // Each subclass implements the details relevant to its role.
        // Calling this method through a Person reference demonstrates polymorphism.

        public abstract string GetRoleDetails();
    }
}
