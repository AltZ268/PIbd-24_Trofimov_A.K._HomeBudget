using HomeBudget.Entities;
using HomeBudget.Repositories;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HomeBudget.Forms
{
	public partial class FormExpenceAndRevenue : Form
	{
		private readonly IExpencesAndRevenuesRepository _expencesAndRevenuesRepository;

		public FormExpenceAndRevenue(IExpencesAndRevenuesRepository expencesAndRevenuesRepository, IFamilyMemberRepository familyMemberRepository, IBudgetPlanRepository budgetPlanRepository)
		{
			InitializeComponent();
			_expencesAndRevenuesRepository = expencesAndRevenuesRepository ?? throw new ArgumentNullException(nameof(expencesAndRevenuesRepository));
			comboBoxFamilyMembers.DataSource = familyMemberRepository.ReadFamilyMembers();
			comboBoxFamilyMembers.DisplayMember = "Name";
			comboBoxFamilyMembers.ValueMember = "Id";
			comboBoxBudgetPlans.DataSource = budgetPlanRepository.ReadBudgetPlans();
			comboBoxBudgetPlans.DisplayMember = "StartingDate";
			comboBoxBudgetPlans.ValueMember = "Id";
		}

		private void buttonSave_Click(object sender, EventArgs e)
		{
			try
			{
				if (string.IsNullOrWhiteSpace(textBoxDescription.Text) || comboBoxBudgetPlans.SelectedIndex < 0 || comboBoxFamilyMembers.SelectedIndex < 0)
				{
					throw new Exception("Имеются незаполненные поля");
				}
				_expencesAndRevenuesRepository.CreateExpencesAndRevenues(ExpencesAndRevenues.CreateOperation(0, (int)numericUpDownIncome.Value, (int)comboBoxFamilyMembers.SelectedValue!, textBoxDescription.Text, (int)comboBoxBudgetPlans.SelectedValue!));
				Close();
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message, "Ошибка при сохранении", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		private void buttonCancel_Click(object sender, EventArgs e) => Close();
	}
}
