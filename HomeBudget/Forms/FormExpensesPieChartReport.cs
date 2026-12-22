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

namespace HomeBudget.Forms
{
    public partial class FormExpensesPieChartReport : Form
    {
        private readonly ExpensesPieChartReport _report;

        public FormExpensesPieChartReport(ExpensesPieChartReport report)
        {
            InitializeComponent();
            _report = report ?? throw new ArgumentNullException(nameof(report));
            dateTimePicker.Value = DateTime.Today;
        }

        private void buttonCreate_Click(object sender, EventArgs e)
        {
            try
            {
                using var dialog = new SaveFileDialog
                {
                    Filter = "Документ PDF|*.pdf",
                    DefaultExt = "pdf",
                    FileName = "Расходы.pdf"
                };

                if (dialog.ShowDialog() != DialogResult.OK)
                {
                    return;
                }

                _report.Create(dialog.FileName, dateTimePicker.Value);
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
