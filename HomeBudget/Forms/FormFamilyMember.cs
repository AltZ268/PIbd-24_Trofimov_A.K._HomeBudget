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
	public partial class FormFamilyMember : Form
	{
		private readonly IFamilyMemberRepository _familyMemberRepository;

		private int? _familyMemberId;

		public int Id
		{
			set
			{
				try
				{
					var familyMember = _familyMemberRepository.ReadFamilyMemberById(value);
					if (familyMember == null)
					{
						throw new InvalidDataException(nameof(familyMember));
					}
					foreach (Preferences elem in Enum.GetValues(typeof(Preferences)))
					{
						if ((elem & familyMember.Preferences) != 0)
						{
							checkedListBoxPreferences.SetItemChecked(checkedListBoxPreferences.Items.IndexOf(elem), true);
						}
					}
				}
				catch (Exception ex)
				{
					MessageBox.Show(ex.Message, "Ошибка при получении данных", MessageBoxButtons.OK, MessageBoxIcon.Error);
					return;
				}
			}
		}

		public FormFamilyMember(IFamilyMemberRepository familyMemberRepository, IIncomeSourceRepository incomeSourceRepository)
		{
			InitializeComponent();
			_familyMemberRepository = familyMemberRepository ?? throw new ArgumentNullException(nameof(familyMemberRepository));
			checkedListBoxPreferences.DataContext = incomeSourceRepository;
			foreach (var elem in Enum.GetValues(typeof(Preferences)))
			{
				checkedListBoxPreferences.Items.Add(elem);
			}
			ColumnIncomeSource.DataSource = incomeSourceRepository.ReadIncomeSources();
			ColumnIncomeSource.DisplayMember = "Type";
			ColumnIncomeSource.ValueMember = "Id";
		}

		private void buttonSave_Click(object sender, EventArgs e)
		{
			try
			{
				if (string.IsNullOrWhiteSpace(textBoxName.Text))
				{
					throw new Exception("Имеются незаполненные поля");
				}
				if (_familyMemberId.HasValue)
				{
					_familyMemberRepository.UpdateFamilyMember(CreateFamilyMember(_familyMemberId.Value));
				}
				else
				{
					_familyMemberRepository.CreateFamilyMember(CreateFamilyMember(0));
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message, "Ошибка при сохранении", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		private FamilyMember CreateFamilyMember(int id)
		{
			Preferences preferences = Preferences.None;
			foreach (var elem in checkedListBoxPreferences.CheckedItems)
			{
				preferences |= (Preferences)elem;
			}
			return FamilyMember.CreateEntity(id, textBoxName.Text, CreateListFromDataGrid(), preferences);
		}

		private List<FamilyMemberIncomeSourse> CreateListFromDataGrid()
		{
			var list = new List<FamilyMemberIncomeSourse>();
			foreach (DataGridViewRow row in dataGridViewIncomeSources.Rows)
			{
				if (row.Cells["ColumnIncomeSource"].Value == null)
				{
					continue;
				}
				list.Add(FamilyMemberIncomeSourse.CreateElement(0, Convert.ToInt32(row.Cells["ColumnIncomeSource"].Value)));
			}
			return list;
		}

		private void buttonCancel_Click(object sender, EventArgs e) => Close();
	}
}
