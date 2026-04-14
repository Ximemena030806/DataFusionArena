using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Xml.Linq;
using DataFusion.Core.Interfaces;
using DataFusion.Core.Models;


namespace DataFusion.Core.FileLoaders
{
    public class XmlLoader : IDataFileLoader
    {

        public List<DataItem> Load(string filePath)
        {
            var items = new List<DataItem>();

            if (!File.Exists(filePath))
                throw new FileNotFoundException("El archivo no existe.");

            XDocument doc = XDocument.Load(filePath);

            foreach (var element in doc.Descendants("Item"))
            {
                var item = new DataItem
                {
                    Id = element.Element("Id")?.Value,
                    Name = element.Element("Nombre")?.Value,      // 🔥 corregido
                    Category = element.Element("Categoria")?.Value, // 🔥 corregido
                    Value = ParseDouble(element.Element("Valor")?.Value),
                    Source = "XML"
                };

                items.Add(item); // 🔥 ESTE ERA EL MÁS IMPORTANTE
            }

            return items;
        }
        private double ParseDouble(string value)
        {
            if (double.TryParse(value, NumberStyles.Any, CultureInfo.InvariantCulture, out double result))
                return result;

            return 0;
        }
    }
}