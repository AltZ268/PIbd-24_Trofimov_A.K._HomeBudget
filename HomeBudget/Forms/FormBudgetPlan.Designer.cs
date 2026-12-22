namespace HomeBudget.Forms
{
	partial class FormBudgetPlan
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
			labelRevenues = new Label();
			labelExpences = new Label();
			labelStartingDate = new Label();
			labelEndingDate = new Label();
			labelStatus = new Label();
			numericUpDownRevenues = new NumericUpDown();
			numericUpDownExpences = new NumericUpDown();
			dateTimePickerStart = new DateTimePicker();
			dateTimePickerEnd = new DateTimePicker();
			comboBoxStatus = new ComboBox();
			buttonSave = new Button();
			buttonCancel = new Button();
			((System.ComponentModel.ISupportInitialize)numericUpDownRevenues).BeginInit();
			((System.ComponentModel.ISupportInitialize)numericUpDownExpences).BeginInit();
			SuspendLayout();
			// 
			// labelRevenues
			// 
			labelRevenues.AutoSize = true;
			labelRevenues.Location = new Point(12, 26);
			labelRevenues.Name = "labelRevenues";
			labelRevenues.Size = new Size(106, 15);
			labelRevenues.TabIndex = 0;
			labelRevenues.Text = "План по доходам:";
			// 
			// labelExpences
			// 
			labelExpences.AutoSize = true;
			labelExpences.Location = new Point(12, 71);
			labelExpences.Name = "labelExpences";
			labelExpences.Size = new Size(112, 15);
			labelExpences.TabIndex = 1;
			labelExpences.Text = "План по расходам:";
			// 
			// labelStartingDate
			// 
			labelStartingDate.AutoSize = true;
			labelStartingDate.Location = new Point(12, 117);
			labelStartingDate.Name = "labelStartingDate";
			labelStartingDate.Size = new Size(24, 15);
			labelStartingDate.TabIndex = 2;
			labelStartingDate.Text = "От:";
			// 
			// labelEndingDate
			// 
			labelEndingDate.AutoSize = true;
			labelEndingDate.Location = new Point(12, 163);
			labelEndingDate.Name = "labelEndingDate";
			labelEndingDate.Size = new Size(25, 15);
			labelEndingDate.TabIndex = 3;
			labelEndingDate.Text = "До:";
			// 
			// labelStatus
			// 
			labelStatus.AutoSize = true;
			labelStatus.Location = new Point(12, 208);
			labelStatus.Name = "labelStatus";
			labelStatus.Size = new Size(46, 15);
			labelStatus.TabIndex = 4;
			labelStatus.Text = "Статус:";
			// 
			// numericUpDownRevenues
			// 
			numericUpDownRevenues.Increment = new decimal(new int[] { 1000, 0, 0, 0 });
			numericUpDownRevenues.Location = new Point(176, 24);
			numericUpDownRevenues.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
			numericUpDownRevenues.Name = "numericUpDownRevenues";
			numericUpDownRevenues.Size = new Size(96, 23);
			numericUpDownRevenues.TabIndex = 5;
			// 
			// numericUpDownExpences
			// 
			numericUpDownExpences.Increment = new decimal(new int[] { 1000, 0, 0, 0 });
			numericUpDownExpences.Location = new Point(176, 69);
			numericUpDownExpences.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
			numericUpDownExpences.Name = "numericUpDownExpences";
			numericUpDownExpences.Size = new Size(96, 23);
			numericUpDownExpences.TabIndex = 6;
			// 
			// dateTimePickerStart
			// 
			dateTimePickerStart.Location = new Point(106, 111);
			dateTimePickerStart.Name = "dateTimePickerStart";
			dateTimePickerStart.Size = new Size(166, 23);
			dateTimePickerStart.TabIndex = 7;
			// 
			// dateTimePickerEnd
			// 
			dateTimePickerEnd.Location = new Point(106, 155);
			dateTimePickerEnd.Name = "dateTimePickerEnd";
			dateTimePickerEnd.Size = new Size(166, 23);
			dateTimePickerEnd.TabIndex = 8;
			// 
			// comboBoxStatus
			// 
			comboBoxStatus.FormattingEnabled = true;
			comboBoxStatus.Location = new Point(151, 205);
			comboBoxStatus.Name = "comboBoxStatus";
			comboBoxStatus.Size = new Size(121, 23);
			comboBoxStatus.TabIndex = 9;
			// 
			// buttonSave
			// 
			buttonSave.Location = new Point(41, 265);
			buttonSave.Name = "buttonSave";
			buttonSave.Size = new Size(77, 24);
			buttonSave.TabIndex = 10;
			buttonSave.Text = "Сохранить";
			buttonSave.UseVisualStyleBackColor = true;
			buttonSave.Click += buttonSave_Click;
			// 
			// buttonCancel
			// 
			buttonCancel.Location = new Point(166, 265);
			buttonCancel.Name = "buttonCancel";
			buttonCancel.Size = new Size(77, 24);
			buttonCancel.TabIndex = 11;
			buttonCancel.Text = "Отмена";
			buttonCancel.UseVisualStyleBackColor = true;
			buttonCancel.Click += buttonCancel_Click;
			// 
			// FormBudgetPlan
			// 
			AutoScaleDimensions = new SizeF(7F, 15F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(284, 311);
			Controls.Add(buttonCancel);
			Controls.Add(buttonSave);
			Controls.Add(comboBoxStatus);
			Controls.Add(dateTimePickerEnd);
			Controls.Add(dateTimePickerStart);
			Controls.Add(numericUpDownExpences);
			Controls.Add(numericUpDownRevenues);
			Controls.Add(labelStatus);
			Controls.Add(labelEndingDate);
			Controls.Add(labelStartingDate);
			Controls.Add(labelExpences);
			Controls.Add(labelRevenues);
			Name = "FormBudgetPlan";
			StartPosition = FormStartPosition.CenterParent;
			Text = "План бюджета";
			((System.ComponentModel.ISupportInitialize)numericUpDownRevenues).EndInit();
			((System.ComponentModel.ISupportInitialize)numericUpDownExpences).EndInit();
			ResumeLayout(false);
			PerformLayout();
		}

		#endregion

		private Label labelRevenues;
		private Label labelExpences;
		private Label labelStartingDate;
		private Label labelEndingDate;
		private Label labelStatus;
		private NumericUpDown numericUpDownRevenues;
		private NumericUpDown numericUpDownExpences;
		private DateTimePicker dateTimePickerStart;
		private DateTimePicker dateTimePickerEnd;
		private ComboBox comboBoxStatus;
		private Button buttonSave;
		private Button buttonCancel;
	}
}