namespace HomeBudget.Forms
{
	partial class FormIncomeSources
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
			buttonDeleteIncomeSource = new Button();
			buttonUpdateIncomeSource = new Button();
			buttonCreateIncomeSource = new Button();
			dataGridView = new DataGridView();
			panel.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)dataGridView).BeginInit();
			SuspendLayout();
			// 
			// panel
			// 
			panel.Controls.Add(buttonDeleteIncomeSource);
			panel.Controls.Add(buttonUpdateIncomeSource);
			panel.Controls.Add(buttonCreateIncomeSource);
			panel.Dock = DockStyle.Right;
			panel.Location = new Point(462, 0);
			panel.Name = "panel";
			panel.Size = new Size(122, 261);
			panel.TabIndex = 0;
			// 
			// buttonDeleteIncomeSource
			// 
			buttonDeleteIncomeSource.Location = new Point(6, 70);
			buttonDeleteIncomeSource.Name = "buttonDeleteIncomeSource";
			buttonDeleteIncomeSource.Size = new Size(104, 23);
			buttonDeleteIncomeSource.TabIndex = 2;
			buttonDeleteIncomeSource.Text = "Удалить";
			buttonDeleteIncomeSource.UseVisualStyleBackColor = true;
			buttonDeleteIncomeSource.Click += buttonDeleteIncomeSource_Click;
			// 
			// buttonUpdateIncomeSource
			// 
			buttonUpdateIncomeSource.Location = new Point(6, 41);
			buttonUpdateIncomeSource.Name = "buttonUpdateIncomeSource";
			buttonUpdateIncomeSource.Size = new Size(104, 23);
			buttonUpdateIncomeSource.TabIndex = 1;
			buttonUpdateIncomeSource.Text = "Изменить";
			buttonUpdateIncomeSource.UseVisualStyleBackColor = true;
			buttonUpdateIncomeSource.Click += buttonUpdateIncomeSource_Click;
			// 
			// buttonCreateIncomeSource
			// 
			buttonCreateIncomeSource.Location = new Point(6, 12);
			buttonCreateIncomeSource.Name = "buttonCreateIncomeSource";
			buttonCreateIncomeSource.Size = new Size(104, 23);
			buttonCreateIncomeSource.TabIndex = 0;
			buttonCreateIncomeSource.Text = "Создать";
			buttonCreateIncomeSource.UseVisualStyleBackColor = true;
			buttonCreateIncomeSource.Click += buttonCreateIncomeSource_Click;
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
			dataGridView.Size = new Size(462, 261);
			dataGridView.TabIndex = 1;
			// 
			// FormIncomeSources
			// 
			AutoScaleDimensions = new SizeF(7F, 15F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(584, 261);
			Controls.Add(dataGridView);
			Controls.Add(panel);
			Name = "FormIncomeSources";
			StartPosition = FormStartPosition.CenterParent;
			Text = "Источники дохода";
			Load += FormIncomeSources_Load;
			panel.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)dataGridView).EndInit();
			ResumeLayout(false);
		}

		#endregion

		private Panel panel;
		private DataGridView dataGridView;
		private Button buttonDeleteIncomeSource;
		private Button buttonUpdateIncomeSource;
		private Button buttonCreateIncomeSource;
	}
}