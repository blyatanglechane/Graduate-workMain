using OfficeOpenXml; // Не забудьте EPPlus
using System;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace Graduate_work
{
    public partial class AddLine : Form
    {
        private string path;
        public AddLine(string incomingPath) // Должен принимать строку!
        {
            InitializeComponent();
            path = incomingPath;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                // 1. Собираем данные из TextBox-ов в массив
                // Важно: TextBox должны называться textBox1, textBox2 ... textBox22
                string[] data = new string[22];
                for (int i = 1; i <= 22; i++)
                {
                    Control[] found = this.Controls.Find("textBox" + i, true);
                    if (found.Length > 0 && found[0] is TextBox tb)
                    {
                        data[i - 1] = tb.Text;
                    }
                }

                // 2. Записываем в Excel
                FileInfo fi = new FileInfo(path);
                using (ExcelPackage package = new ExcelPackage(fi))
                {
                    // 1. Пытаемся найти лист по имени "Лист1"
                    ExcelWorksheet ws = package.Workbook.Worksheets.FirstOrDefault(x => x.Name == "Лист1");

                    // 2. Если по имени не нашли, берем первый лист по индексу 1 (ВАЖНО: не 0!)
                    if (ws == null)
                    {
                        if (package.Workbook.Worksheets.Count > 0)
                        {
                            ws = package.Workbook.Worksheets[1];
                        }
                        else
                        {
                            throw new Exception("В файле нет ни одного листа!");
                        }
                    }

                    // 3. Находим строку для записи
                    int lastRow = ws.Dimension?.End.Row ?? 0;
                    int newRow = lastRow + 1;

                    // Далее ваш цикл записи...
                    for (int i = 0; i < data.Length; i++)
                    {
                        string cellValue = data[i]?.Replace('.', ',');
                        if (double.TryParse(cellValue, out double val))
                            ws.Cells[newRow, i + 1].Value = val;
                        else
                            ws.Cells[newRow, i + 1].Value = data[i];
                    }

                    package.Save();
                }

                MessageBox.Show("Данные успешно добавлены в Excel!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK; // Сигнализируем главной форме об успехе
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при сохранении: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
