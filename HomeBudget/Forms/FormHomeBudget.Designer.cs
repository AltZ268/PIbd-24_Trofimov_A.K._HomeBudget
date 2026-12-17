namespace HomeBudget
{
    partial class FormHomeBudget
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
		///  Required method for Designer support - do not modify
		///  the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent()
		{
			menuStrip1 = new MenuStrip();
			ToolStripMenuItemBooks = new ToolStripMenuItem();
			FamilyMembersToolStripMenuItem = new ToolStripMenuItem();
			IncomeSourcesToolStripMenuItem = new ToolStripMenuItem();
			ToolStripMenuItemOperations = new ToolStripMenuItem();
			BudgetPlansToolStripMenuItem = new ToolStripMenuItem();
			ExpencesAndRevenuesToolStripMenuItem = new ToolStripMenuItem();
			отчётыToolStripMenuItem = new ToolStripMenuItem();
			menuStrip1.SuspendLayout();
			SuspendLayout();
			// 
			// menuStrip1
			// 
			menuStrip1.Items.AddRange(new ToolStripItem[] { ToolStripMenuItemBooks, ToolStripMenuItemOperations, отчётыToolStripMenuItem });
			menuStrip1.Location = new Point(0, 0);
			menuStrip1.Name = "menuStrip1";
			menuStrip1.Size = new Size(800, 24);
			menuStrip1.TabIndex = 0;
			menuStrip1.Text = "menuStrip1";
			// 
			// ToolStripMenuItemBooks
			// 
			ToolStripMenuItemBooks.DropDownItems.AddRange(new ToolStripItem[] { FamilyMembersToolStripMenuItem, IncomeSourcesToolStripMenuItem });
			ToolStripMenuItemBooks.Name = "ToolStripMenuItemBooks";
			ToolStripMenuItemBooks.Size = new Size(94, 20);
			ToolStripMenuItemBooks.Text = "Справочники";
			// 
			// FamilyMembersToolStripMenuItem
			// 
			FamilyMembersToolStripMenuItem.Name = "FamilyMembersToolStripMenuItem";
			FamilyMembersToolStripMenuItem.Size = new Size(176, 22);
			FamilyMembersToolStripMenuItem.Text = "Члены семьи";
			FamilyMembersToolStripMenuItem.Click += FamilyMembersToolStripMenuItem_Click;
			// 
			// IncomeSourcesToolStripMenuItem
			// 
			IncomeSourcesToolStripMenuItem.Name = "IncomeSourcesToolStripMenuItem";
			IncomeSourcesToolStripMenuItem.Size = new Size(176, 22);
			IncomeSourcesToolStripMenuItem.Text = "Источники дохода";
			IncomeSourcesToolStripMenuItem.Click += IncomeSourcesToolStripMenuItem_Click;
			// 
			// ToolStripMenuItemOperations
			// 
			ToolStripMenuItemOperations.DropDownItems.AddRange(new ToolStripItem[] { BudgetPlansToolStripMenuItem, ExpencesAndRevenuesToolStripMenuItem });
			ToolStripMenuItemOperations.Name = "ToolStripMenuItemOperations";
			ToolStripMenuItemOperations.Size = new Size(75, 20);
			ToolStripMenuItemOperations.Text = "Операции";
			// 
			// BudgetPlansToolStripMenuItem
			// 
			BudgetPlansToolStripMenuItem.Name = "BudgetPlansToolStripMenuItem";
			BudgetPlansToolStripMenuItem.Size = new Size(180, 22);
			BudgetPlansToolStripMenuItem.Text = "Бюджетные планы";
			BudgetPlansToolStripMenuItem.Click += BudgetPlansToolStripMenuItem_Click;
			// 
			// ExpencesAndRevenuesToolStripMenuItem
			// 
			ExpencesAndRevenuesToolStripMenuItem.Name = "ExpencesAndRevenuesToolStripMenuItem";
			ExpencesAndRevenuesToolStripMenuItem.Size = new Size(180, 22);
			ExpencesAndRevenuesToolStripMenuItem.Text = "Доходы и расходы";
			ExpencesAndRevenuesToolStripMenuItem.Click += ExpencesAndRevenuesToolStripMenuItem_Click;
			// 
			// отчётыToolStripMenuItem
			// 
			отчётыToolStripMenuItem.Name = "отчётыToolStripMenuItem";
			отчётыToolStripMenuItem.Size = new Size(60, 20);
			отчётыToolStripMenuItem.Text = "Отчёты";
			// 
			// FormHomeBudget
			// 
			AutoScaleDimensions = new SizeF(7F, 15F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(800, 450);
			Controls.Add(menuStrip1);
			MainMenuStrip = menuStrip1;
			Name = "FormHomeBudget";
			StartPosition = FormStartPosition.CenterScreen;
			Text = "Семейный бюджет";
			menuStrip1.ResumeLayout(false);
			menuStrip1.PerformLayout();
			ResumeLayout(false);
			PerformLayout();
		}

		#endregion

		private MenuStrip menuStrip1;
        private ToolStripMenuItem ToolStripMenuItemBooks;
        private ToolStripMenuItem FamilyMembersToolStripMenuItem;
        private ToolStripMenuItem IncomeSourcesToolStripMenuItem;
        private ToolStripMenuItem ToolStripMenuItemOperations;
        private ToolStripMenuItem BudgetPlansToolStripMenuItem;
        private ToolStripMenuItem ExpencesAndRevenuesToolStripMenuItem;
        private ToolStripMenuItem отчётыToolStripMenuItem;
    }
}
