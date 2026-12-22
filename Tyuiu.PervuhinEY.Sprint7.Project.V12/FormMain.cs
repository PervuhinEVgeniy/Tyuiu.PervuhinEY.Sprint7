using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using Tyuiu.PervuhinEY.Sprint7.Project.V12.Lib;

namespace Tyuiu.PervuhinEY.Sprint7.Project.V12
{
    public partial class FormMain : Form
    {
        private DataService ds = new DataService();

        // Menu / Toolbar
        private MenuStrip menuStripMain_PervuhinEY;
        private ToolStrip toolStripMain_PervuhinEY;

        // Grid
        private DataGridView dataGridViewPc_PervuhinEY;

        // Search / Stats / Chart
        private TextBox textBoxSearch_PervuhinEY;
        private Button buttonSearch_PervuhinEY;
        private Label labelStats_PervuhinEY;
        private Chart chartHistogram_PervuhinEY;

        // Buttons
        private Button buttonAdd_PervuhinEY;
        private Button buttonEdit_PervuhinEY;
        private Button buttonDelete_PervuhinEY;
        private Button buttonSave_PervuhinEY;
        private Button buttonLoad_PervuhinEY;

        // Input panel
        private Panel panelInput_PervuhinEY;
        private TextBox textBoxManufacturer_PervuhinEY;
        private TextBox textBoxCpu_PervuhinEY;
        private TextBox textBoxClock_PervuhinEY;
        private TextBox textBoxRam_PervuhinEY;
        private TextBox textBoxHdd_PervuhinEY;
        private DateTimePicker dateTimePickerRelease_PervuhinEY;
        private TextBox textBoxSellerName_PervuhinEY;
        private TextBox textBoxSellerAddress_PervuhinEY;
        private TextBox textBoxSellerPhone_PervuhinEY;
        private TextBox textBoxSellerNote_PervuhinEY;

        public FormMain()
        {
            Text = "Вариант 12 — Персональные ЭВМ (PervuhinEY)";
            Width = 1300;
            Height = 850;
            StartPosition = FormStartPosition.CenterScreen;
            MinimumSize = new Size(1100, 700);

            // 1. Меню и тулбар — сверху
            BuildMenu();
            BuildToolbar();

            // 2. Панель ввода — слева
            BuildInputPanel();

            // 3. Центральная область: таблица сверху, поиск/статистика/график снизу
            BuildCenterArea();

            // 4. События и данные
            BindEvents();
            LoadDefaultData();
        }

        private void BuildMenu()
        {
            menuStripMain_PervuhinEY = new MenuStrip();

            var fileMenu = new ToolStripMenuItem("Файл");
            fileMenu.DropDownItems.Add("Загрузить CSV", null, (s, e) => LoadCsv());
            fileMenu.DropDownItems.Add("Сохранить CSV", null, (s, e) => SaveCsv());
            fileMenu.DropDownItems.Add(new ToolStripSeparator());
            fileMenu.DropDownItems.Add("Выход", null, (s, e) => Close());

            var helpMenu = new ToolStripMenuItem("Справка");
            helpMenu.DropDownItems.Add("О программе", null, (s, e) =>
                MessageBox.Show(
                    "Приложение учета ПЭВМ.\n" +
                    "Вариант 12 — Персональные ЭВМ.\n\n" +
                    "Выполнил студент ТИУ\n" +
                    "Группа: АСОиУБ-26-1\n" +
                    "Первухин Е.Ю.",
                    "О программе",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information));
            helpMenu.DropDownItems.Add("Краткое руководство", null, (s, e) =>
        MessageBox.Show("Добавляйте, редактируйте, ищите, сортируйте и сохраняйте данные в CSV.", "Руководство"));

            menuStripMain_PervuhinEY.Items.Add(fileMenu);
            menuStripMain_PervuhinEY.Items.Add(helpMenu);

            MainMenuStrip = menuStripMain_PervuhinEY;
            Controls.Add(menuStripMain_PervuhinEY);
        }

