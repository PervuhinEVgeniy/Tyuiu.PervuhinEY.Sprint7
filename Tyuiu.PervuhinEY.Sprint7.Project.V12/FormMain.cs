using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using Tyuiu.PervuhinEY.Sprint7.Project.V12.Lib;

namespace Tyuiu.PervuhinEY.Sprint7.Project.V12
{
    public partial class FormMain : Form
    {
        private DataService ds = new DataService();

        private MenuStrip menuStripMain_PervuhinEY;
        private ToolStrip toolStripMain_PervuhinEY;

        private DataGridView dataGridViewPc_PervuhinEY;

        private TextBox textBoxSearch_PervuhinEY;
        private Button buttonSearch_PervuhinEY;
        private Label labelStats_PervuhinEY;
        private Chart chartHistogram_PervuhinEY;
        private Chart chartClock_PervuhinEY;
        private Chart chartHdd_PervuhinEY;
        private Chart chartVram_PervuhinEY;

        private Button buttonAdd_PervuhinEY;
        private Button buttonEdit_PervuhinEY;
        private Button buttonDelete_PervuhinEY;
        private Button buttonSave_PervuhinEY;
        private Button buttonLoad_PervuhinEY;
        private Button buttonAddToCompare_PervuhinEY;
        private Button buttonClearCompare_PervuhinEY;
        private Button buttonCompare_PervuhinEY;

        private Panel panelInput_PervuhinEY;
        private TextBox textBoxManufacturer_PervuhinEY;
        private TextBox textBoxCpu_PervuhinEY;
        private TextBox textBoxClock_PervuhinEY;
        private TextBox textBoxRam_PervuhinEY;
        private TextBox textBoxHdd_PervuhinEY;
        private TextBox textBoxGpuVendor_PervuhinEY;
        private TextBox textBoxGpuModel_PervuhinEY;
        private TextBox textBoxVram_PervuhinEY;
        private DateTimePicker dateTimePickerRelease_PervuhinEY;
        private TextBox textBoxSellerName_PervuhinEY;
        private TextBox textBoxSellerAddress_PervuhinEY;
        private TextBox textBoxSellerPhone_PervuhinEY;
        private TextBox textBoxSellerNote_PervuhinEY;

        private List<PcModel> compareList_PervuhinEY = new List<PcModel>();
        private Label labelCompareInfo_PervuhinEY;

        private readonly Color colorBg_PervuhinEY = Color.FromArgb(245, 247, 250);
        private readonly Color colorHeader_PervuhinEY = Color.FromArgb(52, 73, 94);
        private readonly Color colorButton_PervuhinEY = Color.FromArgb(70, 130, 180);
        private readonly Color colorButtonHover_PervuhinEY = Color.FromArgb(100, 149, 237);

        public FormMain()
        {
            Text = "Вариант 12 — Персональные ЭВМ | Первухин Е.Ю., АСОиУБ-26-1";
            Width = 1600;
            Height = 950;
            StartPosition = FormStartPosition.CenterScreen;
            MinimumSize = new Size(1200, 750);
            BackColor = colorBg_PervuhinEY;
            Font = new Font("Segoe UI", 9, FontStyle.Regular);

            BuildMenu();
            BuildToolbar();
            BuildCompareInfo();
            BuildInputPanel();
            BuildCenterArea();

            BindEvents();
            LoadDefaultData();
        }

