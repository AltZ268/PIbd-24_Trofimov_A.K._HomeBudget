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
    public partial class FormReferenceBookReport : Form
    {
        private readonly ReferenceBookReport _report;

        public FormReferenceBookReport(ReferenceBookReport report)
        {
            InitializeComponent();
            _report = report ?? throw new ArgumentNullException(nameof(report));
        }

        private void buttonCreate_Click(object sender, EventArgs e)
        {
            try
            {
                if (!checkBoxFamilyMembers.Checked && !checkBoxIncomeSources.Checked)
                {
                    throw new Exception("Выберите хотя бы один справочник");
                }
                using var dialog = new SaveFileDialog
                {
                    Filter = "Документ Word|*.docx",
                    DefaultExt = "docx",
                    FileName = "Справочники.docx"
                };
                if (dialog.ShowDialog() != DialogResult.OK)
                {
                    return;
                }
                _report.Create(dialog.FileName, checkBoxFamilyMembers.Checked, checkBoxIncomeSources.Checked);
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