        private void BuildToolbar()
        {
            toolStripMain_PervuhinEY = new ToolStrip
            {
                GripStyle = ToolStripGripStyle.Hidden,
                Padding = new Padding(5, 2, 5, 2)
            };

            buttonAdd_PervuhinEY = MakeButton("Добавить", (s, e) => AddItem());
            buttonEdit_PervuhinEY = MakeButton("Изменить", (s, e) => EditItem());
            buttonDelete_PervuhinEY = MakeButton("Удалить", (s, e) => DeleteItem());
            buttonSave_PervuhinEY = MakeButton("Сохранить", (s, e) => SaveCsv());
            buttonLoad_PervuhinEY = MakeButton("Загрузить", (s, e) => LoadCsv());

            toolStripMain_PervuhinEY.Items.Add(new ToolStripControlHost(buttonAdd_PervuhinEY));
            toolStripMain_PervuhinEY.Items.Add(new ToolStripControlHost(buttonEdit_PervuhinEY));
            toolStripMain_PervuhinEY.Items.Add(new ToolStripControlHost(buttonDelete_PervuhinEY));
            toolStripMain_PervuhinEY.Items.Add(new ToolStripSeparator());
            toolStripMain_PervuhinEY.Items.Add(new ToolStripControlHost(buttonSave_PervuhinEY));
            toolStripMain_PervuhinEY.Items.Add(new ToolStripControlHost(buttonLoad_PervuhinEY));

            Controls.Add(toolStripMain_PervuhinEY);
        }

        private Button MakeButton(string text, EventHandler onClick)
        {
            var btn = new Button
            {
                Text = text,
                Width = 90,
                Height = 28,
                FlatStyle = FlatStyle.Standard
            };
            btn.Click += onClick;
            return btn;
        }

        private void BuildInputPanel()
        {
            panelInput_PervuhinEY = new Panel
            {
                Dock = DockStyle.Left,
                Width = 320,
                Padding = new Padding(10),
                BorderStyle = BorderStyle.FixedSingle
            };

            // Заголовок панели
            var lblHeader = new Label
            {
                Text = "Ввод данных",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Top = 8,
                Left = 10,
                Width = 290
            };
            panelInput_PervuhinEY.Controls.Add(lblHeader);

            int y = 40;

            void MakeLabel(string text)
            {
                panelInput_PervuhinEY.Controls.Add(new Label
                {
                    Text = text,
                    Top = y,
                    Left = 10,
                    Width = 290,
                    Height = 18
                });
                y += 18;
            }

            TextBox MakeTextBox()
            {
                var tb = new TextBox { Top = y, Left = 10, Width = 280 };
                panelInput_PervuhinEY.Controls.Add(tb);
                y += 30;
                return tb;
            }

            MakeLabel("Фирма-изготовитель:");
            textBoxManufacturer_PervuhinEY = MakeTextBox();

            MakeLabel("Тип процессора:");
            textBoxCpu_PervuhinEY = MakeTextBox();

            MakeLabel("Тактовая частота (ГГц):");
            textBoxClock_PervuhinEY = MakeTextBox();

            MakeLabel("Объем ОЗУ (ГБ):");
            textBoxRam_PervuhinEY = MakeTextBox();

            MakeLabel("Объем жесткого диска (ГБ):");
            textBoxHdd_PervuhinEY = MakeTextBox();

            MakeLabel("Дата выпуска:");
            dateTimePickerRelease_PervuhinEY = new DateTimePicker { Top = y, Left = 10, Width = 280 };
            panelInput_PervuhinEY.Controls.Add(dateTimePickerRelease_PervuhinEY);
            y += 30;

            MakeLabel("Реализатор — наименование:");
            textBoxSellerName_PervuhinEY = MakeTextBox();

            MakeLabel("Адрес:");
            textBoxSellerAddress_PervuhinEY = MakeTextBox();

            MakeLabel("Телефон:");
            textBoxSellerPhone_PervuhinEY = MakeTextBox();

            MakeLabel("Примечание:");
            textBoxSellerNote_PervuhinEY = MakeTextBox();

            Controls.Add(panelInput_PervuhinEY);
        }

        private void BuildCenterArea()
        {
            // Таблица сверху (заполняет верхнюю часть)
            dataGridViewPc_PervuhinEY = new DataGridView
            {
                Dock = DockStyle.Top,
                Height = 280,
                AutoGenerateColumns = true,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AllowUserToAddRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = SystemColors.Window,
                BorderStyle = BorderStyle.FixedSingle
            };
            Controls.Add(dataGridViewPc_PervuhinEY);

            // Нижняя панель: поиск, статистика, график
            var bottomPanel = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(10),
                BackColor = SystemColors.Control
            };

