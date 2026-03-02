using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using OfficeOpenXml; // Не забудьте проверить наличие этой строки вверху файла
using System.IO;

namespace Graduate_work
{
    public partial class CentileTable : Form
    {
        private string[,] excelTable;
        private int selectedDataColumn;
        private string dataName; // Переменная для хранения названия

        public CentileTable(string[,] table, int dataColumn, string name)
        {
            InitializeComponent();
            this.excelTable = table;
            this.selectedDataColumn = dataColumn;
            this.dataName = name; // Сохраняем название
            // Растягиваем столбцы по ширине таблицы
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // Подгоняем высоту строк под содержимое
            dataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

            // ЗАПИСЫВАЕМ ТЕКСТ В LABEL
            label1.Text = $"Центильная таблица по: \"{dataName}\"";

            // Дополнительно можно настроить внешний вид label через код, если нужно
            label1.Font = new Font("Arial", 12, FontStyle.Bold);

            // Теперь мы можем программно менять заголовок формы!
            this.Text = "Центильная таблица: " + dataName;

            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.ColumnHeadersHeight = 50;
            dataGridView1.EnableHeadersVisualStyles = false;

            FillDefaultAges();
            CalculateAllCounts();

            // Вызываем подгонку в самом конце, когда n, M и центили уже вписаны
            AdjustFormSizeToTable();
        }

        private void AdjustFormSizeToTable()
        {
            // 1. Считаем суммарную ширину всех видимых столбцов
            int width = dataGridView1.RowHeadersVisible ? dataGridView1.RowHeadersWidth : 0;
            foreach (DataGridViewColumn col in dataGridView1.Columns)
            {
                if (col.Visible) width += col.Width;
            }

            // 2. Считаем суммарную высоту (заголовок + все строки)
            int height = dataGridView1.ColumnHeadersHeight;
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.Visible) height += row.Height;
            }

            // 3. Устанавливаем размер контрола (добавляем +2 пикселя на границы)
            dataGridView1.ClientSize = new Size(width + 2, height + 2);

