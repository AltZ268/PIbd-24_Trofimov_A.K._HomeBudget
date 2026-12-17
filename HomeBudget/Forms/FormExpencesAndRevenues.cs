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
	public partial class FormExpencesAndRevenues : Form
	{
		private readonly IUnityContainer _container;

		private readonly IExpencesAndRevenuesRepository _expencesAndRevenuesRepository;

		public FormExpencesAndRevenues(IUnityContainer container, IExpencesAndRevenuesRepository expencesAndRevenuesRepository)
		{
			InitializeComponent();
			_container = container ?? throw new ArgumentNullException(nameof(container));
			_expencesAndRevenuesRepository = expencesAndRevenuesRepository ?? throw new ArgumentNullException(nameof(expencesAndRevenuesRepository));
		}

		private void LoadList() => dataGridView.DataSource = _expencesAndRevenuesRepository.ReadExpencesAndRevenues();

		private void FormExpencesAndRevenues_Load(object sender, EventArgs e)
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

		private void buttonCreate_Click(object sender, EventArgs e)
		{
			try
			{
				_container.Resolve<FormExpenceAndRevenue>().ShowDialog();
				LoadList();
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message, "Ошибка при добавлении", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}
	}
}