        private void BuildMenu()
        {
            menuStripMain_PervuhinEY = new MenuStrip
            {
                BackColor = Color.White,
                ForeColor = Color.FromArgb(40, 40, 40),
                Padding = new Padding(5)
            };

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
                MessageBox.Show(
                    "КРАТКОЕ РУКОВОДСТВО ПОЛЬЗОВАТЕЛЯ\n" +
                    "========================================\n\n" +
                    "1. ПРОСМОТР ДАННЫХ\n" +
                    "   • Все записи отображаются в таблице в верхней части окна, каждая строка пронумерована.\n" +
                    "   • При выборе строки её данные автоматически подставляются в поля ввода слева,\n" +
                    "     а графики внизу перестраиваются под выбранный ПК.\n\n" +
                    "2. ДОБАВЛЕНИЕ ЗАПИСИ\n" +
                    "   • Заполните поля ввода слева и нажмите «Добавить» — запись появится в таблице.\n" +
                    "   • Если ввести буквы в числовые поля — программа выдаст сообщение об ошибке.\n\n" +
                    "3. ИЗМЕНЕНИЕ И УДАЛЕНИЕ\n" +
                    "   • Выберите строку, измените поля слева и нажмите «Изменить».\n" +
                    "   • Для удаления выберите строку и нажмите «Удалить».\n\n" +
                    "4. ПОИСК\n" +
                    "   • Введите текст в поле «Поиск» и нажмите «Найти».\n\n" +
                    "5. СРАВНЕНИЕ НЕСКОЛЬКИХ ПК\n" +
                    "   • Выделите ПК в таблице и нажмите «В сравнение».\n" +
                    "   • В таблице появится зелёный флажок «☑» в столбце «В сравнении».\n" +
                    "   • ПК нумеруются по порядку добавления (№1, №2, №3...).\n" +
                    "   • Нажмите «Сравнить» — откроется окно с диаграммами ОЗУ, частоты, HDD и видеопамяти.\n" +
                    "   • Кнопка «Очистить» сбрасывает все флажки сравнения.\n\n" +
                    "6. СОХРАНЕНИЕ И ЗАГРУЗКА (CSV)\n" +
                    "   • «Файл → Сохранить CSV» / «Файл → Загрузить CSV».\n\n" +
                    "Автор: Первухин Е.Ю., группа АСОиУБ-26-1, ТИУ.",
                    "Краткое руководство",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information));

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
                Padding = new Padding(5, 2, 5, 2),
                BackColor = Color.White,
                ImageScalingSize = new Size(24, 24)
            };

            buttonAdd_PervuhinEY = MakeButton("➕ Добавить", (s, e) => AddItem());
            buttonEdit_PervuhinEY = MakeButton("✏ Изменить", (s, e) => EditItem());
            buttonDelete_PervuhinEY = MakeButton("🗑 Удалить", (s, e) => DeleteItem());
            buttonSave_PervuhinEY = MakeButton("💾 Сохранить", (s, e) => SaveCsv());
            buttonLoad_PervuhinEY = MakeButton("📂 Загрузить", (s, e) => LoadCsv());
            buttonAddToCompare_PervuhinEY = MakeButton("⭐ В сравнение", (s, e) => AddToCompare());
            buttonClearCompare_PervuhinEY = MakeButton("🧹 Очистить", (s, e) => ClearCompare());
            buttonCompare_PervuhinEY = MakeButton("📊 Сравнить", (s, e) => CompareSelected());

            toolStripMain_PervuhinEY.Items.Add(new ToolStripControlHost(buttonAdd_PervuhinEY));
            toolStripMain_PervuhinEY.Items.Add(new ToolStripControlHost(buttonEdit_PervuhinEY));
            toolStripMain_PervuhinEY.Items.Add(new ToolStripControlHost(buttonDelete_PervuhinEY));
            toolStripMain_PervuhinEY.Items.Add(new ToolStripSeparator());
            toolStripMain_PervuhinEY.Items.Add(new ToolStripControlHost(buttonSave_PervuhinEY));
            toolStripMain_PervuhinEY.Items.Add(new ToolStripControlHost(buttonLoad_PervuhinEY));
            toolStripMain_PervuhinEY.Items.Add(new ToolStripSeparator());
            toolStripMain_PervuhinEY.Items.Add(new ToolStripControlHost(buttonAddToCompare_PervuhinEY));
            toolStripMain_PervuhinEY.Items.Add(new ToolStripControlHost(buttonClearCompare_PervuhinEY));
            toolStripMain_PervuhinEY.Items.Add(new ToolStripControlHost(buttonCompare_PervuhinEY));

