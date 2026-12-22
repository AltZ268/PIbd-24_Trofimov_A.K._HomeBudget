namespace HomeBudget.Forms
{
    partial class FormOperationsReport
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
            labelFamilyMembers = new Label();
            comboBoxFamilyMembers = new ComboBox();
            labelStartOfPeriod = new Label();
            labelEndOfPeriod = new Label();
            dateTimePickerFrom = new DateTimePicker();
            dateTimePickerTo = new DateTimePicker();
            buttonCreate = new Button();
            buttonCancel = new Button();
            SuspendLayout();
            // 
            // labelFamilyMembers
            // 
            labelFamilyMembers.AutoSize = true;
            labelFamilyMembers.Location = new Point(34, 28);
            labelFamilyMembers.Name = "labelFamilyMembers";
            labelFamilyMembers.Size = new Size(75, 15);
            labelFamilyMembers.TabIndex = 0;
            labelFamilyMembers.Text = "Член семьи:";
            // 
            // comboBoxFamilyMembers
            // 
            comboBoxFamilyMembers.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxFamilyMembers.FormattingEnabled = true;
            comboBoxFamilyMembers.Location = new Point(151, 25);
            comboBoxFamilyMembers.Name = "comboBoxFamilyMembers";
            comboBoxFamilyMembers.Size = new Size(99, 23);
            comboBoxFamilyMembers.TabIndex = 1;
            // 
            // labelStartOfPeriod
            // 
            labelStartOfPeriod.AutoSize = true;
            labelStartOfPeriod.Location = new Point(34, 73);
            labelStartOfPeriod.Name = "labelStartOfPeriod";
            labelStartOfPeriod.Size = new Size(101, 15);
            labelStartOfPeriod.TabIndex = 2;
            labelStartOfPeriod.Text = "Начало периода:";
            // 
            // labelEndOfPeriod
            // 
            labelEndOfPeriod.AutoSize = true;
            labelEndOfPeriod.Location = new Point(34, 118);
            labelEndOfPeriod.Name = "labelEndOfPeriod";
            labelEndOfPeriod.Size = new Size(93, 15);
            labelEndOfPeriod.TabIndex = 3;
            labelEndOfPeriod.Text = "Конец периода:";
            // 
            // dateTimePickerFrom
            // 
            dateTimePickerFrom.Format = DateTimePickerFormat.Short;
            dateTimePickerFrom.Location = new Point(151, 67);
            dateTimePickerFrom.Name = "dateTimePickerFrom";
            dateTimePickerFrom.Size = new Size(99, 23);
            dateTimePickerFrom.TabIndex = 4;
            // 
            // dateTimePickerTo
            // 
            dateTimePickerTo.Format = DateTimePickerFormat.Short;
            dateTimePickerTo.Location = new Point(151, 112);
            dateTimePickerTo.Name = "dateTimePickerTo";
            dateTimePickerTo.Size = new Size(99, 23);
            dateTimePickerTo.TabIndex = 5;
            // 
            // buttonCreate
            // 
            buttonCreate.Location = new Point(34, 165);
            buttonCreate.Name = "buttonCreate";
            buttonCreate.Size = new Size(103, 23);
            buttonCreate.TabIndex = 6;
            buttonCreate.Text = "Сформировать";
            buttonCreate.UseVisualStyleBackColor = true;
            buttonCreate.Click += buttonCreate_Click;
            // 
            // buttonCancel
            // 
            buttonCancel.Location = new Point(152, 165);
            buttonCancel.Name = "buttonCancel";
            buttonCancel.Size = new Size(103, 23);
            buttonCancel.TabIndex = 7;
            buttonCancel.Text = "Отмена";
            buttonCancel.UseVisualStyleBackColor = true;
            buttonCancel.Click += buttonCancel_Click;
            // 
            // FormOperationsReport
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(284, 211);
            Controls.Add(buttonCancel);
            Controls.Add(buttonCreate);
            Controls.Add(dateTimePickerTo);
            Controls.Add(dateTimePickerFrom);
            Controls.Add(labelEndOfPeriod);
            Controls.Add(labelStartOfPeriod);
            Controls.Add(comboBoxFamilyMembers);
            Controls.Add(labelFamilyMembers);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormOperationsReport";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Доходы/расходы члена семьи";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelFamilyMembers;
        private ComboBox comboBoxFamilyMembers;
        private Label labelStartOfPeriod;
        private Label labelEndOfPeriod;
        private DateTimePicker dateTimePickerFrom;
        private DateTimePicker dateTimePickerTo;
        private Button buttonCreate;
        private Button buttonCancel;
    }
}