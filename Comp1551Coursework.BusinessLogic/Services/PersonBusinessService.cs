using Comp1551Coursework.Common.Enums;
using Comp1551Coursework.Data.Entities;
using Comp1551Coursework.Data.Services;
using System.Net.Mail;
using System.Text.RegularExpressions;

namespace Comp1551Coursework.BusinessLogic.Services
{
    // Contains the business rules and validation of the application.
    // Ensures that records satisfy the required conditions before
    // passing database operations to the data access layer.
    public class PersonBusinessService
    {
        private PersonService personService = new PersonService();


        // Retrieve records based on the selected role.
        public List<Person> GetPeople(PersonRoleEnum? role = null)
        {
            return personService.GetPeople(role);
        }


        // Retrieve lookup data used by the add and edit form.
        public List<Genre> GetGenres()
        {
            return personService.GetGenres();
        }

        public List<ProductCategory> GetCategories()
        {
            return personService.GetCategories();
        }


        // Validates common information and role-specific business rules.
        // This method is shared by both add and update operations
        // to ensure consistent validation throughout the application.
        // Invalid data causes an exception before any database write.
        private void ValidatePerson(Person person)
        {
            // Full name validation:
            // Allow Unicode letters, including Vietnamese characters,
            // with spaces, apostrophes and hyphens between name parts.
            if (string.IsNullOrWhiteSpace(person.FullName) || person.FullName.Length > 100)
            {
                throw new ArgumentException("Full name is required and must not exceed 100 characters.");
            }

            if (!Regex.IsMatch(person.FullName, @"\A\p{L}[\p{L}\p{M}]*(?:[ '\u2019-]\p{L}[\p{L}\p{M}]*)*\z"))
            {
                throw new ArgumentException("Full name contains invalid characters.");
            }


            // Telephone validation:
            // Allow 7-15 digits with optional spaces, hyphens
            // and a leading plus sign for international numbers.
            if (string.IsNullOrWhiteSpace(person.Telephone) || person.Telephone.Length > 20)
            {
                throw new ArgumentException("Invalid telephone.");
            }

            if (!Regex.IsMatch(person.Telephone, @"\A\+?[0-9]+(?:[ -][0-9]+)*\z"))
            {
                throw new ArgumentException("Telephone contains invalid characters.");
            }

            int digitCount = person.Telephone.Count(char.IsDigit);

            if (digitCount < 7 || digitCount > 15)
            {
                throw new ArgumentException("Telephone must contain 7 to 15 digits.");
            }


            // Email validation:
            // Require a valid email format without whitespace.
            // Email uniqueness is checked separately before saving.
            if (string.IsNullOrWhiteSpace(person.Email) || person.Email.Length > 254 || person.Email.Any(char.IsWhiteSpace) || !MailAddress.TryCreate(person.Email, out var address) || address.Address != person.Email)
            {
                throw new ArgumentException("Invalid email address.");
            }


            // Performer validation:
            // The fee must be between 0 and 1,000,000 with up to two decimal places.
            // Exactly two different genres must be selected.
            if (person is Performer performer)
            {
                if (performer.Fee < 0 || performer.Fee > 1000000 || decimal.Round(performer.Fee, 2) != performer.Fee)
                {
                    throw new ArgumentException("Invalid fee.");
                }

                if (performer.Genres.Count != 2 || performer.Genres.Select(g => g.Id).Distinct().Count() != 2)
                {
                    throw new ArgumentException("Please select exactly 2 genres.");
                }
            }


            // Crew validation:
            // The hourly rate follows the same money limits as performer fees.
            // Full-time crew must work 25-40 hours per week,
            // while part-time crew must work 1-24 hours per week.
            else if (person is Crew crew)
            {
                if (crew.HourlyRate < 0 || crew.HourlyRate > 1000000 || decimal.Round(crew.HourlyRate, 2) != crew.HourlyRate)
                {
                    throw new ArgumentException("Invalid hourly rate.");
                }

                if (crew.EmploymentTypeId == EmploymentTypeEnum.FullTime)
                {
                    if (crew.WeeklyHours < 25 || crew.WeeklyHours > 40)
                    {
                        throw new ArgumentException("FullTime crew must work 25-40 hours.");
                    }
                }
                else if (crew.EmploymentTypeId == EmploymentTypeEnum.PartTime)
                {
                    if (crew.WeeklyHours < 1 || crew.WeeklyHours > 24)
                    {
                        throw new ArgumentException("PartTime crew must work 1-24 hours.");
                    }
                }
                else
                {
                    throw new ArgumentException("Invalid employment type.");
                }
            }


            // Vendor validation:
            // The vendor name must contain at least one letter or digit
            // and must not contain control characters.
            // Exactly three different product categories must be selected.
            else if (person is Vendor vendor)
            {
                if (string.IsNullOrWhiteSpace(vendor.VendorName) || vendor.VendorName.Length > 150)
                {
                    throw new ArgumentException("Vendor name is required and must not exceed 150 characters.");
                }

                if (!vendor.VendorName.Any(char.IsLetterOrDigit) || vendor.VendorName.Any(char.IsControl))
                {
                    throw new ArgumentException("Invalid vendor name.");
                }

                if (vendor.Categories.Count != 3 || vendor.Categories.Select(c => c.Id).Distinct().Count() != 3)
                {
                    throw new ArgumentException("Please select exactly 3 categories.");
                }
            }
            else
            {
                throw new ArgumentException("Invalid person role.");
            }
        }


        // Validates a new person and checks email uniqueness
        // before passing the record to the data access layer.
        public void AddPerson(Person person)
        {
            ValidatePerson(person);

            if (personService.EmailExists(person.Email))
            {
                throw new ArgumentException("This email already exists.");
            }

            personService.AddPerson(person);
        }


        // Validates the edited record and its existing Person ID.
        // Excludes the current person's ID when checking for duplicate emails,
        // allowing the original email address to remain unchanged.
        public void UpdatePerson(Person person)
        {
            ValidatePerson(person);

            if (person.Id <= 0)
            {
                throw new ArgumentException("Invalid person ID.");
            }

            if (personService.EmailExists(person.Email, person.Id))
            {
                throw new ArgumentException("This email already exists.");
            }

            personService.UpdatePerson(person);
        }


        // Validates the Person ID before requesting permanent deletion.
        public void DeletePerson(int id)
        {
            if (id <= 0)
            {
                throw new ArgumentException("Invalid person ID.");
            }

            personService.DeletePerson(id);
        }
    }
}