            // 4. Опционально: подгоняем размер самой формы под таблицу
            this.ClientSize = new Size(
                dataGridView1.Left + dataGridView1.Width + 20, // Отступ справа
                dataGridView1.Top + dataGridView1.Height + 20  // Отступ снизу
            );
        }

        private double GetPercentile(List<double> sortedValues, double percentile)
        {
            if (sortedValues.Count == 0) return 0;
            if (sortedValues.Count == 1) return sortedValues[0];

            // Вычисляем позицию (индекс)
            double realIndex = (percentile / 100.0) * (sortedValues.Count - 1);
            int index = (int)realIndex;
            double frac = realIndex - index;

            // Линейная интерполяция между соседними значениями для точности
            if (index + 1 < sortedValues.Count)
                return sortedValues[index] * (1 - frac) + sortedValues[index + 1] * frac;
            else
                return sortedValues[index];
        }

        private void CalculateAllCounts()
        {
            int[] targetAges = { 18, 19, 20, 21 };
            var ageData = new Dictionary<int, List<double>>();
            foreach (int age in targetAges) ageData[age] = new List<double>();

            int colDateOfBirth = 1;
            int colAgeValue = 2;
            DateTime today = DateTime.Today;

            // Сбор данных
            for (int i = 1; i < excelTable.GetLength(0); i++)
            {
                int finalAge = -1;
                if (DateTime.TryParse(excelTable[i, colDateOfBirth], out DateTime birthDate))
                {
                    finalAge = today.Year - birthDate.Year;
                    if (birthDate.Date > today.AddYears(-finalAge)) finalAge--;
                }
                else if (int.TryParse(excelTable[i, colAgeValue], out int ageVal))
                {
                    finalAge = ageVal;
                }

                if (ageData.ContainsKey(finalAge))
                {
                    string valStr = excelTable[i, selectedDataColumn];
                    // Важно: заменяем точку на запятую для корректного парсинга в double
                    if (double.TryParse(valStr.Replace('.', ','), out double value))
                    {
                        ageData[finalAge].Add(value);
                    }
                }
            }

            // Заполнение таблицы
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.Cells[0].Value != null && int.TryParse(row.Cells[0].Value.ToString(), out int rowAge))
                {
                    List<double> values = ageData[rowAge];
                    int n = values.Count;

                    if (n > 0)
                    {
                        // СОРТИРОВКА ОБЯЗАТЕЛЬНА ДЛЯ ЦЕНТИЛЕЙ
                        values.Sort();

                        row.Cells[1].Value = n;
                        double M = values.Average();
                        row.Cells[2].Value = Math.Round(M, 2);

                        if (n > 1)
                        {
                            double sumOfSquares = values.Sum(x => Math.Pow(x - M, 2));
                            double sigma = Math.Sqrt(sumOfSquares / (n - 1));
                            row.Cells[4].Value = Math.Round(sigma, 2);
                            row.Cells[3].Value = Math.Round(sigma / Math.Sqrt(n), 3);

                            // РАСЧЕТ ЦЕНТИЛЕЙ (Столбцы 5 - 11)
                            row.Cells[5].Value = Math.Round(GetPercentile(values, 3), 2);   // 3-й
                            row.Cells[6].Value = Math.Round(GetPercentile(values, 10), 2);  // 10-й
                            row.Cells[7].Value = Math.Round(GetPercentile(values, 25), 2);  // 25-й
                            row.Cells[8].Value = Math.Round(GetPercentile(values, 50), 2);  // 50-й (Медиана)
                            row.Cells[9].Value = Math.Round(GetPercentile(values, 75), 2);  // 75-й
                            row.Cells[10].Value = Math.Round(GetPercentile(values, 90), 2); // 90-й
                            row.Cells[11].Value = Math.Round(GetPercentile(values, 97), 2); // 97-й
                        }
                    }
                    else
                    {
                        // Если данных по возрасту нет, проставляем прочерки
                        for (int c = 1; c <= 11; c++) row.Cells[c].Value = "-";
                    }
                }
            }
        }

        private void FillDefaultAges()
        {
            // Очищаем старые строки, если они были
            dataGridView1.Rows.Clear();

            // Устанавливаем выравнивание текста по центру для всех ячеек данных
            dataGridView1.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            // Добавляем 4 строки для возрастов 18, 19, 20, 21
            // В методе Rows.Add мы передаем массив объектов. 
            // Первый объект пойдет в первый столбец (Возраст), остальные останутся пустыми.
            dataGridView1.Rows.Add("18");
            dataGridView1.Rows.Add("19");
            dataGridView1.Rows.Add("20");
            dataGridView1.Rows.Add("21");
        }

        // dataGridView1_CellPainting - Он срабатывает каждый раз, когда программе нужно перерисовать любую ячейку таблицы.
        private void dataGridView1_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            // Работаем только с заголовками (RowIndex == -1), если это заголовок, то выполняем код ниже
            if (e.RowIndex == -1)
            {
                // 1. Вызов функции отрисовки фона ячейки и границ по умолчанию
                e.PaintBackground(e.CellBounds, true);
                // Узнаём координаты ячейки, с которой работаем
                Rectangle rect = e.CellBounds;

                // 2. Логика объединения
                // Группа "Описательная статистика" (колонки с индексами 1, 2, 3, 4)
                if (e.ColumnIndex >= 1 && e.ColumnIndex <= 4)
                {
                    // GetCombinedRect(1, 4) - вычисляет координаты одного большого прямоугольника, который начинается от левого края 1-й колонки и заканчивается у правого края 4-й колонки
                    Rectangle combinedRect = GetCombinedRect(1, 4);
                    DrawGroupHeader(e.Graphics, combinedRect, "Описательная статистика");
                }
                // Группа "Центили" (колонки с индексами 5 по 11)
                else if (e.ColumnIndex >= 5 && e.ColumnIndex <= 11)
                {
                    Rectangle combinedRect = GetCombinedRect(5, 11);
                    // e.Graphics - выполнить рисование, combinedRect - область которую надо закрасить, текст внутри этой области
                    DrawGroupHeader(e.Graphics, combinedRect, "Центили");
                }
                // Одиночная колонка "Возраст" (индекс 0)
                else if (e.ColumnIndex == 0)
                {
                    // Для возраста просто оставляем текст по центру, он растянется на всю высоту
                    TextRenderer.DrawText(e.Graphics, "Возраст", e.CellStyle.Font, e.CellBounds, e.CellStyle.ForeColor, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                    e.Handled = true;
                    return;
                }

                // 3. Отрисовка нижнего текста (n, M, m, 3-й и т.д.)
                if (e.ColumnIndex > 0)
                {
                    // 1. Создаем прямоугольник строго для НИЖНЕЙ половины
                    // Используем e.CellBounds как базу
                    int halfHeight = e.CellBounds.Height / 2;

                    Rectangle bottomRect = new Rectangle(
                        e.CellBounds.X,
                        e.CellBounds.Y + halfHeight,
                        e.CellBounds.Width,
                        halfHeight
                    );

                    // 2. Убираем 1-2 пикселя сверху и снизу (Inflate с отрицательными значениями), 
                    // чтобы текст физически не мог прижаться к разделительной линии
                    Rectangle textArea = bottomRect;
                    textArea.Inflate(0, -2);

                    // 3. Отрисовка текста с жесткими флагами
                    TextRenderer.DrawText(e.Graphics, e.Value?.ToString(), e.CellStyle.Font,
                        textArea, e.CellStyle.ForeColor,
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);

                    // 4. Отрисовка линий (рамки)
                    using (Pen p = new Pen(dataGridView1.GridColor))
                    {
                        // Только правая и нижняя границы
                        e.Graphics.DrawLine(p, e.CellBounds.Right - 1, bottomRect.Top, e.CellBounds.Right - 1, e.CellBounds.Bottom - 1);
                        e.Graphics.DrawLine(p, e.CellBounds.Left, e.CellBounds.Bottom - 1, e.CellBounds.Right - 1, e.CellBounds.Bottom - 1);

                        // Дополнительно: рисуем разделительную линию между "этажами", если она пропала
                        e.Graphics.DrawLine(p, e.CellBounds.Left, bottomRect.Top, e.CellBounds.Right - 1, bottomRect.Top);
                    }
                }
                e.Handled = true;
            }
        }

        // Вспомогательный метод: расчет общего прямоугольника для группы колонок
        private Rectangle GetCombinedRect(int startCol, int endCol)
        {
            Rectangle rect = dataGridView1.GetCellDisplayRectangle(startCol, -1, true);
            for (int i = startCol + 1; i <= endCol; i++)
            {
                rect.Width += dataGridView1.GetCellDisplayRectangle(i, -1, true).Width;
            }
            rect.Height = rect.Height / 2; // Только верхняя половина
            return rect;
        }

        // Вспомогательный метод: рисование текста группы
        private void DrawGroupHeader(Graphics g, Rectangle rect, string text)
        {
            g.FillRectangle(new SolidBrush(dataGridView1.ColumnHeadersDefaultCellStyle.BackColor), rect);
            using (Pen p = new Pen(dataGridView1.GridColor))
            {
                --rect.X;
                g.DrawRectangle(p, rect);
            }
            TextRenderer.DrawText(g, text, dataGridView1.Font, rect, dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                // 1. Путь к рабочему столу и имя файла
                string desktopPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
                string safeName = string.Join("_", dataName.Split(Path.GetInvalidFileNameChars()));
                string filePath = Path.Combine(desktopPath, $"Центильная_таблица_{safeName}.xlsx");
                using (ExcelPackage package = new ExcelPackage())
                {
                    ExcelWorksheet ws = package.Workbook.Worksheets.Add("Результаты");

                    // --- СТРОКА 1: ГЛАВНОЕ НАЗВАНИЕ ---
                    ws.Cells[1, 1, 1, 12].Merge = true;
                    ws.Cells[1, 1].Value = $"Центильная таблица по показателю: {dataName}";
                    ws.Cells[1, 1].Style.Font.Bold = true;
                    ws.Cells[1, 1].Style.Font.Size = 14;
                    ws.Cells[1, 1].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;

                    // --- СТРОКА 2 И 3: ГРУППИРУЮЩИЕ ЗАГОЛОВКИ И "ВОЗРАСТ" ---

                    // Объединяем "Возраст" по вертикали (строки 2 и 3 первого столбца)
                    ws.Cells[2, 1, 3, 1].Merge = true;
                    ws.Cells[2, 1].Value = "Возраст";
                    ws.Cells[2, 1].Style.Font.Bold = true;
                    ws.Cells[2, 1].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                    ws.Cells[2, 1].Style.VerticalAlignment = OfficeOpenXml.Style.ExcelVerticalAlignment.Center;
                    ws.Cells[2, 1].Style.Border.BorderAround(OfficeOpenXml.Style.ExcelBorderStyle.Thin);

                    // Группа "Описательная статистика" (строка 2, столбцы 2-5)
                    ws.Cells[2, 2, 2, 5].Merge = true;
                    ws.Cells[2, 2].Value = "Описательная статистика";
                    ws.Cells[2, 2].Style.Font.Bold = true;
                    ws.Cells[2, 2].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                    ws.Cells[2, 2].Style.Border.BorderAround(OfficeOpenXml.Style.ExcelBorderStyle.Thin);
                    ws.Cells[2, 2].Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                    ws.Cells[2, 2].Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightBlue);

                    // Группа "Центили" (строка 2, столбцы 6-12)
                    ws.Cells[2, 6, 2, 12].Merge = true;
                    ws.Cells[2, 6].Value = "Центили";
                    ws.Cells[2, 6].Style.Font.Bold = true;
                    ws.Cells[2, 6].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                    ws.Cells[2, 6].Style.Border.BorderAround(OfficeOpenXml.Style.ExcelBorderStyle.Thin);
                    ws.Cells[2, 6].Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                    ws.Cells[2, 6].Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGreen);

                    // --- СТРОКА 3: ПОДЗАГОЛОВКИ (n, M, m, sigma...) ---
                    // Начинаем со 2-го столбца (индекс 1), так как 1-й (Возраст) уже объединен
                    for (int i = 1; i < dataGridView1.Columns.Count; i++)
                    {
                        ws.Cells[3, i + 1].Value = dataGridView1.Columns[i].HeaderText;
                        ws.Cells[3, i + 1].Style.Font.Bold = true;
                        ws.Cells[3, i + 1].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                        ws.Cells[3, i + 1].Style.Border.BorderAround(OfficeOpenXml.Style.ExcelBorderStyle.Thin);
                    }

                    // --- СТРОКА 4+: ПЕРЕНОС ДАННЫХ ---
                    for (int r = 0; r < dataGridView1.Rows.Count; r++)
                    {
                        for (int c = 0; c < dataGridView1.Columns.Count; c++)
                        {
                            var cellValue = dataGridView1.Rows[r].Cells[c].Value;
                            if (cellValue != null)
                            {
                                // Сдвиг на 4 (3 строки заголовков + 1)
                                if (double.TryParse(cellValue.ToString(), out double num))
                                    ws.Cells[r + 4, c + 1].Value = num;
                                else
                                    ws.Cells[r + 4, c + 1].Value = cellValue.ToString();

                                // Сетка таблицы
                                ws.Cells[r + 4, c + 1].Style.Border.BorderAround(OfficeOpenXml.Style.ExcelBorderStyle.Thin);
                            }
                        }
                    }

                    // Автоподбор ширины столбцов
                    ws.Cells[ws.Dimension.Address].AutoFitColumns();

                    // Сохранение
                    FileInfo fileInfo = new FileInfo(filePath);
                    package.SaveAs(fileInfo);
                }

                MessageBox.Show($"Файл успешно экспортирован на Рабочий стол!", "Готово", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Произошла ошибка при экспорте: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
