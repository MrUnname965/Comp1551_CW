using Comp1551Coursework.Common.Enums;
using Comp1551Coursework.Data.Common;
using Comp1551Coursework.Data.Entities;
using Microsoft.Data.SqlClient;
using System.Data;

namespace Comp1551Coursework.Data.Services
{
    // This class handles SQL Server operations.
    // All database commands are kept here, away from the user interface.
    public class PersonService
    {

        // Returns all people or only those belonging to the selected role.
        // A null role means that no role filter is applied.
        // Each returned object includes common and role-specific details.
        public List<Person> GetPeople(PersonRoleEnum? role = null)
        {
            var people = new List<Person>();

            using var connection = new SqlConnection(Configs.ConnectionString);
            connection.Open();

            // Retrieve common and role-specific information using LEFT JOIN.
            string query = @"
                            SELECT p.Id, p.FullName, p.GenderId,
                                   p.Telephone, p.Email, p.RoleId,
                                   pf.Fee, c.HourlyRate, c.EmploymentTypeId,
                                   c.WeeklyHours, v.VendorName
                            FROM dbo.People p
                            LEFT JOIN dbo.Performers pf ON p.Id = pf.PersonId
                            LEFT JOIN dbo.Crew c ON p.Id = c.PersonId
                            LEFT JOIN dbo.Vendors v ON p.Id = v.PersonId";

            // Apply the role filter only when a specific role is selected.
            // A null role returns records from all three roles.
            if (role != null)
            {
                query += " WHERE p.RoleId = @RoleId";
            }
            query += " ORDER BY p.Id";

            using var command = new SqlCommand(query, connection);

            if (role != null)
            {
                command.Parameters.Add("@RoleId", SqlDbType.Int).Value = (int)role.Value;
            }

            using (var reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    int id = (int)reader["Id"];
                    string fullName = (string)reader["FullName"];
                    string telephone = (string)reader["Telephone"];
                    string email = (string)reader["Email"];
                    PersonRoleEnum roleId = (PersonRoleEnum)(int)reader["RoleId"];
                    GenderEnum? genderId = null;

                    if (reader["GenderId"] != DBNull.Value)
                    {
                        genderId = (GenderEnum)(byte)reader["GenderId"];
                    }

                    // Map database records to the appropriate Person subclass.
                    switch (roleId)
                    {
                        case PersonRoleEnum.Performer:
                            people.Add(new Performer(id, fullName, genderId, telephone, email, 
                                (decimal)reader["Fee"]));

                            break;

                        case PersonRoleEnum.Crew:

                            people.Add(new Crew(id, fullName, genderId, telephone, email,
                                (decimal)reader["HourlyRate"],
                                (EmploymentTypeEnum)(byte)reader["EmploymentTypeId"],
                                (int)reader["WeeklyHours"]));

                            break;

                        case PersonRoleEnum.Vendor:

                            people.Add(new Vendor(id, fullName, genderId, telephone, email,
                                (string)reader["VendorName"]));

                            break;
                    }
                }
            }

            // Load related genres and categories after closing the main reader.
            // Reuse the existing connection to complete the Person objects.
            if (role == null || role == PersonRoleEnum.Performer)
            {
                LoadPerformerGenres(connection, people);
            }

            if (role == null || role == PersonRoleEnum.Vendor)
            {
                LoadVendorCategories(connection, people);
            }

            return people;
        }


