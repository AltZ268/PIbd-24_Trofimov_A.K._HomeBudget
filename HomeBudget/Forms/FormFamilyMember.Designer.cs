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
			labelIncomeSources = new Label();
			checkedListBoxIncomeSources = new CheckedListBox();
			buttonSave = new Button();
			buttonCancel = new Button();
			labelPreferences = new Label();
			checkedListBoxPreferences = new CheckedListBox();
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
			// labelIncomeSources
			// 
			labelIncomeSources.AutoSize = true;
			labelIncomeSources.Location = new Point(12, 80);
			labelIncomeSources.Name = "labelIncomeSources";
			labelIncomeSources.Size = new Size(112, 15);
			labelIncomeSources.TabIndex = 2;
			labelIncomeSources.Text = "Источники дохода:";
			// 
			// checkedListBoxIncomeSources
			// 
			checkedListBoxIncomeSources.FormattingEnabled = true;
			checkedListBoxIncomeSources.Location = new Point(140, 80);
			checkedListBoxIncomeSources.Name = "checkedListBoxIncomeSources";
			checkedListBoxIncomeSources.Size = new Size(120, 94);
			checkedListBoxIncomeSources.TabIndex = 3;
			// 
			// buttonSave
			// 
			buttonSave.Location = new Point(40, 326);
			buttonSave.Name = "buttonSave";
			buttonSave.Size = new Size(75, 23);
			buttonSave.TabIndex = 4;
			buttonSave.Text = "Сохранить";
			buttonSave.UseVisualStyleBackColor = true;
			buttonSave.Click += buttonSave_Click;
			// 
			// buttonCancel
			// 
			buttonCancel.Location = new Point(170, 326);
			buttonCancel.Name = "buttonCancel";
			buttonCancel.Size = new Size(75, 23);
			buttonCancel.TabIndex = 5;
			buttonCancel.Text = "Отмена";
			buttonCancel.UseVisualStyleBackColor = true;
			buttonCancel.Click += buttonCancel_Click;
			// 
			// labelPreferences
			// 
			labelPreferences.AutoSize = true;
			labelPreferences.Location = new Point(12, 195);
			labelPreferences.Name = "labelPreferences";
			labelPreferences.Size = new Size(90, 15);
			labelPreferences.TabIndex = 6;
			labelPreferences.Text = "Предпочтения:";
			// 
			// checkedListBoxPreferences
			// 
			checkedListBoxPreferences.FormattingEnabled = true;
			checkedListBoxPreferences.Location = new Point(140, 195);
			checkedListBoxPreferences.Name = "checkedListBoxPreferences";
			checkedListBoxPreferences.Size = new Size(120, 94);
			checkedListBoxPreferences.TabIndex = 7;
			// 
			// FormFamilyMember
			// 
			AutoScaleDimensions = new SizeF(7F, 15F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(284, 361);
			Controls.Add(checkedListBoxPreferences);
			Controls.Add(labelPreferences);
			Controls.Add(buttonCancel);
			Controls.Add(buttonSave);
			Controls.Add(checkedListBoxIncomeSources);
			Controls.Add(labelIncomeSources);
			Controls.Add(textBoxName);
			Controls.Add(labelName);
			Name = "FormFamilyMember";
			Text = "FormFamilyMember";
			ResumeLayout(false);
			PerformLayout();
		}

		#endregion

		private Label labelName;
		private TextBox textBoxName;
		private Label labelIncomeSources;
		private CheckedListBox checkedListBoxIncomeSources;
		private Button buttonSave;
		private Button buttonCancel;
		private Label labelPreferences;
		private CheckedListBox checkedListBoxPreferences;
	}
}