            var lblSearch = new Label { Text = "Поиск:", Top = 12, Left = 10, Width = 50 };
            bottomPanel.Controls.Add(lblSearch);

            textBoxSearch_PervuhinEY = new TextBox { Top = 8, Left = 60, Width = 220 };
            bottomPanel.Controls.Add(textBoxSearch_PervuhinEY);

            buttonSearch_PervuhinEY = new Button { Text = "Найти", Top = 6, Left = 290, Width = 80, Height = 26 };
            bottomPanel.Controls.Add(buttonSearch_PervuhinEY);

            labelStats_PervuhinEY = new Label
            {
                Top = 45,
                Left = 10,
                Width = 450,
                Height = 80,
                Font = new Font("Segoe UI", 9, FontStyle.Regular),
                Text = "Статистика:"
            };
            bottomPanel.Controls.Add(labelStats_PervuhinEY);

            chartHistogram_PervuhinEY = new Chart { Top = 130, Left = 10, Width = 600, Height = 360 };
            chartHistogram_PervuhinEY.ChartAreas.Add(new ChartArea("Main"));
            chartHistogram_PervuhinEY.Series.Add(new Series("RAM")
            {
                ChartType = SeriesChartType.Column,
                IsValueShownAsLabel = true,
                LabelFormat = "0"
            });
            chartHistogram_PervuhinEY.Titles.Add("Объем ОЗУ по процессорам");

            bottomPanel.Controls.Add(chartHistogram_PervuhinEY);

            Controls.Add(bottomPanel);
            // Важно: центральная панель должна занять оставшееся место,
            // но не перекрывать Left-панель (она уже добавлена в Controls)
            bottomPanel.BringToFront();
        }

        private void BindEvents()
        {
            buttonSearch_PervuhinEY.Click += (s, e) => RefreshGrid(ds.Search(textBoxSearch_PervuhinEY.Text));
            dataGridViewPc_PervuhinEY.SelectionChanged += (s, e) =>
            {
                FillInputsFromSelected();
                UpdateChartForSelected();
            };
        }

        private void LoadDefaultData()
        {
            ds.Items.Add(new PcModel
            {
                Manufacturer = "Intel",
                CpuType = "Core i5",
                ClockFrequency = 3.2,
                RamGb = 16,
                HddGb = 512,
                ReleaseDate = new DateTime(2021, 5, 10),
                SellerName = "DNS",
                SellerAddress = "Москва, ул. Ленина, 1",
                SellerPhone = "+7-999-111-22-33",
                SellerNote = "гарантия 2 года"
            });

            ds.Items.Add(new PcModel
            {
                Manufacturer = "AMD",
                CpuType = "Ryzen 7",
                ClockFrequency = 3.8,
                RamGb = 32,
                HddGb = 1024,
                ReleaseDate = new DateTime(2022, 9, 15),
                SellerName = "Ситилинк",
                SellerAddress = "СПб, Невский пр., 10",
                SellerPhone = "+7-999-444-55-66",
                SellerNote = ""
            });

            RefreshGrid(ds.Items);
        }

        private void RefreshGrid(IEnumerable<PcModel> data)
        {
            dataGridViewPc_PervuhinEY.DataSource = null;
            dataGridViewPc_PervuhinEY.DataSource = new List<PcModel>(data);

            labelStats_PervuhinEY.Text =
                $"Количество: {ds.Count}\n" +
                $"Средняя частота: {ds.AverageClock:F2} ГГц\n" +
                $"Средний ОЗУ: {ds.AverageRam:F1} ГБ\n" +
                $"Сумма ОЗУ: {ds.SumRam} ГБ\n" +
                $"Min частота: {ds.MinClock:F2} / Max: {ds.MaxClock:F2}";

            // Перестраиваем график с учетом выбранной строки
            UpdateChartForSelected();
        }

