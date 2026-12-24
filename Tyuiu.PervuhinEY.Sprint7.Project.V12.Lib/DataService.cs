using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Linq;

namespace Tyuiu.PervuhinEY.Sprint7.Project.V12.Lib
{
    public class PcModel
    {
        [DisplayName("Фирма-изготовитель")]
        public string Manufacturer { get; set; }

        [DisplayName("Тип процессора")]
        public string CpuType { get; set; }

        [DisplayName("Тактовая частота, ГГц")]
        public double ClockFrequency { get; set; }

        [DisplayName("Объем ОЗУ, ГБ")]
        public int RamGb { get; set; }

        [DisplayName("Объем HDD, ГБ")]
        public int HddGb { get; set; }

        [DisplayName("Производитель GPU")]
        public string GpuVendor { get; set; }

        [DisplayName("Модель видеокарты")]
        public string GpuModel { get; set; }

        [DisplayName("Видеопамять, ГБ")]
        public int VramGb { get; set; }

        [DisplayName("Дата выпуска")]
        public DateTime ReleaseDate { get; set; }

        [DisplayName("Реализатор")]
        public string SellerName { get; set; }

        [DisplayName("Адрес")]
        public string SellerAddress { get; set; }

        [DisplayName("Телефон")]
        public string SellerPhone { get; set; }

        [DisplayName("Примечание")]
        public string SellerNote { get; set; }
    }

    public class DataService
    {
        public List<PcModel> Items { get; private set; } = new List<PcModel>();

        public void Add(PcModel item) => Items.Add(item);

        public void Remove(PcModel item) => Items.Remove(item);

        public IEnumerable<PcModel> Search(string query)
        {
            if (string.IsNullOrWhiteSpace(query)) return Items;
            query = query.ToLowerInvariant();
            return Items.Where(x =>
                (x.Manufacturer ?? "").ToLowerInvariant().Contains(query) ||
                (x.CpuType ?? "").ToLowerInvariant().Contains(query) ||
                (x.SellerName ?? "").ToLowerInvariant().Contains(query) ||
                (x.GpuVendor ?? "").ToLowerInvariant().Contains(query) ||
                (x.GpuModel ?? "").ToLowerInvariant().Contains(query));
        }

        public IEnumerable<PcModel> SortBy(string field, bool ascending = true)
        {
            Func<PcModel, object> selector = field switch
            {
                "Manufacturer" => x => x.Manufacturer,
                "CpuType" => x => x.CpuType,
                "ClockFrequency" => x => x.ClockFrequency,
                "RamGb" => x => x.RamGb,
                "HddGb" => x => x.HddGb,
                "VramGb" => x => x.VramGb,
                "ReleaseDate" => x => x.ReleaseDate,
                _ => x => x.Manufacturer
            };
            return ascending ? Items.OrderBy(selector) : Items.OrderByDescending(selector);
        }

        public IEnumerable<PcModel> Filter(double minClock, int minRam)
        {
            return Items.Where(x => x.ClockFrequency >= minClock && x.RamGb >= minRam);
        }

        public double Count => Items.Count;
        public double SumRam => Items.Sum(x => x.RamGb);
        public double AverageClock => Items.Any() ? Items.Average(x => x.ClockFrequency) : 0;
        public double AverageRam => Items.Any() ? Items.Average(x => x.RamGb) : 0;
        public double AverageVram => Items.Any() ? Items.Average(x => x.VramGb) : 0;
        public double MinClock => Items.Any() ? Items.Min(x => x.ClockFrequency) : 0;
        public double MaxClock => Items.Any() ? Items.Max(x => x.ClockFrequency) : 0;

        public int CompareByClock(PcModel a, PcModel b) => a.ClockFrequency.CompareTo(b.ClockFrequency);
        public int CompareByRam(PcModel a, PcModel b) => a.RamGb.CompareTo(b.RamGb);
        public int CompareByHdd(PcModel a, PcModel b) => a.HddGb.CompareTo(b.HddGb);
        public int CompareByVram(PcModel a, PcModel b) => a.VramGb.CompareTo(b.VramGb);

        public void SaveToCsv(string path)
        {
            var lines = new List<string>
            {
                "Manufacturer,CpuType,ClockFrequency,RamGb,HddGb,GpuVendor,GpuModel,VramGb,ReleaseDate,SellerName,SellerAddress,SellerPhone,SellerNote"
            };

            foreach (var x in Items)
            {
                lines.Add(string.Join(",",
                    Escape(x.Manufacturer),
                    Escape(x.CpuType),
                    x.ClockFrequency.ToString(CultureInfo.InvariantCulture),
                    x.RamGb.ToString(),
                    x.HddGb.ToString(),
                    Escape(x.GpuVendor),
                    Escape(x.GpuModel),
                    x.VramGb.ToString(),
                    x.ReleaseDate.ToString("yyyy-MM-dd"),
                    Escape(x.SellerName),
                    Escape(x.SellerAddress),
                    Escape(x.SellerPhone),
                    Escape(x.SellerNote)));
            }

            File.WriteAllLines(path, lines);
        }

        public void LoadFromCsv(string path)
        {
            Items.Clear();
            if (!File.Exists(path)) return;

            var lines = File.ReadAllLines(path);
            for (int i = 1; i < lines.Length; i++)
            {
                if (string.IsNullOrWhiteSpace(lines[i])) continue;

                var p = lines[i].Split(',');
                if (p.Length < 13) continue;

                Items.Add(new PcModel
                {
                    Manufacturer = p[0],
                    CpuType = p[1],
                    ClockFrequency = double.Parse(p[2], CultureInfo.InvariantCulture),
                    RamGb = int.Parse(p[3]),
                    HddGb = int.Parse(p[4]),
                    GpuVendor = p[5],
                    GpuModel = p[6],
                    VramGb = int.Parse(p[7]),
                    ReleaseDate = DateTime.ParseExact(p[8], "yyyy-MM-dd", CultureInfo.InvariantCulture),
                    SellerName = p[9],
                    SellerAddress = p[10],
                    SellerPhone = p[11],
                    SellerNote = p[12]
                });
            }
        }

        private static string Escape(string s) => (s ?? "").Replace(",", ";");
    }
}