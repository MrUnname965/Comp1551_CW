using Comp1551Coursework.BusinessLogic.Controllers;
using Comp1551Coursework.Common.Enums;
using Comp1551Coursework.Data.Entities;

namespace Comp1551Coursework.WindowsForm
{
    // Shared input form for adding and editing records.
    // Collects common and role-specific information from the user
    // and sends the corresponding Person object to the controller.
    public partial class FormPerson : Form
    {
        private PersonController controller = new PersonController();
        // Null represents add mode; an existing Person represents edit mode.
        private Person? editingPerson = null;


        // Default constructor.
        // Initializes the form for adding a new person.
        public FormPerson()
        {
            InitializeComponent();
        }


        // Initializes the form for editing an existing person.
        // Reuses the default constructor.
        public FormPerson(Person person) : this()
        {
            editingPerson = person;
        }


        // Initializes default selections and loads available lookup data.
        // In edit mode, the existing person details are loaded
        // after the genre and category lists have been populated.
        private void FormPerson_Load(object sender, EventArgs e)
        {
            try
            {
                comboBoxGender.SelectedIndex = 0;
                comboBoxEmploymentType.SelectedIndex = 0;
                comboBoxRole.SelectedIndex = 0;

                // Load genres
                checkedListBoxGenres.DisplayMember = "Name";

                foreach (Genre genre in controller.GetGenres())
                {
                    checkedListBoxGenres.Items.Add(genre);
                }

                // Load categories
                checkedListBoxCategories.DisplayMember = "Name";

                foreach (ProductCategory category in controller.GetCategories())
                {
                    checkedListBoxCategories.Items.Add(category);
                }

                // If editing an existing person, load their details
                if (editingPerson != null)
                {
                    Text = "Edit Person";
                    labelTitle.Text = "Edit Existing Person";
                    buttonSave.Text = "Update";

                    LoadPersonDetails(editingPerson);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);

                DialogResult = DialogResult.Cancel;
                Close();
            }
        }


        // Enables only the input group associated with the selected role,
        // preventing users from entering irrelevant role-specific information.
        private void comboBoxRole_SelectedIndexChanged(object sender, EventArgs e)
        {
            groupBoxPerformer.Enabled = comboBoxRole.SelectedIndex == 0;
            groupBoxCrew.Enabled = comboBoxRole.SelectedIndex == 1;
            groupBoxVendor.Enabled = comboBoxRole.SelectedIndex == 2;
        }


        // Handles both add and edit operations.
        // Creates the appropriate Person subclass from the form inputs
        // and sends it to the controller for validation and saving.
        // Keeps the form open if validation or database operations fail.
        private void buttonSave_Click(object sender, EventArgs e)
        {
            try
            {
                // Collect common information and remove surrounding whitespace.
                // Convert the selected gender to its corresponding nullable enum.
                string fullName = textBoxFullName.Text.Trim();
                string telephone = textBoxTelephone.Text.Trim();
                string email = textBoxEmail.Text.Trim();

                GenderEnum? genderId = null;

                if (comboBoxGender.SelectedIndex > 0)
                {
                    genderId = (GenderEnum)(comboBoxGender.SelectedIndex - 1);
                }

                // Use zero for a new record or retain the existing ID when editing.
                int personId = 0;

                if (editingPerson != null)
                {
                    personId = editingPerson.Id;
                }

                Person person;

                // Create the appropriate Person subclass using the selected role.
                // Include the selected genres or categories where required.
                switch (comboBoxRole.SelectedIndex)
                {
                    case 0:
                        var performer = new Performer(
                            personId, fullName, genderId, telephone, email,
                            numericUpDownFee.Value);

                        foreach (Genre genre in checkedListBoxGenres.CheckedItems)
                        {
                            performer.Genres.Add(genre);
                        }

                        person = performer;
                        break;

                    case 1:
                        var crew = new Crew(
                            personId, fullName, genderId, telephone, email,
                            numericUpDownHourlyRate.Value,
                            (EmploymentTypeEnum)(comboBoxEmploymentType.SelectedIndex + 1),
                            (int)numericUpDownWeeklyHours.Value);

                        person = crew;
                        break;

                    case 2:
                        var vendor = new Vendor(
                            personId, fullName, genderId, telephone, email,
                            textBoxVendorName.Text.Trim());

                        foreach (ProductCategory category in checkedListBoxCategories.CheckedItems)
                        {
                            vendor.Categories.Add(category);
                        }

                        person = vendor;
                        break;

                    default:
                        MessageBox.Show("Please select a role.");
                        return;
                }

                // Add a new record or update an existing one based on the form mode.
                if (editingPerson == null)
                {
                    controller.AddPerson(person);

                    MessageBox.Show("Person added successfully!");
                }
                else
                {
                    controller.UpdatePerson(person);

                    MessageBox.Show("Person updated successfully!");
                }

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }


        // Populates the form with the existing person's information.
        // Keeps the original role unchanged during editing.
        // Restores saved genre and category selections by matching their IDs.
        private void LoadPersonDetails(Person person)
        {
            // Restore common information and lock the existing role.
            textBoxFullName.Text = person.FullName;
            textBoxTelephone.Text = person.Telephone;
            textBoxEmail.Text = person.Email;

            if (person.GenderId != null)
            {
                comboBoxGender.SelectedIndex = (int)person.GenderId.Value + 1;
            }
            else
            {
                comboBoxGender.SelectedIndex = 0;
            }

            comboBoxRole.SelectedIndex = (int)person.RoleId - 1;
            comboBoxRole.Enabled = false;

            // Restore the performer fee and selected genres.
            if (person is Performer performer)
            {
                numericUpDownFee.Value = performer.Fee;

                for (int i = 0; i < checkedListBoxGenres.Items.Count; i++)
                {
                    var genre = (Genre)checkedListBoxGenres.Items[i];

                    bool isChecked = performer.Genres.Any(g => g.Id == genre.Id);

                    checkedListBoxGenres.SetItemChecked(i, isChecked);
                }
            }

            // Restore crew payment and employment information.
            else if (person is Crew crew)
            {
                numericUpDownHourlyRate.Value = crew.HourlyRate;

                comboBoxEmploymentType.SelectedIndex = (int)crew.EmploymentTypeId - 1;

                numericUpDownWeeklyHours.Value = crew.WeeklyHours;
            }

            // Restore the vendor name and selected product categories.
            else if (person is Vendor vendor)
            {
                textBoxVendorName.Text = vendor.VendorName;

                for (int i = 0; i < checkedListBoxCategories.Items.Count; i++)
                {
                    var category = (ProductCategory)checkedListBoxCategories.Items[i];

                    bool isChecked = vendor.Categories.Any(c => c.Id == category.Id);

                    checkedListBoxCategories.SetItemChecked(i, isChecked);
                }
            }
        }
    }
}
