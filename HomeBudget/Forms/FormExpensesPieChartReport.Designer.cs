namespace HomeBudget.Forms
{
    partial class FormExpensesPieChartReport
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
            labelDate = new Label();
            dateTimePicker = new DateTimePicker();
            buttonCreate = new Button();
            buttonCancel = new Button();
            SuspendLayout();
            // 
            // labelDate
            // 
            labelDate.AutoSize = true;
            labelDate.Location = new Point(30, 24);
            labelDate.Name = "labelDate";
            labelDate.Size = new Size(35, 15);
            labelDate.TabIndex = 0;
            labelDate.Text = "Дата:";
            // 
            // dateTimePicker
            // 
            dateTimePicker.Format = DateTimePickerFormat.Short;
            dateTimePicker.Location = new Point(88, 18);
            dateTimePicker.Name = "dateTimePicker";
            dateTimePicker.Size = new Size(95, 23);
            dateTimePicker.TabIndex = 1;
            // 
            // buttonCreate
            // 
            buttonCreate.Location = new Point(30, 59);
            buttonCreate.Name = "buttonCreate";
            buttonCreate.Size = new Size(103, 23);
            buttonCreate.TabIndex = 7;
            buttonCreate.Text = "Сформировать";
            buttonCreate.UseVisualStyleBackColor = true;
            buttonCreate.Click += buttonCreate_Click;
            // 
            // buttonCancel
            // 
            buttonCancel.Location = new Point(153, 59);
            buttonCancel.Name = "buttonCancel";
            buttonCancel.Size = new Size(103, 23);
            buttonCancel.TabIndex = 8;
            buttonCancel.Text = "Отмена";
            buttonCancel.UseVisualStyleBackColor = true;
            buttonCancel.Click += buttonCancel_Click;
            // 
            // FormExpensesPieChartReport
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(284, 111);
            Controls.Add(buttonCancel);
            Controls.Add(buttonCreate);
            Controls.Add(dateTimePicker);
            Controls.Add(labelDate);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormExpensesPieChartReport";
            StartPosition = FormStartPosition.CenterParent;
            Text = "FormExpensesPieChartReport";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelDate;
        private DateTimePicker dateTimePicker;
        private Button buttonCreate;
        private Button buttonCancel;
    }
}