            Controls.Add(toolStripMain_PervuhinEY);
        }

        private Button MakeButton(string text, EventHandler onClick)
        {
            var btn = new Button
            {
                Text = text,
                Width = 135,
                Height = 32,
                FlatStyle = FlatStyle.Flat,
                BackColor = colorButton_PervuhinEY,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Margin = new Padding(3, 2, 3, 2)
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = colorButtonHover_PervuhinEY;
            btn.Click += onClick;
            return btn;
        }

        private void BuildCompareInfo()
        {
            labelCompareInfo_PervuhinEY = new Label
            {
                Dock = DockStyle.Top,
                Height = 34,
                BackColor = Color.FromArgb(255, 243, 205),
                BorderStyle = BorderStyle.FixedSingle,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(12, 0, 0, 0),
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = Color.FromArgb(80, 60, 0),
                Text = "⭐ Список сравнения пуст. Выделите ПК в таблице и нажмите «В сравнение»."
            };
            Controls.Add(labelCompareInfo_PervuhinEY);
        }

        private void BuildInputPanel()
        {
            panelInput_PervuhinEY = new Panel
            {
                Dock = DockStyle.Left,
                Width = 330,
                Padding = new Padding(10),
                BorderStyle = BorderStyle.FixedSingle,
                AutoScroll = true,
                BackColor = Color.White
            };

            var lblHeader = new Label
            {
                Text = "📝 Ввод данных",
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = colorHeader_PervuhinEY,
                Top = 8,
                Left = 10,
                Width = 300
            };
            panelInput_PervuhinEY.Controls.Add(lblHeader);

            int y = 45;

            void MakeLabel(string text)
            {
                panelInput_PervuhinEY.Controls.Add(new Label
                {
                    Text = text,
                    Top = y,
                    Left = 10,
                    Width = 300,
                    Height = 18,
                    ForeColor = Color.FromArgb(60, 60, 60)
                });
                y += 18;
            }

            TextBox MakeTextBox()
            {
                var tb = new TextBox
                {
                    Top = y,
                    Left = 10,
                    Width = 300,
                    BorderStyle = BorderStyle.FixedSingle,
                    BackColor = Color.FromArgb(250, 250, 250)
                };
                panelInput_PervuhinEY.Controls.Add(tb);
                y += 30;
                return tb;
            }

            MakeLabel("Фирма-изготовитель ПК:");
            textBoxManufacturer_PervuhinEY = MakeTextBox();

            MakeLabel("Модель процессора:");
            textBoxCpu_PervuhinEY = MakeTextBox();

            MakeLabel("Тактовая частота (ГГц):");
            textBoxClock_PervuhinEY = MakeTextBox();

            MakeLabel("Объем ОЗУ (ГБ):");
            textBoxRam_PervuhinEY = MakeTextBox();

            MakeLabel("Объем жесткого диска (ГБ):");
            textBoxHdd_PervuhinEY = MakeTextBox();

            MakeLabel("Производитель GPU:");
            textBoxGpuVendor_PervuhinEY = MakeTextBox();

            MakeLabel("Модель видеокарты:");
            textBoxGpuModel_PervuhinEY = MakeTextBox();

            MakeLabel("Видеопамять (ГБ):");
            textBoxVram_PervuhinEY = MakeTextBox();

            MakeLabel("Дата выпуска:");
            dateTimePickerRelease_PervuhinEY = new DateTimePicker { Top = y, Left = 10, Width = 300 };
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
            dataGridViewPc_PervuhinEY = new DataGridView
            {
                Dock = DockStyle.Top,
                Height = 250,
                AutoGenerateColumns = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AllowUserToAddRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                EnableHeadersVisualStyles = false,
                ColumnHeadersHeight = 34,
                RowTemplate = { Height = 28 }
            };

            dataGridViewPc_PervuhinEY.ColumnHeadersDefaultCellStyle.BackColor = colorHeader_PervuhinEY;
            dataGridViewPc_PervuhinEY.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dataGridViewPc_PervuhinEY.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            dataGridViewPc_PervuhinEY.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(240, 245, 255);
            dataGridViewPc_PervuhinEY.DefaultCellStyle.SelectionBackColor = Color.FromArgb(100, 149, 237);
            dataGridViewPc_PervuhinEY.DefaultCellStyle.SelectionForeColor = Color.White;

            dataGridViewPc_PervuhinEY.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Number",
                HeaderText = "№",
                Width = 40,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.None
            });

            dataGridViewPc_PervuhinEY.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "CompareFlag",
                HeaderText = "В сравнении",
                Width = 110,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Alignment = DataGridViewContentAlignment.MiddleCenter,
                    Font = new Font("Segoe UI", 12, FontStyle.Bold),
                    ForeColor = Color.ForestGreen
                }
            });

            dataGridViewPc_PervuhinEY.Columns.Add(new DataGridViewTextBoxColumn { Name = "Manufacturer", HeaderText = "Фирма-изготовитель", DataPropertyName = "Manufacturer" });
            dataGridViewPc_PervuhinEY.Columns.Add(new DataGridViewTextBoxColumn { Name = "CpuType", HeaderText = "Тип процессора", DataPropertyName = "CpuType" });
            dataGridViewPc_PervuhinEY.Columns.Add(new DataGridViewTextBoxColumn { Name = "ClockFrequency", HeaderText = "Тактовая частота, ГГц", DataPropertyName = "ClockFrequency" });
            dataGridViewPc_PervuhinEY.Columns.Add(new DataGridViewTextBoxColumn { Name = "RamGb", HeaderText = "Объем ОЗУ, ГБ", DataPropertyName = "RamGb" });
            dataGridViewPc_PervuhinEY.Columns.Add(new DataGridViewTextBoxColumn { Name = "HddGb", HeaderText = "Объем HDD, ГБ", DataPropertyName = "HddGb" });
            dataGridViewPc_PervuhinEY.Columns.Add(new DataGridViewTextBoxColumn { Name = "GpuVendor", HeaderText = "Производитель GPU", DataPropertyName = "GpuVendor" });
            dataGridViewPc_PervuhinEY.Columns.Add(new DataGridViewTextBoxColumn { Name = "GpuModel", HeaderText = "Модель видеокарты", DataPropertyName = "GpuModel" });
            dataGridViewPc_PervuhinEY.Columns.Add(new DataGridViewTextBoxColumn { Name = "VramGb", HeaderText = "Видеопамять, ГБ", DataPropertyName = "VramGb" });
            dataGridViewPc_PervuhinEY.Columns.Add(new DataGridViewTextBoxColumn { Name = "ReleaseDate", HeaderText = "Дата выпуска", DataPropertyName = "ReleaseDate" });
            dataGridViewPc_PervuhinEY.Columns.Add(new DataGridViewTextBoxColumn { Name = "SellerName", HeaderText = "Реализатор", DataPropertyName = "SellerName" });
            dataGridViewPc_PervuhinEY.Columns.Add(new DataGridViewTextBoxColumn { Name = "SellerAddress", HeaderText = "Адрес", DataPropertyName = "SellerAddress" });
            dataGridViewPc_PervuhinEY.Columns.Add(new DataGridViewTextBoxColumn { Name = "SellerPhone", HeaderText = "Телефон", DataPropertyName = "SellerPhone" });
            dataGridViewPc_PervuhinEY.Columns.Add(new DataGridViewTextBoxColumn { Name = "SellerNote", HeaderText = "Примечание", DataPropertyName = "SellerNote" });

            Controls.Add(dataGridViewPc_PervuhinEY);

            var bottomPanel = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(10),
                BackColor = colorBg_PervuhinEY
            };

            var lblSearch = new Label { Text = "🔍 Поиск:", Top = 14, Left = 10, Width = 70, Font = new Font("Segoe UI", 9, FontStyle.Bold) };
            bottomPanel.Controls.Add(lblSearch);

            textBoxSearch_PervuhinEY = new TextBox { Top = 10, Left = 80, Width = 220 };
            bottomPanel.Controls.Add(textBoxSearch_PervuhinEY);

            buttonSearch_PervuhinEY = new Button
            {
                Text = "Найти",
                Top = 8,
                Left = 310,
                Width = 80,
                Height = 28,
                FlatStyle = FlatStyle.Flat,
                BackColor = colorButton_PervuhinEY,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            buttonSearch_PervuhinEY.FlatAppearance.BorderSize = 0;
            buttonSearch_PervuhinEY.FlatAppearance.MouseOverBackColor = colorButtonHover_PervuhinEY;
            bottomPanel.Controls.Add(buttonSearch_PervuhinEY);

            labelStats_PervuhinEY = new Label
            {
                Top = 48,
                Left = 10,
                Width = 450,
                Height = 90,
                Font = new Font("Segoe UI", 9, FontStyle.Regular),
                ForeColor = Color.FromArgb(40, 40, 40),
                Text = "Статистика:"
            };
            bottomPanel.Controls.Add(labelStats_PervuhinEY);

            chartHistogram_PervuhinEY = CreateChart("Объем ОЗУ, ГБ", 10, 140, 450, 230, Color.SteelBlue);
            bottomPanel.Controls.Add(chartHistogram_PervuhinEY);

            chartClock_PervuhinEY = CreateChart("Тактовая частота, ГГц", 470, 140, 450, 230, Color.ForestGreen);
            bottomPanel.Controls.Add(chartClock_PervuhinEY);

            chartHdd_PervuhinEY = CreateChart("Объем HDD, ГБ", 10, 380, 450, 230, Color.DarkOrange);
            bottomPanel.Controls.Add(chartHdd_PervuhinEY);

            chartVram_PervuhinEY = CreateChart("Видеопамять, ГБ", 470, 380, 450, 230, Color.MediumPurple);
            bottomPanel.Controls.Add(chartVram_PervuhinEY);

            Controls.Add(bottomPanel);
            bottomPanel.BringToFront();
        }

        private Chart CreateChart(string title, int left, int top, int width, int height, Color color)
        {
            var chart = new Chart
            {
                Left = left,
                Top = top,
                Width = width,
                Height = height,
                BackColor = Color.White
            };

            var area = new ChartArea("Main");
            area.AxisX.LabelStyle.Angle = -45;
            area.AxisX.Interval = 1;
            area.AxisX.MajorGrid.Enabled = false;
            area.AxisY.MajorGrid.LineColor = Color.LightGray;
            area.AxisY.IsStartedFromZero = true;
            chart.ChartAreas.Add(area);

            var series = new Series("Data")
            {
                ChartType = SeriesChartType.Column,
                IsValueShownAsLabel = true,
                LabelFormat = "0.##",
                Color = color,
                Font = new Font("Segoe UI", 8, FontStyle.Bold),
                SmartLabelStyle = new SmartLabelStyle
                {
                    Enabled = true,
                    AllowOutsidePlotArea = LabelOutsidePlotAreaStyle.Yes,
                    CalloutStyle = LabelCalloutStyle.Underlined,
                    MaxMovingDistance = 20,
                    MinMovingDistance = 5
                }
            };
            chart.Series.Add(series);
            chart.Titles.Add(new Title(title, Docking.Top, new Font("Segoe UI", 10, FontStyle.Bold), colorHeader_PervuhinEY));

            return chart;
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
                Manufacturer = "Acer",
                CpuType = "Core i5",
                ClockFrequency = 3.2,
                RamGb = 16,
                HddGb = 512,
                GpuVendor = "NVIDIA",
                GpuModel = "RTX 4060",
                VramGb = 8,
                ReleaseDate = new DateTime(2021, 5, 10),
                SellerName = "DNS",
                SellerAddress = "Москва, ул. Ленина, 1",
                SellerPhone = "+7-999-111-22-33",
                SellerNote = "гарантия 2 года"
            });

            ds.Items.Add(new PcModel
            {
                Manufacturer = "ASUS",
                CpuType = "Ryzen 7",
                ClockFrequency = 3.8,
                RamGb = 32,
                HddGb = 1024,
                GpuVendor = "AMD",
                GpuModel = "RX 7600",
                VramGb = 8,
                ReleaseDate = new DateTime(2022, 9, 15),
                SellerName = "Ситилинк",
                SellerAddress = "СПб, Невский пр., 10",
                SellerPhone = "+7-999-444-55-66",
                SellerNote = ""
            });

            ds.Items.Add(new PcModel
            {
                Manufacturer = "Acer",
                CpuType = "Core i3",
                ClockFrequency = 2.3,
                RamGb = 8,
                HddGb = 256,
                GpuVendor = "NVIDIA",
                GpuModel = "GTX 1050",
                VramGb = 2,
                ReleaseDate = new DateTime(2021, 5, 10),
                SellerName = "DNS",
                SellerAddress = "Москва, ул. Ленина, 1",
                SellerPhone = "+7-999-111-22-33",
                SellerNote = ""
            });

            RefreshGrid(ds.Items);
        }

        private void RefreshGrid(IEnumerable<PcModel> data)
        {
            var list = new List<PcModel>(data);

            dataGridViewPc_PervuhinEY.Rows.Clear();
            for (int i = 0; i < list.Count; i++)
            {
                int rowIndex = dataGridViewPc_PervuhinEY.Rows.Add();
                var row = dataGridViewPc_PervuhinEY.Rows[rowIndex];
                row.Cells["Number"].Value = (i + 1).ToString();
                row.Cells["CompareFlag"].Value = compareList_PervuhinEY.Contains(list[i]) ? "☑" : "☐";
                row.Cells["Manufacturer"].Value = list[i].Manufacturer;
                row.Cells["CpuType"].Value = list[i].CpuType;
                row.Cells["ClockFrequency"].Value = list[i].ClockFrequency;
                row.Cells["RamGb"].Value = list[i].RamGb;
                row.Cells["HddGb"].Value = list[i].HddGb;
                row.Cells["GpuVendor"].Value = list[i].GpuVendor;
                row.Cells["GpuModel"].Value = list[i].GpuModel;
                row.Cells["VramGb"].Value = list[i].VramGb;
                row.Cells["ReleaseDate"].Value = list[i].ReleaseDate.ToShortDateString();
                row.Cells["SellerName"].Value = list[i].SellerName;
                row.Cells["SellerAddress"].Value = list[i].SellerAddress;
                row.Cells["SellerPhone"].Value = list[i].SellerPhone;
                row.Cells["SellerNote"].Value = list[i].SellerNote;
                row.Tag = list[i];
            }

            labelStats_PervuhinEY.Text =
                $"📊 Количество: {ds.Count}\n" +
                $"⚡ Средняя частота: {ds.AverageClock:F2} ГГц\n" +
                $"🧠 Средний ОЗУ: {ds.AverageRam:F1} ГБ\n" +
                $"💾 Сумма ОЗУ: {ds.SumRam} ГБ\n" +
                $"🎮 Средняя видеопамять: {ds.AverageVram:F1} ГБ\n" +
                $"📈 Min частота: {ds.MinClock:F2} / Max: {ds.MaxClock:F2}";

            UpdateChartForSelected();
        }

        private void UpdateCompareFlags()
        {
            foreach (DataGridViewRow row in dataGridViewPc_PervuhinEY.Rows)
            {
                if (row.Tag is PcModel model)
                {
                    row.Cells["CompareFlag"].Value = compareList_PervuhinEY.Contains(model) ? "☑" : "☐";
                }
            }
        }

        private PcModel GetSelectedModel()
        {
            if (dataGridViewPc_PervuhinEY.CurrentRow?.Tag is PcModel model)
                return model;
            return null;
        }

        private void UpdateChartForSelected()
        {
            chartHistogram_PervuhinEY.Series[0].Points.Clear();
            chartClock_PervuhinEY.Series[0].Points.Clear();
            chartHdd_PervuhinEY.Series[0].Points.Clear();
            chartVram_PervuhinEY.Series[0].Points.Clear();

            var selected = GetSelectedModel();
            if (selected != null)
            {
                int number = dataGridViewPc_PervuhinEY.CurrentRow.Index + 1;
                string pcLabel = $"№{number} {selected.Manufacturer}";
                string cpuLabel = $"№{number} {selected.CpuType}";
                string gpuLabel = $"№{number} {selected.GpuVendor} {selected.GpuModel} ({selected.VramGb} ГБ)";

                chartHistogram_PervuhinEY.Series[0].Points.AddXY(pcLabel, selected.RamGb);
                chartClock_PervuhinEY.Series[0].Points.AddXY(cpuLabel, selected.ClockFrequency);
                chartHdd_PervuhinEY.Series[0].Points.AddXY(pcLabel, selected.HddGb);
                chartVram_PervuhinEY.Series[0].Points.AddXY(gpuLabel, selected.VramGb);

                SetAxisMax(chartHistogram_PervuhinEY, selected.RamGb);
                SetAxisMax(chartClock_PervuhinEY, selected.ClockFrequency);
                SetAxisMax(chartHdd_PervuhinEY, selected.HddGb);
                SetAxisMax(chartVram_PervuhinEY, selected.VramGb);
            }
            else
            {
                for (int i = 0; i < ds.Items.Count; i++)
                {
                    var x = ds.Items[i];
                    int number = i + 1;

                    string pcLabel = $"№{number} {x.Manufacturer}";
                    string cpuLabel = $"№{number} {x.CpuType}";
                    string gpuLabel = $"№{number} {x.GpuVendor} {x.GpuModel} ({x.VramGb} ГБ)";

                    chartHistogram_PervuhinEY.Series[0].Points.AddXY(pcLabel, x.RamGb);
                    chartClock_PervuhinEY.Series[0].Points.AddXY(cpuLabel, x.ClockFrequency);
                    chartHdd_PervuhinEY.Series[0].Points.AddXY(pcLabel, x.HddGb);
                    chartVram_PervuhinEY.Series[0].Points.AddXY(gpuLabel, x.VramGb);
                }

                SetAxisMax(chartHistogram_PervuhinEY, ds.Items.Any() ? ds.Items.Max(x => x.RamGb) : 1);
                SetAxisMax(chartClock_PervuhinEY, ds.Items.Any() ? ds.Items.Max(x => x.ClockFrequency) : 1);
                SetAxisMax(chartHdd_PervuhinEY, ds.Items.Any() ? ds.Items.Max(x => x.HddGb) : 1);
                SetAxisMax(chartVram_PervuhinEY, ds.Items.Any() ? ds.Items.Max(x => x.VramGb) : 1);
            }
        }

        private void SetAxisMax(Chart chart, double maxValue)
        {
            if (maxValue <= 0) maxValue = 1;
            chart.ChartAreas[0].AxisY.Maximum = maxValue * 1.35;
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
                    GpuVendor = textBoxGpuVendor_PervuhinEY.Text,
                    GpuModel = textBoxGpuModel_PervuhinEY.Text,
                    VramGb = int.Parse(textBoxVram_PervuhinEY.Text),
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
            var selected = GetSelectedModel();
            if (selected != null)
            {
                var item = ReadInputs();
                if (item == null) return;

                selected.Manufacturer = item.Manufacturer;
                selected.CpuType = item.CpuType;
                selected.ClockFrequency = item.ClockFrequency;
                selected.RamGb = item.RamGb;
                selected.HddGb = item.HddGb;
                selected.GpuVendor = item.GpuVendor;
                selected.GpuModel = item.GpuModel;
                selected.VramGb = item.VramGb;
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
            var selected = GetSelectedModel();
            if (selected != null)
            {
                ds.Remove(selected);
                compareList_PervuhinEY.Remove(selected);
                UpdateCompareLabel();
                RefreshGrid(ds.Items);
            }
        }

        private void FillInputsFromSelected()
        {
            var x = GetSelectedModel();
            if (x != null)
            {
                textBoxManufacturer_PervuhinEY.Text = x.Manufacturer;
                textBoxCpu_PervuhinEY.Text = x.CpuType;
                textBoxClock_PervuhinEY.Text = x.ClockFrequency.ToString(CultureInfo.InvariantCulture);
                textBoxRam_PervuhinEY.Text = x.RamGb.ToString();
                textBoxHdd_PervuhinEY.Text = x.HddGb.ToString();
                textBoxGpuVendor_PervuhinEY.Text = x.GpuVendor;
                textBoxGpuModel_PervuhinEY.Text = x.GpuModel;
                textBoxVram_PervuhinEY.Text = x.VramGb.ToString();
                dateTimePickerRelease_PervuhinEY.Value = x.ReleaseDate;
                textBoxSellerName_PervuhinEY.Text = x.SellerName;
                textBoxSellerAddress_PervuhinEY.Text = x.SellerAddress;
                textBoxSellerPhone_PervuhinEY.Text = x.SellerPhone;
                textBoxSellerNote_PervuhinEY.Text = x.SellerNote;
            }
        }

        private void AddToCompare()
        {
            var selected = GetSelectedModel();
            if (selected != null)
            {
                if (!compareList_PervuhinEY.Contains(selected))
                {
                    compareList_PervuhinEY.Add(selected);
                    UpdateCompareLabel();
                    UpdateCompareFlags();
                }
                else
                {
                    MessageBox.Show("Этот ПК уже в списке сравнения.", "Сравнение",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            else
            {
                MessageBox.Show("Выберите строку для добавления в сравнение.", "Сравнение",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void ClearCompare()
        {
            compareList_PervuhinEY.Clear();
            UpdateCompareLabel();
            UpdateCompareFlags();
        }

        private void UpdateCompareLabel()
        {
            if (compareList_PervuhinEY.Count == 0)
            {
                labelCompareInfo_PervuhinEY.Text =
                    "⭐ Список сравнения пуст. Выделите ПК в таблице и нажмите «В сравнение».";
                labelCompareInfo_PervuhinEY.BackColor = Color.FromArgb(255, 243, 205);
                labelCompareInfo_PervuhinEY.ForeColor = Color.FromArgb(80, 60, 0);
                return;
            }

            var names = compareList_PervuhinEY
                .Select((x, i) => $"ПК №{i + 1}: {x.Manufacturer} {x.CpuType}")
                .ToList();

            labelCompareInfo_PervuhinEY.Text =
                $"⭐ В сравнении ({compareList_PervuhinEY.Count}): " + string.Join("  |  ", names);

            if (compareList_PervuhinEY.Count >= 2)
            {
                labelCompareInfo_PervuhinEY.BackColor = Color.FromArgb(212, 237, 218);
                labelCompareInfo_PervuhinEY.ForeColor = Color.FromArgb(25, 90, 50);
            }
            else
            {
                labelCompareInfo_PervuhinEY.BackColor = Color.FromArgb(255, 243, 205);
                labelCompareInfo_PervuhinEY.ForeColor = Color.FromArgb(80, 60, 0);
            }
        }

        private void CompareSelected()
        {
            if (compareList_PervuhinEY.Count < 2)
            {
                MessageBox.Show("Для сравнения нужно добавить минимум 2 ПК.",
                    "Сравнение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var form = new FormCompare(compareList_PervuhinEY);
            form.ShowDialog(this);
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