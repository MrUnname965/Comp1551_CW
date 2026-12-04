using Comp1551Coursework.BusinessLogic.Controllers;
using Comp1551Coursework.Common.Enums;
using Comp1551Coursework.Data.Entities;

namespace Comp1551Coursework.WindowsForm
{
    // Main interface of the system.
    // Allows users to view, filter, add, edit and delete records.
    // All data operations are requested through the controller.
    public partial class FormMain : Form
    {
        private PersonController controller = new PersonController();

        public FormMain()
        {
            InitializeComponent();
        }


        // Loads records according to the current role filter
        // and binds them to the DataGridView.
        // Also refreshes the displayed role details after loading.
        private void LoadPeople()
        {
            try
            {
                PersonRoleEnum? role = null;

                if (comboBoxRole.SelectedIndex > 0)
                {
                    role = (PersonRoleEnum)comboBoxRole.SelectedIndex;
                }

                dataGridViewPeople.DataSource = controller.GetPeople(role);

                DisplayRoleDetails();
            }
            catch (Exception ex)
            {
                dataGridViewPeople.DataSource = null;
                textBoxRoleDetails.Clear();

                MessageBox.Show(ex.Message);
            }
        }


        // Displays the role-specific information of the selected person.
        // Uses polymorphism through GetRoleDetails() to display the correct
        // information for a Performer, Crew or Vendor.
        private void DisplayRoleDetails()
        {
            textBoxRoleDetails.Clear();
            var person = GetSelectedPerson();

            if (person != null)
            {
                textBoxRoleDetails.Text = person.GetRoleDetails().Replace("\n", Environment.NewLine);
            }
        }


        // Initialize the grid and load all records when the form opens.
        private void FormMain_Load(object sender, EventArgs e)
        {
            dataGridViewPeople.AutoGenerateColumns = false;
            comboBoxRole.SelectedIndex = 0;

            LoadPeople();
        }


        // Refresh the records when the user changes the role filter.
        private void comboBoxRole_SelectionChangeCommitted(object sender, EventArgs e)
        {
            LoadPeople();
        }


        // Update the displayed details when the grid selection changes.
        private void dataGridViewPeople_CurrentCellChanged(object sender, EventArgs e)
        {
            DisplayRoleDetails();
        }


        // Opens FormPerson in add mode.
        // Resets the role filter and refreshes the grid after a successful save.
        private void buttonAddPerson_Click(object sender, EventArgs e)
        {
            using var formPerson = new FormPerson();

            if (formPerson.ShowDialog(this) == DialogResult.OK)
            {
                comboBoxRole.SelectedIndex = 0;

                LoadPeople();
            }
        }


        // Opens FormPerson in edit mode using the selected record.
        // Reuses the existing Person object from the grid
        // and refreshes the records after a successful update.
        private void buttonEditPerson_Click(object sender, EventArgs e)
        {
            var person = GetSelectedPerson();

            if (person == null)
            {
                MessageBox.Show("Please select a valid person.");
                return;
            }

            using var formPerson = new FormPerson(person);

            if (formPerson.ShowDialog(this) == DialogResult.OK)
            {
                LoadPeople();
            }
        }


        // Requests confirmation before permanently deleting a selected person.
        // Refreshes the grid after deletion and handles database errors.
        private void buttonDeletePerson_Click(object sender, EventArgs e)
        {
            var person = GetSelectedPerson();

            if (person == null)
            {
                MessageBox.Show("Please select a valid person.");
                return;
            }

            // Show the selected person's name and ID for confirmation.
            // No is the default option to prevent accidental deletion.
            var result = MessageBox.Show(
                $"Are you sure you want to delete this record? {person.FullName} (ID: {person.Id})?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2);

            if (result == DialogResult.Yes)
            {
                try
                {
                    controller.DeletePerson(person.Id);
                    MessageBox.Show("Person deleted successfully!");

                    LoadPeople();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);

                    LoadPeople();
                }
            }
        }


        // Returns the Person object bound to the current grid row.
        // Shared by the display, edit and delete operations.
        // Returns null when no valid record is selected.
        private Person? GetSelectedPerson()
        {
            if (dataGridViewPeople.CurrentRow == null)
            {
                return null;
            }

            return dataGridViewPeople.CurrentRow.DataBoundItem as Person;
        }
    }
}
