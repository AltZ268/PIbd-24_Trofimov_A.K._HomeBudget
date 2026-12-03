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
using Unity;

namespace HomeBudget.Forms
{
	public partial class FormBudgetPlans : Form
	{
		private readonly IUnityContainer _container;

		private readonly IBudgetPlanRepository _budgetPlanRepository;

		public FormBudgetPlans(IUnityContainer container, IBudgetPlanRepository budgetPlanRepository)
		{
			InitializeComponent();
			_container = container ?? throw new ArgumentNullException(nameof(container));
			_budgetPlanRepository = budgetPlanRepository ?? throw new ArgumentNullException(nameof(budgetPlanRepository));
		}

		private void FormBudgetPlans_Load(object sender, EventArgs e)
		{
			try
			{
				LoadList();
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message, "Ошибка при загрузке", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		private void LoadList() => dataGridView.DataSource = _budgetPlanRepository.ReadBudgetPlans();

		private bool TryGetIdentifierFromSelectedRow(out int id)
		{
			id = 0;
			if (dataGridView.SelectedRows.Count < 1)
			{
				MessageBox.Show("Нет выбранной записи", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
				return false;
			}
			id = Convert.ToInt32(dataGridView.SelectedRows[0].Cells["Id"].Value);
			return true;
		}

		private void buttonCreateBudgetPlan_Click(object sender, EventArgs e)
		{
			try
			{
				_container.Resolve<FormBudgetPlan>().ShowDialog();
				LoadList();
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message, "Ошибка при добавлении", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		private void buttonUpdateBudgetPlan_Click(object sender, EventArgs e)
		{
			if (!TryGetIdentifierFromSelectedRow(out var findId))
			{
				return;
			}
			try
			{
				var form = _container.Resolve<FormBudgetPlan>();
				form.Id = findId;
				form.ShowDialog();
				LoadList();
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message, "Ошибка при изменении", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}
	}
}
