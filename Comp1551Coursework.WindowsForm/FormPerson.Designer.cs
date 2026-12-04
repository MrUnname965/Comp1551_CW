namespace Comp1551Coursework.WindowsForm
{
    partial class FormPerson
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
            labelSubTitle = new Label();
            labelFullName = new Label();
            textBoxFullName = new TextBox();
            textBoxTelephone = new TextBox();
            labelTelephone = new Label();
            textBoxEmail = new TextBox();
            labelEmail = new Label();
            comboBoxGender = new ComboBox();
            labelGender = new Label();
            labelRolePerson = new Label();
            comboBoxRole = new ComboBox();
            groupBoxPerformer = new GroupBox();
            checkedListBoxGenres = new CheckedListBox();
            labelGenres = new Label();
            labelFee = new Label();
            numericUpDownFee = new NumericUpDown();
            groupBoxCrew = new GroupBox();
            labelWeeklyHours = new Label();
            numericUpDownWeeklyHours = new NumericUpDown();
            comboBoxEmploymentType = new ComboBox();
            labelEmploymentType = new Label();
            labelHourlyRate = new Label();
            numericUpDownHourlyRate = new NumericUpDown();
            groupBoxVendor = new GroupBox();
            textBoxVendorName = new TextBox();
            checkedListBoxCategories = new CheckedListBox();
            labelCategories = new Label();
            labelVendorName = new Label();
            buttonSave = new Button();
            buttonCancel = new Button();
            groupBoxPerformer.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDownFee).BeginInit();
            groupBoxCrew.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDownWeeklyHours).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownHourlyRate).BeginInit();
            groupBoxVendor.SuspendLayout();
            SuspendLayout();
            // 
            // labelTitle
            // 
            labelTitle.AutoSize = true;
            labelTitle.Font = new Font("Segoe UI Semibold", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelTitle.Location = new Point(484, 20);
            labelTitle.Name = "labelTitle";
            labelTitle.Size = new Size(228, 38);
            labelTitle.TabIndex = 0;
            labelTitle.Text = "Add New Person";
            // 
            // labelSubTitle
            // 
            labelSubTitle.AutoSize = true;
            labelSubTitle.Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold);
            labelSubTitle.Location = new Point(202, 61);
            labelSubTitle.Name = "labelSubTitle";
            labelSubTitle.Size = new Size(235, 32);
            labelSubTitle.TabIndex = 2;
            labelSubTitle.Text = "General Information";
            // 
            // labelFullName
            // 
            labelFullName.AutoSize = true;
            labelFullName.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelFullName.Location = new Point(205, 96);
            labelFullName.Name = "labelFullName";
            labelFullName.Size = new Size(91, 25);
            labelFullName.TabIndex = 3;
            labelFullName.Text = "Full Name";
            // 
            // textBoxFullName
            // 
            textBoxFullName.Location = new Point(315, 96);
            textBoxFullName.MaxLength = 100;
            textBoxFullName.Name = "textBoxFullName";
            textBoxFullName.Size = new Size(575, 27);
            textBoxFullName.TabIndex = 4;
            // 
            // textBoxTelephone
            // 
            textBoxTelephone.Location = new Point(315, 129);
            textBoxTelephone.MaxLength = 20;
            textBoxTelephone.Name = "textBoxTelephone";
            textBoxTelephone.Size = new Size(575, 27);
            textBoxTelephone.TabIndex = 6;
            // 
            // labelTelephone
            // 
            labelTelephone.AutoSize = true;
            labelTelephone.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelTelephone.Location = new Point(205, 129);
            labelTelephone.Name = "labelTelephone";
            labelTelephone.Size = new Size(92, 25);
            labelTelephone.TabIndex = 5;
            labelTelephone.Text = "Telephone";
            // 
            // textBoxEmail
            // 
            textBoxEmail.Location = new Point(315, 162);
            textBoxEmail.MaxLength = 254;
            textBoxEmail.Name = "textBoxEmail";
            textBoxEmail.Size = new Size(575, 27);
            textBoxEmail.TabIndex = 8;
            // 
            // labelEmail
            // 
            labelEmail.AutoSize = true;
            labelEmail.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelEmail.Location = new Point(205, 162);
            labelEmail.Name = "labelEmail";
            labelEmail.Size = new Size(54, 25);
            labelEmail.TabIndex = 7;
            labelEmail.Text = "Email";
            // 
            // comboBoxGender
            // 
            comboBoxGender.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxGender.FormattingEnabled = true;
            comboBoxGender.Items.AddRange(new object[] { "Not specified", "Male", "Female", "Other" });
            comboBoxGender.Location = new Point(315, 195);
            comboBoxGender.Name = "comboBoxGender";
            comboBoxGender.Size = new Size(162, 28);
            comboBoxGender.TabIndex = 9;
            // 
            // labelGender
            // 
            labelGender.AutoSize = true;
            labelGender.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelGender.Location = new Point(202, 194);
            labelGender.Name = "labelGender";
            labelGender.Size = new Size(69, 25);
            labelGender.TabIndex = 10;
            labelGender.Text = "Gender";
            // 
            // labelRolePerson
            // 
            labelRolePerson.AutoSize = true;
            labelRolePerson.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelRolePerson.Location = new Point(610, 195);
            labelRolePerson.Name = "labelRolePerson";
            labelRolePerson.Size = new Size(46, 25);
            labelRolePerson.TabIndex = 12;
            labelRolePerson.Text = "Role";
            // 
            // comboBoxRole
            // 
            comboBoxRole.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxRole.FormattingEnabled = true;
            comboBoxRole.Items.AddRange(new object[] { "Performer", "Crew", "Vendor" });
            comboBoxRole.Location = new Point(684, 195);
            comboBoxRole.Name = "comboBoxRole";
            comboBoxRole.Size = new Size(206, 28);
            comboBoxRole.TabIndex = 11;
            comboBoxRole.SelectedIndexChanged += comboBoxRole_SelectedIndexChanged;
            // 
            // groupBoxPerformer
            // 
            groupBoxPerformer.Controls.Add(checkedListBoxGenres);
            groupBoxPerformer.Controls.Add(labelGenres);
            groupBoxPerformer.Controls.Add(labelFee);
            groupBoxPerformer.Controls.Add(numericUpDownFee);
            groupBoxPerformer.Location = new Point(152, 242);
            groupBoxPerformer.Name = "groupBoxPerformer";
            groupBoxPerformer.Size = new Size(250, 261);
            groupBoxPerformer.TabIndex = 13;
            groupBoxPerformer.TabStop = false;
            groupBoxPerformer.Text = "Performer";
            // 
            // checkedListBoxGenres
            // 
            checkedListBoxGenres.CheckOnClick = true;
            checkedListBoxGenres.FormattingEnabled = true;
            checkedListBoxGenres.Location = new Point(6, 111);
            checkedListBoxGenres.Name = "checkedListBoxGenres";
            checkedListBoxGenres.Size = new Size(238, 114);
            checkedListBoxGenres.TabIndex = 16;
            // 
            // labelGenres
            // 
            labelGenres.AutoSize = true;
            labelGenres.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelGenres.Location = new Point(0, 83);
            labelGenres.Name = "labelGenres";
            labelGenres.Size = new Size(142, 25);
            labelGenres.TabIndex = 15;
            labelGenres.Text = "Genres (Select 2)";
            // 
            // labelFee
            // 
            labelFee.AutoSize = true;
            labelFee.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelFee.Location = new Point(6, 25);
            labelFee.Name = "labelFee";
            labelFee.Size = new Size(39, 25);
            labelFee.TabIndex = 14;
            labelFee.Text = "Fee";
            // 
            // numericUpDownFee
            // 
            numericUpDownFee.DecimalPlaces = 2;
            numericUpDownFee.Increment = new decimal(new int[] { 1, 0, 0, 131072 });
            numericUpDownFee.Location = new Point(6, 53);
            numericUpDownFee.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            numericUpDownFee.Name = "numericUpDownFee";
            numericUpDownFee.Size = new Size(238, 27);
            numericUpDownFee.TabIndex = 0;
            numericUpDownFee.ThousandsSeparator = true;
            // 
            // groupBoxCrew
            // 
            groupBoxCrew.Controls.Add(labelWeeklyHours);
            groupBoxCrew.Controls.Add(numericUpDownWeeklyHours);
            groupBoxCrew.Controls.Add(comboBoxEmploymentType);
            groupBoxCrew.Controls.Add(labelEmploymentType);
            groupBoxCrew.Controls.Add(labelHourlyRate);
            groupBoxCrew.Controls.Add(numericUpDownHourlyRate);
            groupBoxCrew.Location = new Point(462, 242);
            groupBoxCrew.Name = "groupBoxCrew";
            groupBoxCrew.Size = new Size(250, 261);
            groupBoxCrew.TabIndex = 17;
            groupBoxCrew.TabStop = false;
            groupBoxCrew.Text = "Crew";
            // 
            // labelWeeklyHours
            // 
            labelWeeklyHours.AutoSize = true;
            labelWeeklyHours.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelWeeklyHours.Location = new Point(6, 154);
            labelWeeklyHours.Name = "labelWeeklyHours";
            labelWeeklyHours.Size = new Size(121, 25);
            labelWeeklyHours.TabIndex = 21;
            labelWeeklyHours.Text = "Weekly Hours";
            // 
            // numericUpDownWeeklyHours
            // 
            numericUpDownWeeklyHours.Location = new Point(6, 182);
            numericUpDownWeeklyHours.Maximum = new decimal(new int[] { 40, 0, 0, 0 });
            numericUpDownWeeklyHours.Name = "numericUpDownWeeklyHours";
            numericUpDownWeeklyHours.Size = new Size(238, 27);
            numericUpDownWeeklyHours.TabIndex = 20;
            // 
            // comboBoxEmploymentType
            // 
            comboBoxEmploymentType.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxEmploymentType.FormattingEnabled = true;
            comboBoxEmploymentType.Items.AddRange(new object[] { "FullTime", "PartTime" });
            comboBoxEmploymentType.Location = new Point(6, 111);
            comboBoxEmploymentType.Name = "comboBoxEmploymentType";
            comboBoxEmploymentType.Size = new Size(238, 28);
            comboBoxEmploymentType.TabIndex = 19;
            // 
            // labelEmploymentType
            // 
            labelEmploymentType.AutoSize = true;
            labelEmploymentType.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelEmploymentType.Location = new Point(0, 83);
            labelEmploymentType.Name = "labelEmploymentType";
            labelEmploymentType.Size = new Size(155, 25);
            labelEmploymentType.TabIndex = 15;
            labelEmploymentType.Text = "Employment Type";
            // 
            // labelHourlyRate
            // 
            labelHourlyRate.AutoSize = true;
            labelHourlyRate.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelHourlyRate.Location = new Point(6, 25);
            labelHourlyRate.Name = "labelHourlyRate";
            labelHourlyRate.Size = new Size(105, 25);
            labelHourlyRate.TabIndex = 14;
            labelHourlyRate.Text = "Hourly Rate";
            // 
            // numericUpDownHourlyRate
            // 
            numericUpDownHourlyRate.DecimalPlaces = 2;
            numericUpDownHourlyRate.Increment = new decimal(new int[] { 1, 0, 0, 131072 });
            numericUpDownHourlyRate.Location = new Point(6, 53);
            numericUpDownHourlyRate.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            numericUpDownHourlyRate.Name = "numericUpDownHourlyRate";
            numericUpDownHourlyRate.Size = new Size(238, 27);
            numericUpDownHourlyRate.TabIndex = 0;
            numericUpDownHourlyRate.ThousandsSeparator = true;
            // 
            // groupBoxVendor
            // 
            groupBoxVendor.Controls.Add(textBoxVendorName);
            groupBoxVendor.Controls.Add(checkedListBoxCategories);
            groupBoxVendor.Controls.Add(labelCategories);
            groupBoxVendor.Controls.Add(labelVendorName);
            groupBoxVendor.Location = new Point(777, 242);
            groupBoxVendor.Name = "groupBoxVendor";
            groupBoxVendor.Size = new Size(250, 261);
            groupBoxVendor.TabIndex = 18;
            groupBoxVendor.TabStop = false;
            groupBoxVendor.Text = "Vendor";
            // 
            // textBoxVendorName
            // 
            textBoxVendorName.Location = new Point(6, 53);
            textBoxVendorName.MaxLength = 150;
            textBoxVendorName.Name = "textBoxVendorName";
            textBoxVendorName.Size = new Size(238, 27);
            textBoxVendorName.TabIndex = 17;
            // 
            // checkedListBoxCategories
            // 
            checkedListBoxCategories.CheckOnClick = true;
            checkedListBoxCategories.FormattingEnabled = true;
            checkedListBoxCategories.Location = new Point(6, 111);
            checkedListBoxCategories.Name = "checkedListBoxCategories";
            checkedListBoxCategories.Size = new Size(238, 114);
            checkedListBoxCategories.TabIndex = 16;
            // 
            // labelCategories
            // 
            labelCategories.AutoSize = true;
            labelCategories.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelCategories.Location = new Point(0, 83);
            labelCategories.Name = "labelCategories";
            labelCategories.Size = new Size(172, 25);
            labelCategories.TabIndex = 15;
            labelCategories.Text = "Categories (Select 3)";
            // 
            // labelVendorName
            // 
            labelVendorName.AutoSize = true;
            labelVendorName.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelVendorName.Location = new Point(6, 25);
            labelVendorName.Name = "labelVendorName";
            labelVendorName.Size = new Size(121, 25);
            labelVendorName.TabIndex = 14;
            labelVendorName.Text = "Vendor Name";
            // 
            // buttonSave
            // 
            buttonSave.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            buttonSave.Location = new Point(684, 522);
            buttonSave.Name = "buttonSave";
            buttonSave.Size = new Size(94, 41);
            buttonSave.TabIndex = 18;
            buttonSave.Text = "Save";
            buttonSave.UseVisualStyleBackColor = true;
            buttonSave.Click += buttonSave_Click;
            // 
            // buttonCancel
            // 
            buttonCancel.DialogResult = DialogResult.Cancel;
            buttonCancel.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            buttonCancel.Location = new Point(796, 522);
            buttonCancel.Name = "buttonCancel";
            buttonCancel.Size = new Size(94, 41);
            buttonCancel.TabIndex = 19;
            buttonCancel.Text = "Cancel";
            buttonCancel.UseVisualStyleBackColor = true;
            // 
            // FormPerson
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1217, 636);
            Controls.Add(buttonCancel);
            Controls.Add(buttonSave);
            Controls.Add(groupBoxVendor);
            Controls.Add(groupBoxCrew);
            Controls.Add(groupBoxPerformer);
            Controls.Add(labelRolePerson);
            Controls.Add(comboBoxRole);
            Controls.Add(labelGender);
            Controls.Add(comboBoxGender);
            Controls.Add(textBoxEmail);
            Controls.Add(labelEmail);
            Controls.Add(textBoxTelephone);
            Controls.Add(labelTelephone);
            Controls.Add(textBoxFullName);
            Controls.Add(labelFullName);
            Controls.Add(labelSubTitle);
            Controls.Add(labelTitle);
            Name = "FormPerson";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Person Form";
            Load += FormPerson_Load;
            groupBoxPerformer.ResumeLayout(false);
            groupBoxPerformer.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDownFee).EndInit();
            groupBoxCrew.ResumeLayout(false);
            groupBoxCrew.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDownWeeklyHours).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownHourlyRate).EndInit();
            groupBoxVendor.ResumeLayout(false);
            groupBoxVendor.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelTitle;
        private Label labelSubTitle;
        private Label labelFullName;
        private TextBox textBoxFullName;
        private TextBox textBoxTelephone;
        private Label labelTelephone;
        private TextBox textBoxEmail;
        private Label labelEmail;
        private ComboBox comboBoxGender;
        private Label labelGender;
        private Label labelRolePerson;
        private ComboBox comboBoxRole;
        private GroupBox groupBoxPerformer;
        private NumericUpDown numericUpDownFee;
        private GroupBox groupBoxCrew;
        private CheckedListBox checkedListBox1;
        private Label labelEmploymentType;
        private Label labelHourlyRate;
        private NumericUpDown numericUpDownHourlyRate;
        private CheckedListBox checkedListBoxGenres;
        private Label labelGenres;
        private Label labelFee;
        private GroupBox groupBoxVendor;
        private CheckedListBox checkedListBoxCategories;
        private Label labelCategories;
        private Label labelVendorName;
        private Label labelWeeklyHours;
        private NumericUpDown numericUpDownWeeklyHours;
        private ComboBox comboBoxEmploymentType;
        private TextBox textBoxVendorName;
        private Button buttonSave;
        private Button buttonCancel;
    }
}