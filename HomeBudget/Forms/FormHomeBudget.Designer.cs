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
            ReportsToolStripMenuItem = new ToolStripMenuItem();
            ReferenceBookReportToolStripMenuItem = new ToolStripMenuItem();
            OperationsReportToolStripMenuItem = new ToolStripMenuItem();
            ExpensesPieChartReportToolStripMenuItem = new ToolStripMenuItem();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { ToolStripMenuItemBooks, ToolStripMenuItemOperations, ReportsToolStripMenuItem });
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
            BudgetPlansToolStripMenuItem.Size = new Size(178, 22);
            BudgetPlansToolStripMenuItem.Text = "Бюджетные планы";
            BudgetPlansToolStripMenuItem.Click += BudgetPlansToolStripMenuItem_Click;
            // 
            // ExpencesAndRevenuesToolStripMenuItem
            // 
            ExpencesAndRevenuesToolStripMenuItem.Name = "ExpencesAndRevenuesToolStripMenuItem";
            ExpencesAndRevenuesToolStripMenuItem.Size = new Size(178, 22);
            ExpencesAndRevenuesToolStripMenuItem.Text = "Доходы и расходы";
            ExpencesAndRevenuesToolStripMenuItem.Click += ExpencesAndRevenuesToolStripMenuItem_Click;
            // 
            // ReportsToolStripMenuItem
            // 
            ReportsToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { ReferenceBookReportToolStripMenuItem, OperationsReportToolStripMenuItem, ExpensesPieChartReportToolStripMenuItem });
            ReportsToolStripMenuItem.Name = "ReportsToolStripMenuItem";
            ReportsToolStripMenuItem.Size = new Size(60, 20);
            ReportsToolStripMenuItem.Text = "Отчёты";
            // 
            // ReferenceBookReportToolStripMenuItem
            // 
            ReferenceBookReportToolStripMenuItem.Name = "ReferenceBookReportToolStripMenuItem";
            ReferenceBookReportToolStripMenuItem.Size = new Size(223, 22);
            ReferenceBookReportToolStripMenuItem.Text = "Справочники (Word)";
            ReferenceBookReportToolStripMenuItem.Click += ReferenceBookReportToolStripMenuItem_Click;
            // 
            // OperationsReportToolStripMenuItem
            // 
            OperationsReportToolStripMenuItem.Name = "OperationsReportToolStripMenuItem";
            OperationsReportToolStripMenuItem.Size = new Size(223, 22);
            OperationsReportToolStripMenuItem.Text = "Операции (Excel)";
            OperationsReportToolStripMenuItem.Click += OperationsReportToolStripMenuItem_Click;
            // 
            // ExpensesPieChartReportToolStripMenuItem
            // 
            ExpensesPieChartReportToolStripMenuItem.Name = "ExpensesPieChartReportToolStripMenuItem";
            ExpensesPieChartReportToolStripMenuItem.Size = new Size(223, 22);
            ExpensesPieChartReportToolStripMenuItem.Text = "Диаграмма расходов (PDF)";
            ExpensesPieChartReportToolStripMenuItem.Click += ExpensesPieChartReportToolStripMenuItem_Click;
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
        private ToolStripMenuItem ReportsToolStripMenuItem;
        private ToolStripMenuItem ReferenceBookReportToolStripMenuItem;
        private ToolStripMenuItem OperationsReportToolStripMenuItem;
        private ToolStripMenuItem ExpensesPieChartReportToolStripMenuItem;
    }
}
