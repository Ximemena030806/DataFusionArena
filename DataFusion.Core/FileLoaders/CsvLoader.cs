using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using DataFusion.Core.Interfaces;
using DataFusion.Core.Models;

namespace DataFusion.Core.FileLoaders
{
    public class CsvLoader : IDataFileLoader
    {
        public List<DataItem> Load(string path)
        {
            var items = new List<DataItem>();

            if (!File.Exists(path))
                throw new FileNotFoundException("Archivo no encontrado.");

            var lines = File.ReadAllLines(path);

            // Saltar cabecera (empieza en 1)
            for (int i = 1; i < lines.Length; i++)
            {
                var parts = lines[i].Split(',');

                if (parts.Length >= 4) // mínimo 4 columnas
                {
                    double value = 0;
                    double.TryParse(parts[3], NumberStyles.Any, CultureInfo.InvariantCulture, out value);

                    items.Add(new DataItem
                    {
                        Id = parts[0],
                        Name = parts[1],
                        Category = parts[2],
                        Value = double.Parse(parts[3]),
                        Source = "CSV" 
});
                }
            }

            return items;
        }
    }
}