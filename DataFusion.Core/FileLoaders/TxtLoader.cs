using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using DataFusion.Core.Interfaces;
using DataFusion.Core.Models;

namespace DataFusion.Core.FileLoaders
{
    public class TxtLoader : IDataFileLoader
    {
        public List<DataItem> Load(string path)
        {
            var items = new List<DataItem>();
            var lines = File.ReadAllLines(path);

            int id = 1; // generar ID automático

            foreach (var line in lines)
            {
                var parts = line.Split(',');

                // 🔥 VALIDACIÓN
                if (parts.Length >= 3)
                {
                    items.Add(new DataItem
                    {
                        Id = id.ToString(),
                        Name = parts[0].Trim(),
                        Category = parts[1].Trim(),
                        Value = double.Parse(parts[2]),
                        Source = "TXT"
                    });

                    id++;
                }
            }

            return items;
        }
    }
}