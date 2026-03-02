using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Windows.Forms;
using OfficeOpenXml;

namespace Graduate_work
{
    public partial class Main : Form
    {
        // Глобальная переменная для хранения пути к файлу
        private string currentFilePath = "";

        // двумерный массив для хранения данных из таблицы
        private string[,] excelTable;

        // общее количество строк
        private int totalRows = 0;

        // общее количество столбцов
        private int totalColumns = 0;

        // логическая переменная для проверки загрузки файла
        private bool isFileLoaded = false;

        public Main()
        {
            InitializeComponent();
            comboBox1.Enabled = false; // Отключаем при запуске
        }

        // Добавьте этот метод в любое место внутри класса Main
        private void LoadDataFromExcel(string path)
        {
            // Просто вызываем существующий метод открытия файла.
            // Так как путь уже лежит в currentFilePath, программа отработает штатно.
            открытьToolStripMenuItem_Click(null, null);
        }

        private void открытьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Сбрасываем всё перед новой попыткой
            comboBox1.Enabled = false;
            comboBox1.Items.Clear();
            isFileLoaded = false;
            try
            {
                // покажем пользователю openFileDialog и запишем результат пользователя в res
                DialogResult res = openFileDialog1.ShowDialog();

                // если файл выбранный пользователем корректен и был принят
                if (res == DialogResult.OK)
                {
                    // ДОБАВЬТЕ ЭТУ СТРОКУ:
                    currentFilePath = openFileDialog1.FileName;

                    // excelFile представляет наш excel файл
                    using (var excelFile = new ExcelPackage(new FileInfo(openFileDialog1.FileName)))
                    {
                        if (excelFile.Workbook.Worksheets.Count == 0) throw new Exception("Файл не содержит рабочих листов!");

                        // найдем лист с именем "Лист1"
                        // worksheet - это ссылка на найденный рабочий лист в Excel
                        ExcelWorksheet worksheet = excelFile.Workbook.Worksheets.FirstOrDefault(ws => ws.Name == "Лист1");
                        if (worksheet == null) throw new Exception("Лист с именем 'Лист1' не найден!");

                        // получаем общее количество строк и столбцов в нашем листе excel файла
                        totalRows = worksheet.Dimension?.End.Row ?? 0;
                        totalColumns = worksheet.Dimension?.End.Column ?? 0;

                        if (totalRows == 0 || totalColumns == 0) throw new Exception("Лист пустой или не имеет данных!");

                        // временный список для хранения строк
                        List<List<string>> tempTable = new List<List<string>>();

                        // перебираем все строки
                        for (int rowIndex = 1; rowIndex <= totalRows; rowIndex++)
                        {
                            // временный список для текущей строки
                            List<string> row = new List<string>();

                            bool isRowEmpty = true;

                            // перебираем все столбцы в текущей строке
                            for (int colIndex = 1; colIndex <= totalColumns; colIndex++)
                            {
                                // получаем значение ячейки
                                object cellValue = worksheet.Cells[rowIndex, colIndex].Value;

                                // заменяем пустые ячейки на "-"
                                string cellText = cellValue == null ? "-" : cellValue.ToString().Replace('.', ',');

                                // добавляем значение в текущую строку
                                row.Add(cellText);

                                // проверяем, есть ли непустая ячейка
                                if (cellValue != null) isRowEmpty = false;
                            }

                            // добавляем строку в таблицу, если она не пустая
                            if (!isRowEmpty) tempTable.Add(row);
                        }

                        // вычисляем итоговое количество строк и столбцов
                        totalRows = tempTable.Count;
                        totalColumns = tempTable.Max(row => row.Count);

                        // инициализируем массив
                        excelTable = new string[totalRows, totalColumns];

                        // заполняем двумерный массив
                        for (int i = 0; i < totalRows; i++)
                        {
                            for (int j = 0; j < totalColumns; j++)
                            {
                                // заполняем массив, заменяя отсутствующие значения на "-"
                                excelTable[i, j] = j < tempTable[i].Count ? tempTable[i][j] : "-";
                            }
                        }

                        // устанавливаем флаг, что файл был успешно загружен
                        isFileLoaded = true;

                        // Очищаем перед заполнением
                        comboBox1.Items.Clear();

                        // Если 5 и 21 — это индексы в массиве excelTable
                        for (int j = 5; j <= 21; j++)
                        {
                            // Проверяем, не выходим ли за границы реально загруженных данных
                            if (j < totalColumns)
                            {
                                string headerName = excelTable[0, j];

                                if (!string.IsNullOrWhiteSpace(headerName) && headerName != "-")
                                {
                                    comboBox1.Items.Add(headerName);
                                }
                                else
                                {
                                    comboBox1.Items.Add($"Показатель (индекс {j})");
                                }
                            }
                        }

                        MessageBox.Show("Файл успешно загружен! Выберите данные в списке.", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        // устанавливаем флаг, что файл был успешно загружен
                        isFileLoaded = true;

                        // ВКЛЮЧАЕМ ComboBox
                        comboBox1.Enabled = true;

                        // Дополнительно: можно сразу раскрыть его, чтобы подсказать пользователю следующий шаг
                        comboBox1.Focus();
                    }
                }
                // если пользователь не выбрал файл
                else
                {
                    throw new Exception("Файл не выбран!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка!", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // 1. Сначала проверяем, загружен ли файл вообще
            if (!isFileLoaded)
            {
                MessageBox.Show("Пожалуйста, сначала загрузите файл Excel.", "Ошибка!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. Проверяем, выбрано ли что-то в списке
            // Если SelectedIndex равен -1, значит пользователь ничего не выбрал
            if (comboBox1.SelectedIndex == -1)
            {
                MessageBox.Show("Требуется выбрать данные для выгрузки из выпадающего списка!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 3. Теперь, когда мы уверены, что выбор сделан, безопасно извлекаем данные
            int selectedColumnIndex = comboBox1.SelectedIndex + 5;

            // Используем оператор ?. или просто проверку, чтобы быть на 100% уверенными
            string selectedName = comboBox1.SelectedItem?.ToString() ?? "Неизвестный показатель";

            // 4. Открываем форму
            CentileTable formGraphics2 = new CentileTable(excelTable, selectedColumnIndex, selectedName);
            formGraphics2.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            // 1. Проверяем, что файл действительно был открыт ранее
            // Если переменная currentFilePath пуста, значит OpenFileDialog еще не запускали
            if (string.IsNullOrEmpty(currentFilePath))
            {
                MessageBox.Show("Пожалуйста, сначала откройте Excel файл через кнопку загрузки!",
                                "Файл не найден", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. Создаем форму. ВАЖНО: Убедитесь, что в AddLine конструктор принимает string!
            using (AddLine addForm = new AddLine(currentFilePath))
            {
                // 3. Открываем форму как модальное окно
                if (addForm.ShowDialog() == DialogResult.OK)
                {
                    // 4. Если пользователь нажал "Сохранить", обновляем массив excelTable в памяти
                    // Вызываем ваш метод загрузки файла заново, чтобы подтянуть новую строку
                    try
                    {
                        // Используйте то имя метода, которым вы изначально загружали Excel
                        // Например: LoadExcelFile(currentFilePath);

                        // Если метода нет, можно просто вызвать событие нажатия кнопки "Открыть"
                        // Но лучше вызвать именно функцию чтения данных:
                        LoadDataFromExcel(currentFilePath);

                        MessageBox.Show("Таблица успешно обновлена!", "Обновление",
                                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Ошибка при обновлении данных в программе: " + ex.Message);
                    }
                }
            }
        }
    }
}