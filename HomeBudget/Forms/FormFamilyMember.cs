using HomeBudget.Entities;
using HomeBudget.Enums;
using HomeBudget.Repositories;
using System.ComponentModel;

namespace HomeBudget.Forms
{
	public partial class FormFamilyMember : Form
	{
		private readonly IFamilyMemberRepository _familyMemberRepository;

		private int? _familyMemberId;

		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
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
					textBoxName.Text = familyMember.Name;
					foreach (Preferences elem in Enum.GetValues(typeof(Preferences)))
					{
						if ((elem & familyMember.Preferences) != 0)
						{
							checkedListBoxPreferences.SetItemChecked(checkedListBoxPreferences.Items.IndexOf(elem), true);
						}
					}
					dataGridViewIncomeSources.Rows.Clear();
					foreach (var source in familyMember.FamilyMemberIncomeSourses)
					{
						int rowIndex = dataGridViewIncomeSources.Rows.Add();
						dataGridViewIncomeSources.Rows[rowIndex].Cells["ColumnIncomeSource"].Value = source.IncomeSourseId;
					}
					_familyMemberId = value;
				}
				catch (Exception ex)
				{
					MessageBox.Show(ex.Message, "Ошибка при получении данных", MessageBoxButtons.OK, MessageBoxIcon.Error);
				}
			}
		}

		public FormFamilyMember(IFamilyMemberRepository familyMemberRepository, IIncomeSourceRepository incomeSourceRepository)
		{
			InitializeComponent();
			_familyMemberRepository = familyMemberRepository ?? throw new ArgumentNullException(nameof(familyMemberRepository));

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
				Close();
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message, "Ошибка при сохранении", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		private FamilyMember CreateFamilyMember(int id)
		{
			Preferences preferences = Preferences.Нет;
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