        private void UpdateChartForSelected()
        {
            chartHistogram_PervuhinEY.Series[0].Points.Clear();

            if (dataGridViewPc_PervuhinEY.CurrentRow?.DataBoundItem is PcModel selected)
            {
                // Если строка выбрана — показываем только её
                string label = $"{selected.Manufacturer} {selected.CpuType}";
                chartHistogram_PervuhinEY.Series[0].Points.AddXY(label, selected.RamGb);
            }
            else
            {
                // Если ничего не выбрано — показываем все записи
                foreach (var x in ds.Items)
                {
                    string label = $"{x.Manufacturer} {x.CpuType}";
                    chartHistogram_PervuhinEY.Series[0].Points.AddXY(label, x.RamGb);
                }
            }
        }

        private PcModel ReadInputs()
        {
            try
            {
                return new PcModel
                {
                    Manufacturer = textBoxManufacturer_PervuhinEY.Text,
                    CpuType = textBoxCpu_PervuhinEY.Text,
                    ClockFrequency = double.Parse(textBoxClock_PervuhinEY.Text.Replace(",", "."), CultureInfo.InvariantCulture),
                    RamGb = int.Parse(textBoxRam_PervuhinEY.Text),
                    HddGb = int.Parse(textBoxHdd_PervuhinEY.Text),
                    ReleaseDate = dateTimePickerRelease_PervuhinEY.Value.Date,
                    SellerName = textBoxSellerName_PervuhinEY.Text,
                    SellerAddress = textBoxSellerAddress_PervuhinEY.Text,
                    SellerPhone = textBoxSellerPhone_PervuhinEY.Text,
                    SellerNote = textBoxSellerNote_PervuhinEY.Text
                };
            }
            catch
            {
                MessageBox.Show("Введены неверные данные", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }

        private void AddItem()
        {
            var item = ReadInputs();
            if (item == null) return;
            ds.Add(item);
            RefreshGrid(ds.Items);
        }

        private void EditItem()
        {
            if (dataGridViewPc_PervuhinEY.CurrentRow?.DataBoundItem is PcModel selected)
            {
                var item = ReadInputs();
                if (item == null) return;

                selected.Manufacturer = item.Manufacturer;
                selected.CpuType = item.CpuType;
                selected.ClockFrequency = item.ClockFrequency;
                selected.RamGb = item.RamGb;
                selected.HddGb = item.HddGb;
                selected.ReleaseDate = item.ReleaseDate;
                selected.SellerName = item.SellerName;
                selected.SellerAddress = item.SellerAddress;
                selected.SellerPhone = item.SellerPhone;
                selected.SellerNote = item.SellerNote;

                RefreshGrid(ds.Items);
            }
        }

        private void DeleteItem()
        {
            if (dataGridViewPc_PervuhinEY.CurrentRow?.DataBoundItem is PcModel selected)
            {
                ds.Remove(selected);
                RefreshGrid(ds.Items);
            }
        }

        private void FillInputsFromSelected()
        {
            if (dataGridViewPc_PervuhinEY.CurrentRow?.DataBoundItem is PcModel x)
            {
                textBoxManufacturer_PervuhinEY.Text = x.Manufacturer;
                textBoxCpu_PervuhinEY.Text = x.CpuType;
                textBoxClock_PervuhinEY.Text = x.ClockFrequency.ToString(CultureInfo.InvariantCulture);
                textBoxRam_PervuhinEY.Text = x.RamGb.ToString();
                textBoxHdd_PervuhinEY.Text = x.HddGb.ToString();
                dateTimePickerRelease_PervuhinEY.Value = x.ReleaseDate;
                textBoxSellerName_PervuhinEY.Text = x.SellerName;
                textBoxSellerAddress_PervuhinEY.Text = x.SellerAddress;
                textBoxSellerPhone_PervuhinEY.Text = x.SellerPhone;
                textBoxSellerNote_PervuhinEY.Text = x.SellerNote;
            }
        }

        private void SaveCsv()
        {
            using var sfd = new SaveFileDialog { Filter = "CSV|*.csv", FileName = "data.csv" };
            if (sfd.ShowDialog() == DialogResult.OK)
            {
                ds.SaveToCsv(sfd.FileName);
                MessageBox.Show("Сохранено.");
            }
        }

        private void LoadCsv()
        {
            using var ofd = new OpenFileDialog { Filter = "CSV|*.csv" };
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                ds.LoadFromCsv(ofd.FileName);
                RefreshGrid(ds.Items);
            }
        }
    }
}