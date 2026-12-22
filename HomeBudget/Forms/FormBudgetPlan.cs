using HomeBudget.Entities;
using HomeBudget.Enums;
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
	public partial class FormBudgetPlan : Form
	{
		private readonly IBudgetPlanRepository _budgetPlanRepository;

		private int? _budgetPlanId;

		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public int Id
		{
			set
			{
				try
				{
					var budgetPlan = _budgetPlanRepository.ReadBudgetPlanById(value);
					if (budgetPlan == null)
					{
						throw new InvalidDataException(nameof(budgetPlan));
					}
					numericUpDownRevenues.Value = budgetPlan.TotalRevenue;
					numericUpDownExpences.Value = budgetPlan.TotalExpences;
					dateTimePickerStart.Value = budgetPlan.StartingDate;
					dateTimePickerEnd.Value = budgetPlan.EndingDate;
					comboBoxStatus.SelectedItem = budgetPlan.Status;
					_budgetPlanId = value;
				}
				catch (Exception ex)
				{
					MessageBox.Show(ex.Message, "Ошибка при получении данных", MessageBoxButtons.OK, MessageBoxIcon.Error);
					return;
				}
			}
		}

		public FormBudgetPlan(IBudgetPlanRepository budgetPlanRepository)
		{
			InitializeComponent();
			_budgetPlanRepository = budgetPlanRepository ?? throw new ArgumentNullException(nameof(budgetPlanRepository));
			comboBoxStatus.DataSource = Enum.GetValues(typeof(BudgetStatus));
		}

		private void buttonSave_Click(object sender, EventArgs e)
		{
			try
			{
				if (comboBoxStatus.SelectedIndex < 0)
				{
					throw new Exception("Имеются незаполненные поля");
				}
				if (_budgetPlanId.HasValue)
				{
					_budgetPlanRepository.UpdateBudgetPlan(CreateBudgetPlan(_budgetPlanId.Value));
				}
				else
				{
					_budgetPlanRepository.CreateBudgetPlan(CreateBudgetPlan(0));
				}
				Close();
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message, "Ошибка при сохранении", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}

		}

		private BudgetPlan CreateBudgetPlan(int id) => BudgetPlan.CreateOperation(id, (int)numericUpDownExpences.Value, (int)numericUpDownRevenues.Value, dateTimePickerStart.Value, dateTimePickerEnd.Value, (BudgetStatus)comboBoxStatus.SelectedItem!);

		private void buttonCancel_Click(object sender, EventArgs e) => Close();
	}
}