        // Retrieves performer genres through the PerformerGenres link table.
        // Matches each relationship to a Performer using its Person ID
        // and adds the genre to the existing object.
        private void LoadPerformerGenres(SqlConnection connection, List<Person> people)
        {
            string query = @"
                            SELECT pg.PerformerId, g.Id, g.Name
                            FROM dbo.PerformerGenres pg
                            JOIN dbo.Genres g ON pg.GenreId = g.Id
                            ORDER BY pg.PerformerId, g.Id";

            using var command = new SqlCommand(query, connection);
            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                int performerId = (int)reader["PerformerId"];

                foreach (Person person in people)
                {
                    if (person is Performer performer && performer.Id == performerId)
                    {
                        performer.Genres.Add(new Genre((int)reader["Id"], (string)reader["Name"]));

                        break;
                    }
                }
            }
        }


        // Retrieves vendor categories through the VendorCategories link table.
        // Matches each relationship to a Vendor using its Person ID
        // and fills the vendor's category collection.
        private void LoadVendorCategories(SqlConnection connection, List<Person> people)
        {
            string query = @"
                            SELECT vc.VendorId, pc.Id, pc.Name
                            FROM dbo.VendorCategories vc
                            JOIN dbo.ProductCategories pc ON vc.CategoryId = pc.Id
                            ORDER BY vc.VendorId, pc.Id";

            using var command = new SqlCommand(query, connection);
            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                int vendorId = (int)reader["VendorId"];

                foreach (Person person in people)
                {
                    if (person is Vendor vendor && vendor.Id == vendorId)
                    {
                        vendor.Categories.Add(new ProductCategory((int)reader["Id"], (string)reader["Name"]));

                        break;
                    }
                }
            }
        }


        // Retrieves available genres from the database for the input form.
        // Each object contains an ID for saving and a name for displaying.
        public List<Genre> GetGenres()
        {
            var genres = new List<Genre>();

            using var connection = new SqlConnection(Configs.ConnectionString);
            connection.Open();

            string query = "SELECT Id, Name FROM dbo.Genres ORDER BY Id";

            using var command = new SqlCommand(query, connection);
            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                genres.Add(new Genre((int)reader["Id"], (string)reader["Name"]));
            }

            return genres;
        }


        // Retrieves available product categories for vendor selection.
        // The category IDs are used when saving vendor-category relationships.
        public List<ProductCategory> GetCategories()
        {
            var categories = new List<ProductCategory>();

            using var connection = new SqlConnection(Configs.ConnectionString);
            connection.Open();

            string query = "SELECT Id, Name FROM dbo.ProductCategories ORDER BY Id";

            using var command = new SqlCommand(query, connection);
            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                categories.Add(new ProductCategory((int)reader["Id"], (string)reader["Name"]));
            }

            return categories;
        }


        // Checks whether an email address is already used by another person.
        // During editing, the current Person ID is excluded from the check
        // so the person can keep their existing email address.
        public bool EmailExists(string email, int excludedId = 0)
        {
            using var connection = new SqlConnection(Configs.ConnectionString);
            connection.Open();

            string query = @"
                            SELECT COUNT(*)
                            FROM dbo.People
                            WHERE Email = @Email AND Id != @ExcludedId";

            using var command = new SqlCommand(query, connection);

            command.Parameters.Add("@Email", SqlDbType.NVarChar, 254).Value = email;
            command.Parameters.AddWithValue("@ExcludedId", excludedId);

            int count = (int)command.ExecuteScalar();

            return count > 0;
        }


        // Adds a new person together with their role-specific information.
        // A transaction ensures that all related records are saved together.
        // If any database operation fails before commit, the changes are rolled back.
        public void AddPerson(Person person)
        {
            using var connection = new SqlConnection(Configs.ConnectionString);
            connection.Open();

            using var transaction = connection.BeginTransaction();

            // Insert common information and retrieve the generated Person ID.
            // This ID is used to connect the person with their role-specific records.
            string query = @"
                            INSERT INTO dbo.People
                                (FullName, GenderId, Telephone, Email, RoleId)
                            OUTPUT INSERTED.Id
                            VALUES
                                (@FullName, @GenderId, @Telephone, @Email, @RoleId)";

            using var command = new SqlCommand(query, connection, transaction);

            command.Parameters.AddWithValue("@FullName", person.FullName);
            command.Parameters.Add("@GenderId", SqlDbType.TinyInt).Value = person.GenderId == null ? DBNull.Value : (object)(byte)person.GenderId.Value;
            command.Parameters.Add("@Telephone", SqlDbType.VarChar, 20).Value = person.Telephone;
            command.Parameters.AddWithValue("@Email", person.Email);
            command.Parameters.AddWithValue("@RoleId", (int)person.RoleId);

            int personId = (int)command.ExecuteScalar();

            // Save performer information.
            if (person is Performer performer)
            {
                string performerQuery = @"
                                        INSERT INTO dbo.Performers (PersonId, Fee)
                                        VALUES (@PersonId, @Fee)";

                using var performerCommand = new SqlCommand(performerQuery, connection, transaction);

                performerCommand.Parameters.AddWithValue("@PersonId", personId);
                performerCommand.Parameters.AddWithValue("@Fee", performer.Fee);

                performerCommand.ExecuteNonQuery();

                // Save the selected genre relationships.
                foreach (Genre genre in performer.Genres)
                {
                    string genreQuery = @"
                                         INSERT INTO dbo.PerformerGenres (PerformerId, GenreId)
                                         VALUES (@PerformerId, @GenreId)";

                    using var genreCommand = new SqlCommand(genreQuery, connection, transaction);

                    genreCommand.Parameters.AddWithValue("@PerformerId", personId);
                    genreCommand.Parameters.AddWithValue("@GenreId", genre.Id);

                    genreCommand.ExecuteNonQuery();
                }
            }

            // Save crew payment and employment information.
            else if (person is Crew crew)
            {
                string crewQuery = @"
                                    INSERT INTO dbo.Crew
                                        (PersonId, HourlyRate, EmploymentTypeId, WeeklyHours)
                                    VALUES
                                        (@PersonId, @HourlyRate, @EmploymentTypeId, @WeeklyHours)";

                using var crewCommand = new SqlCommand(crewQuery, connection, transaction);

                crewCommand.Parameters.AddWithValue("@PersonId", personId);
                crewCommand.Parameters.AddWithValue("@HourlyRate", crew.HourlyRate);
                crewCommand.Parameters.AddWithValue("@EmploymentTypeId", (byte)crew.EmploymentTypeId);
                crewCommand.Parameters.AddWithValue("@WeeklyHours", crew.WeeklyHours);

                crewCommand.ExecuteNonQuery();
            }

            // Save vendor information.
            else if (person is Vendor vendor)
            {
                string vendorQuery = @"
                                      INSERT INTO dbo.Vendors (PersonId, VendorName)
                                      VALUES (@PersonId, @VendorName)";

                using var vendorCommand = new SqlCommand(vendorQuery, connection, transaction);

                vendorCommand.Parameters.AddWithValue("@PersonId", personId);
                vendorCommand.Parameters.AddWithValue("@VendorName", vendor.VendorName);

                vendorCommand.ExecuteNonQuery();

                // Save the selected product category relationships.
                foreach (ProductCategory category in vendor.Categories)
                {
                    string categoryQuery = @"
                                            INSERT INTO dbo.VendorCategories (VendorId, CategoryId)
                                            VALUES (@VendorId, @CategoryId)";

                    using var categoryCommand = new SqlCommand(categoryQuery, connection, transaction);

                    categoryCommand.Parameters.AddWithValue("@VendorId", personId);
                    categoryCommand.Parameters.AddWithValue("@CategoryId", category.Id);

                    categoryCommand.ExecuteNonQuery();
                }
            }
            else
            {
                throw new ArgumentException("Invalid person role.");
            }

            transaction.Commit();
        }


        // Updates an existing person without changing their ID or role.
        // Common information and role-specific details are updated
        // within one transaction to maintain database consistency.
        // Existing genre and category links are replaced by the new selections.
        public void UpdatePerson(Person person)
        {
            using var connection = new SqlConnection(Configs.ConnectionString);
            connection.Open();

            using var transaction = connection.BeginTransaction();

            // Update common information using the existing Person ID and role.
            string query = @"
                            UPDATE dbo.People
                            SET FullName = @FullName,
                                GenderId = @GenderId,
                                Telephone = @Telephone,
                                Email = @Email
                            WHERE Id = @Id AND RoleId = @RoleId";

            using var command = new SqlCommand(query, connection, transaction);

            command.Parameters.AddWithValue("@Id", person.Id);
            command.Parameters.AddWithValue("@FullName", person.FullName);
            command.Parameters.AddWithValue("@RoleId", (int)person.RoleId);
            command.Parameters.Add("@GenderId", SqlDbType.TinyInt).Value = person.GenderId == null ? DBNull.Value : (object)(byte)person.GenderId.Value;
            command.Parameters.Add("@Telephone", SqlDbType.VarChar, 20).Value = person.Telephone;
            command.Parameters.AddWithValue("@Email", person.Email);

            int rowsAffected = command.ExecuteNonQuery();

            // Stop the update if the person no longer exists
            // or the stored role does not match the selected person.
            if (rowsAffected == 0)
            {
                throw new ArgumentException("Person not found or role has changed.");
            }

            // Update the performer fee and remove the previous genre links.
            if (person is Performer performer)
            {
                string performerQuery = @"
                                         UPDATE dbo.Performers
                                         SET Fee = @Fee
                                         WHERE PersonId = @PersonId;

                                         DELETE FROM dbo.PerformerGenres
                                         WHERE PerformerId = @PersonId;";

                using var performerCommand = new SqlCommand(performerQuery, connection, transaction);

                performerCommand.Parameters.AddWithValue("@PersonId", person.Id);
                performerCommand.Parameters.AddWithValue("@Fee", performer.Fee);

                performerCommand.ExecuteNonQuery();

                // Rebuild genre relationships using the current selection.
                foreach (Genre genre in performer.Genres)
                {
                    string genreQuery = @"
                                         INSERT INTO dbo.PerformerGenres (PerformerId, GenreId)
                                         VALUES (@PerformerId, @GenreId)";

                    using var genreCommand = new SqlCommand(genreQuery, connection, transaction);

                    genreCommand.Parameters.AddWithValue("@PerformerId", person.Id);
                    genreCommand.Parameters.AddWithValue("@GenreId", genre.Id);

                    genreCommand.ExecuteNonQuery();
                }
            }

            // Update crew payment and employment information.
            else if (person is Crew crew)
            {
                string crewQuery = @"
                                    UPDATE dbo.Crew
                                    SET HourlyRate = @HourlyRate,
                                        EmploymentTypeId = @EmploymentTypeId,
                                        WeeklyHours = @WeeklyHours
                                    WHERE PersonId = @PersonId";

                using var crewCommand = new SqlCommand(crewQuery, connection, transaction);

                crewCommand.Parameters.AddWithValue("@PersonId", person.Id);
                crewCommand.Parameters.AddWithValue("@HourlyRate", crew.HourlyRate);
                crewCommand.Parameters.AddWithValue("@EmploymentTypeId", (byte)crew.EmploymentTypeId);
                crewCommand.Parameters.AddWithValue("@WeeklyHours", crew.WeeklyHours);

                if (crewCommand.ExecuteNonQuery() == 0)
                {
                    throw new ArgumentException("Crew details not found.");
                }
            }

            // Update the vendor name and remove the previous category links.
            else if (person is Vendor vendor)
            {
                string vendorQuery = @"
                                      UPDATE dbo.Vendors
                                      SET VendorName = @VendorName
                                      WHERE PersonId = @PersonId;

                                      DELETE FROM dbo.VendorCategories
                                      WHERE VendorId = @PersonId;";

                using var vendorCommand = new SqlCommand(vendorQuery, connection, transaction);

                vendorCommand.Parameters.AddWithValue("@PersonId", person.Id);
                vendorCommand.Parameters.AddWithValue("@VendorName", vendor.VendorName);

                vendorCommand.ExecuteNonQuery();

                // Rebuild category relationships using the current selection.
                foreach (ProductCategory category in vendor.Categories)
                {
                    string categoryQuery = @"
                                            INSERT INTO dbo.VendorCategories (VendorId, CategoryId)
                                            VALUES (@VendorId, @CategoryId)";

                    using var categoryCommand = new SqlCommand(categoryQuery, connection, transaction);

                    categoryCommand.Parameters.AddWithValue("@VendorId", person.Id);
                    categoryCommand.Parameters.AddWithValue("@CategoryId", category.Id);

                    categoryCommand.ExecuteNonQuery();
                }
            }
            else
            {
                throw new ArgumentException("Invalid person role.");
            }

            transaction.Commit();
        }


        // Deletes an existing person by their Person ID.
        // ON DELETE CASCADE automatically removes related role and link records
        // while keeping the original lookup tables unchanged.
        // An exception is thrown if no matching person is found.
        public void DeletePerson(int id)
        {
            using var connection = new SqlConnection(Configs.ConnectionString);
            connection.Open();

            string query = "DELETE FROM dbo.People WHERE Id = @Id";

            using var command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@Id", id);

            int rowsAffected = command.ExecuteNonQuery();

            if (rowsAffected == 0)
            {
                throw new ArgumentException("Person not found.");
            }
        }
    }
}