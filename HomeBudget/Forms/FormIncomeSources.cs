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
using Microsoft.EntityFrameworkCore;

namespace HomeBudget.Forms
{
	public partial class FormIncomeSources : Form
	{
		private readonly IUnityContainer _container;

		private readonly IIncomeSourceRepository _incomeSourceRepository;

		public FormIncomeSources(IUnityContainer container, IIncomeSourceRepository incomeSourceRepository)
		{
			InitializeComponent();
			_container = container ?? throw new ArgumentNullException(nameof(container));
			_incomeSourceRepository = incomeSourceRepository ?? throw new ArgumentNullException(nameof(incomeSourceRepository));
		}

		private void FormIncomeSources_Load(object sender, EventArgs e)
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

		private void LoadList() => dataGridView.DataSource = _incomeSourceRepository.ReadIncomeSources();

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

		private void buttonCreateIncomeSource_Click(object sender, EventArgs e)
		{
			try
			{
				_container.Resolve<FormIncomeSource>().ShowDialog();
				LoadList();
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message, "Ошибка при добавлении", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		private void buttonUpdateIncomeSource_Click(object sender, EventArgs e)
		{
			if (!TryGetIdentifierFromSelectedRow(out var findId))
			{
				return;
			}
			try
			{
				var form = _container.Resolve<FormIncomeSource>();
				form.Id = findId;
				form.ShowDialog();
				LoadList();
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message, "Ошибка при изменении", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		private void buttonDeleteIncomeSource_Click(object sender, EventArgs e)
		{
			if (!TryGetIdentifierFromSelectedRow(out var findId))
			{
				return;
			}
			if (MessageBox.Show("Удалить запись?", "Удаление", MessageBoxButtons.YesNo) != DialogResult.Yes)
			{
				return;
			}
			try
			{
				_incomeSourceRepository.DeleteIncomeSource(findId);
				LoadList();
			}
			catch (DbUpdateException)
			{
				MessageBox.Show("Источник дохода используется у членов семьи и не может быть удалён", "Ошибка при удалении", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message, "Ошибка при удалении", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}
	}
}
