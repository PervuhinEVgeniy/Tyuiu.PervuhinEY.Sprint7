using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using Tyuiu.PervuhinEY.Sprint7.Project.V12.Lib;

namespace Tyuiu.PervuhinEY.Sprint7.Project.V12
{
    public class FormCompare : Form
    {
        private Label labelInfo_PervuhinEY;
        private Chart chartRam_PervuhinEY;
        private Chart chartVram_PervuhinEY;
        private Chart chartClock_PervuhinEY;
        private Chart chartHdd_PervuhinEY;

        private readonly Color colorHeader_PervuhinEY = Color.FromArgb(52, 73, 94);

        private readonly Color[] palette_PervuhinEY =
        {
            Color.SteelBlue, Color.Orange, Color.ForestGreen, Color.Crimson,
            Color.MediumPurple, Color.DarkGoldenrod, Color.Teal, Color.SaddleBrown
        };

        public FormCompare(List<PcModel> pcs)
        {
            Text = "Сравнение ПК | Первухин Е.Ю.";
            Width = 1250;
            Height = 880;
            StartPosition = FormStartPosition.CenterParent;
            MinimumSize = new Size(1000, 750);
            BackColor = Color.FromArgb(245, 247, 250);
            Font = new Font("Segoe UI", 9, FontStyle.Regular);

            labelInfo_PervuhinEY = new Label
            {
                Dock = DockStyle.Top,
                Height = 110,
                Padding = new Padding(12, 8, 8, 8),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Segoe UI", 9, FontStyle.Regular),
                ForeColor = Color.FromArgb(40, 40, 40),
                Text = string.Join("\n",
                    pcs.Select((x, i) =>
                        $"ПК №{i + 1}: {x.Manufacturer} {x.CpuType} | ОЗУ: {x.RamGb} ГБ | " +
                        $"Частота: {x.ClockFrequency} ГГц | HDD: {x.HddGb} ГБ | " +
                        $"GPU: {x.GpuVendor} {x.GpuModel} ({x.VramGb} ГБ)"))
            };
            Controls.Add(labelInfo_PervuhinEY);

            var mainPanel = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(10),
                BackColor = Color.FromArgb(245, 247, 250)
            };
            Controls.Add(mainPanel);
            mainPanel.BringToFront();

            chartRam_PervuhinEY = CreateCompareChart("Объем ОЗУ, ГБ", 10, 10, 560, 320);
            chartVram_PervuhinEY = CreateCompareChart("Видеопамять, ГБ", 10, 340, 560, 320);
            chartClock_PervuhinEY = CreateCompareChart("Тактовая частота, ГГц", 590, 10, 560, 320);
            chartHdd_PervuhinEY = CreateCompareChart("Объем HDD, ГБ", 590, 340, 560, 320);

            FillCompareChart(chartRam_PervuhinEY, pcs, x => x.RamGb);
            FillCompareChart(chartVram_PervuhinEY, pcs, x => x.VramGb);
            FillCompareChart(chartClock_PervuhinEY, pcs, x => x.ClockFrequency);
            FillCompareChart(chartHdd_PervuhinEY, pcs, x => x.HddGb);

            mainPanel.Controls.Add(chartRam_PervuhinEY);
            mainPanel.Controls.Add(chartVram_PervuhinEY);
            mainPanel.Controls.Add(chartClock_PervuhinEY);
            mainPanel.Controls.Add(chartHdd_PervuhinEY);
        }

        private Chart CreateCompareChart(string title, int left, int top, int width, int height)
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
            area.AxisX.Interval = 1;
            area.AxisX.MajorGrid.Enabled = false;
            area.AxisY.MajorGrid.LineColor = Color.LightGray;
            area.AxisY.IsStartedFromZero = true;
            area.AxisX.LabelStyle.Font = new Font("Segoe UI", 8, FontStyle.Bold);
            chart.ChartAreas.Add(area);

            chart.Titles.Add(new Title(title, Docking.Top, new Font("Segoe UI", 10, FontStyle.Bold), colorHeader_PervuhinEY));

            var series = new Series("Data")
            {
                ChartType = SeriesChartType.Column,
                IsValueShownAsLabel = true,
                LabelFormat = "0.##",
                Font = new Font("Segoe UI", 8, FontStyle.Bold),
                SmartLabelStyle = new SmartLabelStyle
                {
                    Enabled = true,
                    AllowOutsidePlotArea = LabelOutsidePlotAreaStyle.Yes,
                    CalloutStyle = LabelCalloutStyle.None,
                    MaxMovingDistance = 30,
                    MinMovingDistance = 10
                }
            };
            chart.Series.Add(series);

            return chart;
        }

        private void FillCompareChart(Chart chart, List<PcModel> pcs, Func<PcModel, double> selector)
        {
            var series = chart.Series[0];
            series.Points.Clear();

            var area = chart.ChartAreas[0];
            area.AxisX.CustomLabels.Clear();

            double maxValue = 0;

            for (int i = 0; i < pcs.Count; i++)
            {
                double value = selector(pcs[i]);
                if (value > maxValue) maxValue = value;

                var point = series.Points.AddXY(i + 0.5, value);
                series.Points[point].Color = palette_PervuhinEY[i % palette_PervuhinEY.Length];
                series.Points[point].Label = value.ToString("0.##");

                area.AxisX.CustomLabels.Add(i, i + 1, $"№{i + 1}");
            }

            area.AxisX.Minimum = 0;
            area.AxisX.Maximum = pcs.Count;
            area.AxisX.Interval = 1;

            if (maxValue <= 0) maxValue = 1;
            area.AxisY.Maximum = maxValue * 1.35;
        }
    }
}