namespace HomeBudget.Forms
{
    partial class FormReferenceBookReport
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
            checkBoxFamilyMembers = new CheckBox();
            checkBoxIncomeSources = new CheckBox();
            buttonCreate = new Button();
            buttonCancel = new Button();
            SuspendLayout();
            // 
            // checkBoxFamilyMembers
            // 
            checkBoxFamilyMembers.AutoSize = true;
            checkBoxFamilyMembers.Checked = true;
            checkBoxFamilyMembers.CheckState = CheckState.Checked;
            checkBoxFamilyMembers.Location = new Point(29, 29);
            checkBoxFamilyMembers.Name = "checkBoxFamilyMembers";
            checkBoxFamilyMembers.Size = new Size(100, 19);
            checkBoxFamilyMembers.TabIndex = 0;
            checkBoxFamilyMembers.Text = "Члены семьи";
            checkBoxFamilyMembers.UseVisualStyleBackColor = true;
            // 
            // checkBoxIncomeSources
            // 
            checkBoxIncomeSources.AutoSize = true;
            checkBoxIncomeSources.Checked = true;
            checkBoxIncomeSources.CheckState = CheckState.Checked;
            checkBoxIncomeSources.Location = new Point(29, 68);
            checkBoxIncomeSources.Name = "checkBoxIncomeSources";
            checkBoxIncomeSources.Size = new Size(128, 19);
            checkBoxIncomeSources.TabIndex = 1;
            checkBoxIncomeSources.Text = "Источники дохода";
            checkBoxIncomeSources.UseVisualStyleBackColor = true;
            // 
            // buttonCreate
            // 
            buttonCreate.Location = new Point(201, 25);
            buttonCreate.Name = "buttonCreate";
            buttonCreate.Size = new Size(103, 23);
            buttonCreate.TabIndex = 2;
            buttonCreate.Text = "Сформировать";
            buttonCreate.UseVisualStyleBackColor = true;
            buttonCreate.Click += buttonCreate_Click;
            // 
            // buttonCancel
            // 
            buttonCancel.Location = new Point(201, 64);
            buttonCancel.Name = "buttonCancel";
            buttonCancel.Size = new Size(103, 23);
            buttonCancel.TabIndex = 3;
            buttonCancel.Text = "Отмена";
            buttonCancel.UseVisualStyleBackColor = true;
            buttonCancel.Click += buttonCancel_Click;
            // 
            // FormReferenceBookReport
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(334, 111);
            Controls.Add(buttonCancel);
            Controls.Add(buttonCreate);
            Controls.Add(checkBoxIncomeSources);
            Controls.Add(checkBoxFamilyMembers);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormReferenceBookReport";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Выгрузка справочников";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private CheckBox checkBoxFamilyMembers;
        private CheckBox checkBoxIncomeSources;
        private Button buttonCreate;
        private Button buttonCancel;
    }
}