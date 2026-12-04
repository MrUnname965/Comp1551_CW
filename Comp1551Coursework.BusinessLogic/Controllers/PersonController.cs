using Comp1551Coursework.Common.Enums;
using Comp1551Coursework.Data.Entities;
using Comp1551Coursework.BusinessLogic.Services;

namespace Comp1551Coursework.BusinessLogic.Controllers
{
    // Connects the user interface with the business layer.
    // Delegates requests without performing validation
    // or accessing the database directly.
    public class PersonController
    {
        private PersonBusinessService personBusinessService = new PersonBusinessService();

        // Record retrieval and role filtering
        public List<Person> GetPeople(PersonRoleEnum? role = null)
        {
            return personBusinessService.GetPeople(role);
        }

        // Lookup data for the add and edit form
        public List<Genre> GetGenres()
        {
            return personBusinessService.GetGenres();
        }

        public List<ProductCategory> GetCategories()
        {
            return personBusinessService.GetCategories();
        }

        // Record management operations.
        // Validation and persistence are handled by the lower layers.
        public void AddPerson(Person person)
        {
            personBusinessService.AddPerson(person);
        }

        public void UpdatePerson(Person person)
        {
            personBusinessService.UpdatePerson(person);
        }

        public void DeletePerson(int id)
        {
            personBusinessService.DeletePerson(id);
        }
    }
}