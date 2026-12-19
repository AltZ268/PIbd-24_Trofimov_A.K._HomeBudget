namespace HomeBudget.Forms
{
	partial class FormExpenceAndRevenue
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
			labelIncome = new Label();
			numericUpDownIncome = new NumericUpDown();
			labelDescription = new Label();
			textBoxDescription = new TextBox();
			labelFamilyMember = new Label();
			comboBoxFamilyMembers = new ComboBox();
			labelBudgetPlan = new Label();
			comboBoxBudgetPlans = new ComboBox();
			buttonSave = new Button();
			buttonCancel = new Button();
			((System.ComponentModel.ISupportInitialize)numericUpDownIncome).BeginInit();
			SuspendLayout();
			// 
			// labelIncome
			// 
			labelIncome.AutoSize = true;
			labelIncome.Location = new Point(26, 24);
			labelIncome.Name = "labelIncome";
			labelIncome.Size = new Size(48, 15);
			labelIncome.TabIndex = 0;
			labelIncome.Text = "Сумма:";
			// 
			// numericUpDownIncome
			// 
			numericUpDownIncome.Location = new Point(152, 22);
			numericUpDownIncome.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
			numericUpDownIncome.Minimum = new decimal(new int[] { 1000000, 0, 0, int.MinValue });
			numericUpDownIncome.Name = "numericUpDownIncome";
			numericUpDownIncome.Size = new Size(120, 23);
			numericUpDownIncome.TabIndex = 1;
			// 
			// labelDescription
			// 
			labelDescription.AutoSize = true;
			labelDescription.Location = new Point(26, 82);
			labelDescription.Name = "labelDescription";
			labelDescription.Size = new Size(65, 15);
			labelDescription.TabIndex = 2;
			labelDescription.Text = "Описание:";
			// 
			// textBoxDescription
			// 
			textBoxDescription.Location = new Point(152, 74);
			textBoxDescription.Multiline = true;
			textBoxDescription.Name = "textBoxDescription";
			textBoxDescription.Size = new Size(161, 50);
			textBoxDescription.TabIndex = 3;
			// 
			// labelFamilyMember
			// 
			labelFamilyMember.AutoSize = true;
			labelFamilyMember.Location = new Point(26, 133);
			labelFamilyMember.Name = "labelFamilyMember";
			labelFamilyMember.Size = new Size(75, 15);
			labelFamilyMember.TabIndex = 6;
			labelFamilyMember.Text = "Член семьи:";
			// 
			// comboBoxFamilyMembers
			// 
			comboBoxFamilyMembers.FormattingEnabled = true;
			comboBoxFamilyMembers.Location = new Point(152, 130);
			comboBoxFamilyMembers.Name = "comboBoxFamilyMembers";
			comboBoxFamilyMembers.Size = new Size(161, 23);
			comboBoxFamilyMembers.TabIndex = 7;
			// 
			// labelBudgetPlan
			// 
			labelBudgetPlan.AutoSize = true;
			labelBudgetPlan.Location = new Point(26, 185);
			labelBudgetPlan.Name = "labelBudgetPlan";
			labelBudgetPlan.Size = new Size(91, 15);
			labelBudgetPlan.TabIndex = 8;
			labelBudgetPlan.Text = "План бюджета:";
			// 
			// comboBoxBudgetPlans
			// 
			comboBoxBudgetPlans.FormattingEnabled = true;
			comboBoxBudgetPlans.Location = new Point(152, 182);
			comboBoxBudgetPlans.Name = "comboBoxBudgetPlans";
			comboBoxBudgetPlans.Size = new Size(161, 23);
			comboBoxBudgetPlans.TabIndex = 9;
			// 
			// buttonSave
			// 
			buttonSave.Location = new Point(62, 228);
			buttonSave.Name = "buttonSave";
			buttonSave.Size = new Size(75, 23);
			buttonSave.TabIndex = 10;
			buttonSave.Text = "Сохранить";
			buttonSave.UseVisualStyleBackColor = true;
			buttonSave.Click += buttonSave_Click;
			// 
			// buttonCancel
			// 
			buttonCancel.Location = new Point(197, 228);
			buttonCancel.Name = "buttonCancel";
			buttonCancel.Size = new Size(75, 23);
			buttonCancel.TabIndex = 11;
			buttonCancel.Text = "Отмена";
			buttonCancel.UseVisualStyleBackColor = true;
			buttonCancel.Click += buttonCancel_Click;
			// 
			// FormExpenceAndRevenue
			// 
			AutoScaleDimensions = new SizeF(7F, 15F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(334, 261);
			Controls.Add(buttonCancel);
			Controls.Add(buttonSave);
			Controls.Add(comboBoxBudgetPlans);
			Controls.Add(labelBudgetPlan);
			Controls.Add(comboBoxFamilyMembers);
			Controls.Add(labelFamilyMember);
			Controls.Add(textBoxDescription);
			Controls.Add(labelDescription);
			Controls.Add(numericUpDownIncome);
			Controls.Add(labelIncome);
			Name = "FormExpenceAndRevenue";
			StartPosition = FormStartPosition.CenterParent;
			Text = "Доход/расход";
			((System.ComponentModel.ISupportInitialize)numericUpDownIncome).EndInit();
			ResumeLayout(false);
			PerformLayout();
		}

		#endregion

		private Label labelIncome;
		private NumericUpDown numericUpDownIncome;
		private Label labelDescription;
		private TextBox textBoxDescription;
		private Label labelFamilyMember;
		private ComboBox comboBoxFamilyMembers;
		private Label labelBudgetPlan;
		private ComboBox comboBoxBudgetPlans;
		private Button buttonSave;
		private Button buttonCancel;
	}
}