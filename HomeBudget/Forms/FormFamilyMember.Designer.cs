namespace HomeBudget.Forms
{
	partial class FormFamilyMember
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
            labelName = new Label();
            textBoxName = new TextBox();
            labelPreferences = new Label();
            checkedListBoxPreferences = new CheckedListBox();
            buttonSave = new Button();
            buttonCancel = new Button();
            groupBox = new GroupBox();
            dataGridViewIncomeSources = new DataGridView();
            ColumnIncomeSource = new DataGridViewComboBoxColumn();
            groupBox.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewIncomeSources).BeginInit();
            SuspendLayout();
            // 
            // labelName
            // 
            labelName.AutoSize = true;
            labelName.Location = new Point(12, 34);
            labelName.Name = "labelName";
            labelName.Size = new Size(34, 15);
            labelName.TabIndex = 0;
            labelName.Text = "Имя:";
            // 
            // textBoxName
            // 
            textBoxName.Location = new Point(64, 31);
            textBoxName.Name = "textBoxName";
            textBoxName.Size = new Size(196, 23);
            textBoxName.TabIndex = 1;
            // 
            // labelPreferences
            // 
            labelPreferences.AutoSize = true;
            labelPreferences.Location = new Point(12, 80);
            labelPreferences.Name = "labelPreferences";
            labelPreferences.Size = new Size(90, 15);
            labelPreferences.TabIndex = 2;
            labelPreferences.Text = "Предпочтения:";
            // 
            // checkedListBoxPreferences
            // 
            checkedListBoxPreferences.FormattingEnabled = true;
            checkedListBoxPreferences.Location = new Point(122, 80);
            checkedListBoxPreferences.Name = "checkedListBoxPreferences";
            checkedListBoxPreferences.Size = new Size(138, 94);
            checkedListBoxPreferences.TabIndex = 3;
            // 
            // buttonSave
            // 
            buttonSave.Location = new Point(185, 276);
            buttonSave.Name = "buttonSave";
            buttonSave.Size = new Size(75, 23);
            buttonSave.TabIndex = 4;
            buttonSave.Text = "Сохранить";
            buttonSave.UseVisualStyleBackColor = true;
            buttonSave.Click += buttonSave_Click;
            // 
            // buttonCancel
            // 
            buttonCancel.Location = new Point(324, 276);
            buttonCancel.Name = "buttonCancel";
            buttonCancel.Size = new Size(75, 23);
            buttonCancel.TabIndex = 5;
            buttonCancel.Text = "Отмена";
            buttonCancel.UseVisualStyleBackColor = true;
            buttonCancel.Click += buttonCancel_Click;
            // 
            // groupBox
            // 
            groupBox.Controls.Add(dataGridViewIncomeSources);
            groupBox.Location = new Point(321, 31);
            groupBox.Name = "groupBox";
            groupBox.Size = new Size(200, 215);
            groupBox.TabIndex = 6;
            groupBox.TabStop = false;
            groupBox.Text = "Источники дохода";
            // 
            // dataGridViewIncomeSources
            // 
            dataGridViewIncomeSources.AllowUserToResizeColumns = false;
            dataGridViewIncomeSources.AllowUserToResizeRows = false;
            dataGridViewIncomeSources.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewIncomeSources.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewIncomeSources.Columns.AddRange(new DataGridViewColumn[] { ColumnIncomeSource });
            dataGridViewIncomeSources.Dock = DockStyle.Fill;
            dataGridViewIncomeSources.Location = new Point(3, 19);
            dataGridViewIncomeSources.MultiSelect = false;
            dataGridViewIncomeSources.Name = "dataGridViewIncomeSources";
            dataGridViewIncomeSources.RowHeadersVisible = false;
            dataGridViewIncomeSources.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewIncomeSources.Size = new Size(194, 193);
            dataGridViewIncomeSources.TabIndex = 0;
            // 
            // ColumnIncomeSource
            // 
            ColumnIncomeSource.HeaderText = "Источник дохода";
            ColumnIncomeSource.Name = "ColumnIncomeSource";
            ColumnIncomeSource.Resizable = DataGridViewTriState.True;
            ColumnIncomeSource.SortMode = DataGridViewColumnSortMode.Automatic;
            // 
            // FormFamilyMember
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(559, 319);
            Controls.Add(groupBox);
            Controls.Add(buttonCancel);
            Controls.Add(buttonSave);
            Controls.Add(checkedListBoxPreferences);
            Controls.Add(labelPreferences);
            Controls.Add(textBoxName);
            Controls.Add(labelName);
            Name = "FormFamilyMember";
            Text = "FormFamilyMember";
            groupBox.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewIncomeSources).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelName;
		private TextBox textBoxName;
		private Label labelPreferences;
		private CheckedListBox checkedListBoxPreferences;
		private Button buttonSave;
		private Button buttonCancel;
        private GroupBox groupBox;
        private DataGridView dataGridViewIncomeSources;
        private DataGridViewComboBoxColumn ColumnIncomeSource;
    }
}