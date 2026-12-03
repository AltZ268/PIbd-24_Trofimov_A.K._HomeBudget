namespace HomeBudget.Forms
{
	partial class FormBudgetPlans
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
			panel = new Panel();
			buttonUpdateBudgetPlan = new Button();
			buttonCreateBudgetPlan = new Button();
			dataGridView = new DataGridView();
			panel.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)dataGridView).BeginInit();
			SuspendLayout();
			// 
			// panel
			// 
			panel.Controls.Add(buttonUpdateBudgetPlan);
			panel.Controls.Add(buttonCreateBudgetPlan);
			panel.Dock = DockStyle.Right;
			panel.Location = new Point(454, 0);
			panel.Name = "panel";
			panel.Size = new Size(130, 261);
			panel.TabIndex = 0;
			// 
			// buttonUpdateBudgetPlan
			// 
			buttonUpdateBudgetPlan.Location = new Point(6, 41);
			buttonUpdateBudgetPlan.Name = "buttonUpdateBudgetPlan";
			buttonUpdateBudgetPlan.Size = new Size(112, 23);
			buttonUpdateBudgetPlan.TabIndex = 2;
			buttonUpdateBudgetPlan.Text = "Изменить";
			buttonUpdateBudgetPlan.UseVisualStyleBackColor = true;
			buttonUpdateBudgetPlan.Click += buttonUpdateBudgetPlan_Click;
			// 
			// buttonCreateBudgetPlan
			// 
			buttonCreateBudgetPlan.Location = new Point(6, 12);
			buttonCreateBudgetPlan.Name = "buttonCreateBudgetPlan";
			buttonCreateBudgetPlan.Size = new Size(112, 23);
			buttonCreateBudgetPlan.TabIndex = 0;
			buttonCreateBudgetPlan.Text = "Создать";
			buttonCreateBudgetPlan.UseVisualStyleBackColor = true;
			buttonCreateBudgetPlan.Click += buttonCreateBudgetPlan_Click;
			// 
			// dataGridView
			// 
			dataGridView.AllowUserToAddRows = false;
			dataGridView.AllowUserToDeleteRows = false;
			dataGridView.AllowUserToResizeColumns = false;
			dataGridView.AllowUserToResizeRows = false;
			dataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
			dataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			dataGridView.Dock = DockStyle.Fill;
			dataGridView.Location = new Point(0, 0);
			dataGridView.MultiSelect = false;
			dataGridView.Name = "dataGridView";
			dataGridView.ReadOnly = true;
			dataGridView.RowHeadersVisible = false;
			dataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
			dataGridView.Size = new Size(454, 261);
			dataGridView.TabIndex = 1;
			// 
			// FormBudgetPlans
			// 
			AutoScaleDimensions = new SizeF(7F, 15F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(584, 261);
			Controls.Add(dataGridView);
			Controls.Add(panel);
			Name = "FormBudgetPlans";
			StartPosition = FormStartPosition.CenterParent;
			Text = "Планы бюджета";
			Load += FormBudgetPlans_Load;
			panel.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)dataGridView).EndInit();
			ResumeLayout(false);
		}

		#endregion

		private Panel panel;
		private Button buttonUpdateBudgetPlan;
		private Button buttonCreateBudgetPlan;
		private DataGridView dataGridView;
	}
}