namespace HomeBudget.Forms
{
	partial class FormExpencesAndRevenues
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
			panel1 = new Panel();
			buttonCreate = new Button();
			dataGridView = new DataGridView();
			panel1.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)dataGridView).BeginInit();
			SuspendLayout();
			// 
			// panel1
			// 
			panel1.Controls.Add(buttonCreate);
			panel1.Dock = DockStyle.Right;
			panel1.Location = new Point(709, 0);
			panel1.Name = "panel1";
			panel1.Size = new Size(125, 361);
			panel1.TabIndex = 0;
			// 
			// buttonCreate
			// 
			buttonCreate.Location = new Point(9, 12);
			buttonCreate.Name = "buttonCreate";
			buttonCreate.Size = new Size(104, 23);
			buttonCreate.TabIndex = 0;
			buttonCreate.Text = "Создать";
			buttonCreate.UseVisualStyleBackColor = true;
			buttonCreate.Click += buttonCreate_Click;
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
			dataGridView.Size = new Size(709, 361);
			dataGridView.TabIndex = 1;
			// 
			// FormExpencesAndRevenues
			// 
			AutoScaleDimensions = new SizeF(7F, 15F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(834, 361);
			Controls.Add(dataGridView);
			Controls.Add(panel1);
			Name = "FormExpencesAndRevenues";
			StartPosition = FormStartPosition.CenterParent;
			Text = "FormExpencesAndRevenues";
			Load += FormExpencesAndRevenues_Load;
			panel1.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)dataGridView).EndInit();
			ResumeLayout(false);
		}

		#endregion

		private Panel panel1;
		private DataGridView dataGridView;
		private Button buttonCreate;
	}
}