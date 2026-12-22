using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.IO;
using System.Linq;
using Tyuiu.PervuhinEY.Sprint7.Project.V12.Lib;

namespace Tyuiu.PervuhinEY.Sprint7.Project.V12.Test
{
    [TestClass]
    public class DataServiceTest
    {
        private DataService CreateRepo()
        {
            var ds = new DataService();

            ds.Add(new PcModel
            {
                Manufacturer = "Intel",
                CpuType = "Core i5",
                ClockFrequency = 3.2,
                RamGb = 16,
                HddGb = 512,
                ReleaseDate = new DateTime(2021, 5, 10),
                SellerName = "DNS",
                SellerAddress = "Москва",
                SellerPhone = "111",
                SellerNote = ""
            });

            ds.Add(new PcModel
            {
                Manufacturer = "AMD",
                CpuType = "Ryzen 7",
                ClockFrequency = 3.8,
                RamGb = 32,
                HddGb = 1024,
                ReleaseDate = new DateTime(2022, 9, 15),
                SellerName = "Ситилинк",
                SellerAddress = "СПб",
                SellerPhone = "222",
                SellerNote = ""
            });

            return ds;
        }

        [TestMethod]
        public void AverageClock_Test()
        {
            var ds = CreateRepo();
            Assert.AreEqual(3.5, ds.AverageClock, 0.001);
        }

        [TestMethod]
        public void Search_ByManufacturer_Test()
        {
            var ds = CreateRepo();
            var result = ds.Search("intel").ToList();
            Assert.AreEqual(1, result.Count);
            Assert.AreEqual("Intel", result[0].Manufacturer);
        }

        [TestMethod]
        public void Filter_MinClockAndRam_Test()
        {
            var ds = CreateRepo();
            var result = ds.Filter(3.5, 20).ToList();
            Assert.AreEqual(1, result.Count);
            Assert.AreEqual("AMD", result[0].Manufacturer);
        }

        [TestMethod]
        public void SaveAndLoadCsv_Test()
        {
            var ds = CreateRepo();
            string path = Path.Combine(Path.GetTempPath(), "pc_test.csv");

            ds.SaveToCsv(path);

            var ds2 = new DataService();
            ds2.LoadFromCsv(path);

            Assert.AreEqual(ds.Items.Count, ds2.Items.Count);
            Assert.AreEqual(ds.Items[0].Manufacturer, ds2.Items[0].Manufacturer);

            File.Delete(path);
        }
    }
}