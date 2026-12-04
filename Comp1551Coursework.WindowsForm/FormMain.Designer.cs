namespace Comp1551Coursework.WindowsForm
{
    partial class FormMain
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            labelTitle = new Label();
            labelRole = new Label();
            comboBoxRole = new ComboBox();
            dataGridViewPeople = new DataGridView();
            columnId = new DataGridViewTextBoxColumn();
            columnFullName = new DataGridViewTextBoxColumn();
            columnGender = new DataGridViewTextBoxColumn();
            columnTelephone = new DataGridViewTextBoxColumn();
            columnEmail = new DataGridViewTextBoxColumn();
            columnRole = new DataGridViewTextBoxColumn();
            labelRoleDetails = new Label();
            textBoxRoleDetails = new TextBox();
            buttonAddPerson = new Button();
            buttonEditPerson = new Button();
            buttonDeletePerson = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridViewPeople).BeginInit();
            SuspendLayout();
            // 
            // labelTitle
            // 
            labelTitle.AutoSize = true;
            labelTitle.Font = new Font("Segoe UI Semibold", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelTitle.Location = new Point(460, 25);
            labelTitle.Name = "labelTitle";
            labelTitle.Size = new Size(291, 38);
            labelTitle.TabIndex = 0;
            labelTitle.Text = "Music Festival System";
            // 
            // labelRole
            // 
            labelRole.AutoSize = true;
            labelRole.Location = new Point(12, 76);
            labelRole.Name = "labelRole";
            labelRole.Size = new Size(112, 23);
            labelRole.TabIndex = 1;
            labelRole.Text = "Filter by Role:";
            // 
            // comboBoxRole
            // 
            comboBoxRole.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxRole.FormattingEnabled = true;
            comboBoxRole.Items.AddRange(new object[] { "Roles", "Performer", "Crew", "Vendor" });
            comboBoxRole.Location = new Point(130, 73);
            comboBoxRole.Name = "comboBoxRole";
            comboBoxRole.Size = new Size(151, 31);
            comboBoxRole.TabIndex = 2;
            comboBoxRole.SelectionChangeCommitted += comboBoxRole_SelectionChangeCommitted;
            // 
            // dataGridViewPeople
            // 
            dataGridViewPeople.AllowUserToAddRows = false;
            dataGridViewPeople.AllowUserToDeleteRows = false;
            dataGridViewPeople.AllowUserToResizeColumns = false;
            dataGridViewPeople.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridViewPeople.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewPeople.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewPeople.Columns.AddRange(new DataGridViewColumn[] { columnId, columnFullName, columnGender, columnTelephone, columnEmail, columnRole });
            dataGridViewPeople.Location = new Point(12, 125);
            dataGridViewPeople.MultiSelect = false;
            dataGridViewPeople.Name = "dataGridViewPeople";
            dataGridViewPeople.ReadOnly = true;
            dataGridViewPeople.RowHeadersVisible = false;
            dataGridViewPeople.RowHeadersWidth = 51;
            dataGridViewPeople.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewPeople.Size = new Size(1193, 257);
            dataGridViewPeople.TabIndex = 3;
            dataGridViewPeople.CurrentCellChanged += dataGridViewPeople_CurrentCellChanged;
            // 
            // columnId
            // 
            columnId.DataPropertyName = "Id";
            columnId.FillWeight = 40F;
            columnId.HeaderText = "ID";
            columnId.MinimumWidth = 6;
            columnId.Name = "columnId";
            columnId.ReadOnly = true;
            // 
            // columnFullName
            // 
            columnFullName.DataPropertyName = "FullName";
            columnFullName.FillWeight = 130F;
            columnFullName.HeaderText = "Full Name";
            columnFullName.MinimumWidth = 6;
            columnFullName.Name = "columnFullName";
            columnFullName.ReadOnly = true;
            // 
            // columnGender
            // 
            columnGender.DataPropertyName = "GenderId";
            columnGender.FillWeight = 70F;
            columnGender.HeaderText = "Gender";
            columnGender.MinimumWidth = 6;
            columnGender.Name = "columnGender";
            columnGender.ReadOnly = true;
            // 
            // columnTelephone
            // 
            columnTelephone.DataPropertyName = "Telephone";
            columnTelephone.HeaderText = "Telephone";
            columnTelephone.MinimumWidth = 6;
            columnTelephone.Name = "columnTelephone";
            columnTelephone.ReadOnly = true;
            // 
            // columnEmail
            // 
            columnEmail.DataPropertyName = "Email";
            columnEmail.FillWeight = 180F;
            columnEmail.HeaderText = "Email";
            columnEmail.MinimumWidth = 6;
            columnEmail.Name = "columnEmail";
            columnEmail.ReadOnly = true;
            // 
            // columnRole
            // 
            columnRole.DataPropertyName = "RoleId";
            columnRole.FillWeight = 90F;
            columnRole.HeaderText = "Role";
            columnRole.MinimumWidth = 6;
            columnRole.Name = "columnRole";
            columnRole.ReadOnly = true;
            // 
            // labelRoleDetails
            // 
            labelRoleDetails.AutoSize = true;
            labelRoleDetails.Location = new Point(12, 406);
            labelRoleDetails.Name = "labelRoleDetails";
            labelRoleDetails.Size = new Size(99, 23);
            labelRoleDetails.TabIndex = 4;
            labelRoleDetails.Text = "Role Details";
            // 
            // textBoxRoleDetails
            // 
            textBoxRoleDetails.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            textBoxRoleDetails.Location = new Point(12, 432);
            textBoxRoleDetails.Multiline = true;
            textBoxRoleDetails.Name = "textBoxRoleDetails";
            textBoxRoleDetails.ReadOnly = true;
            textBoxRoleDetails.ScrollBars = ScrollBars.Vertical;
            textBoxRoleDetails.Size = new Size(719, 85);
            textBoxRoleDetails.TabIndex = 5;
            // 
            // buttonAddPerson
            // 
            buttonAddPerson.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            buttonAddPerson.Location = new Point(737, 432);
            buttonAddPerson.Name = "buttonAddPerson";
            buttonAddPerson.Size = new Size(152, 47);
            buttonAddPerson.TabIndex = 6;
            buttonAddPerson.Text = "Add Person";
            buttonAddPerson.UseVisualStyleBackColor = true;
            buttonAddPerson.Click += buttonAddPerson_Click;
            // 
            // buttonEditPerson
            // 
            buttonEditPerson.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            buttonEditPerson.Location = new Point(895, 432);
            buttonEditPerson.Name = "buttonEditPerson";
            buttonEditPerson.Size = new Size(152, 47);
            buttonEditPerson.TabIndex = 7;
            buttonEditPerson.Text = "Edit Person";
            buttonEditPerson.UseVisualStyleBackColor = true;
            buttonEditPerson.Click += buttonEditPerson_Click;
            // 
            // buttonDeletePerson
            // 
            buttonDeletePerson.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            buttonDeletePerson.Location = new Point(1053, 432);
            buttonDeletePerson.Name = "buttonDeletePerson";
            buttonDeletePerson.Size = new Size(152, 47);
            buttonDeletePerson.TabIndex = 8;
            buttonDeletePerson.Text = "Delete Person";
            buttonDeletePerson.UseVisualStyleBackColor = true;
            buttonDeletePerson.Click += buttonDeletePerson_Click;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(9F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1217, 636);
            Controls.Add(buttonDeletePerson);
            Controls.Add(buttonEditPerson);
            Controls.Add(buttonAddPerson);
            Controls.Add(textBoxRoleDetails);
            Controls.Add(labelRoleDetails);
            Controls.Add(dataGridViewPeople);
            Controls.Add(comboBoxRole);
            Controls.Add(labelRole);
            Controls.Add(labelTitle);
            Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Music Festival System";
            Load += FormMain_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridViewPeople).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelTitle;
        private Label labelRole;
        private ComboBox comboBoxRole;
        private DataGridView dataGridViewPeople;
        private Label labelRoleDetails;
        private TextBox textBoxRoleDetails;
        private DataGridViewTextBoxColumn columnId;
        private DataGridViewTextBoxColumn columnFullName;
        private DataGridViewTextBoxColumn columnGender;
        private DataGridViewTextBoxColumn columnTelephone;
        private DataGridViewTextBoxColumn columnEmail;
        private DataGridViewTextBoxColumn columnRole;
        private Button buttonAddPerson;
        private Button buttonEditPerson;
        private Button buttonDeletePerson;
    }
}