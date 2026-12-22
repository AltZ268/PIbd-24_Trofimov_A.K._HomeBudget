using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using HomeBudget.Reports;
using HomeBudget.Repositories;

namespace HomeBudget.Forms
{
    public partial class FormOperationsReport : Form
    {
        private readonly OperationsReport _report;

        public FormOperationsReport(OperationsReport report, IFamilyMemberRepository familyMemberRepository)
        {
            InitializeComponent();
            _report = report ?? throw new ArgumentNullException(nameof(report));
            comboBoxFamilyMembers.DataSource = familyMemberRepository.ReadFamilyMembers().ToList();
            comboBoxFamilyMembers.DisplayMember = "Name";
            comboBoxFamilyMembers.ValueMember = "Id";
            dateTimePickerFrom.Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            dateTimePickerTo.Value = DateTime.Today;
        }

        private void buttonCreate_Click(object sender, EventArgs e)
        {
            try
            {
                if (comboBoxFamilyMembers.SelectedIndex < 0)
                {
                    throw new Exception("Выберите члена семьи");
                }
                if (dateTimePickerFrom.Value.Date > dateTimePickerTo.Value.Date)
                {
                    throw new Exception("Дата начала периода позже даты окончания");
                }
                using var dialog = new SaveFileDialog
                {
                    Filter = "Книга Excel|*.xlsx",
                    DefaultExt = "xlsx",
                    FileName = "Операции.xlsx"
                };
                if (dialog.ShowDialog() != DialogResult.OK)
                {
                    return;
                }
                _report.Create(dialog.FileName, (int)comboBoxFamilyMembers.SelectedValue!, dateTimePickerFrom.Value, dateTimePickerTo.Value);
                MessageBox.Show("Отчёт сформирован", "Отчёт", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка при формировании отчёта", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonCancel_Click(object sender, EventArgs e) => Close();
    }
}
