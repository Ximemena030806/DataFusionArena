using System;
using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;
using DataFusion.Core.Interfaces;
using DataFusion.Core.Models;

namespace DataFusion.Core.FileLoaders
{
    public class JsonLoader : IDataFileLoader
    {
        public List<DataItem> Load(string path)
        {
            if (!File.Exists(path))
                throw new FileNotFoundException("Archivo no encontrado.");

            string json = File.ReadAllText(path);

            var rawItems = JsonConvert.DeserializeObject<List<dynamic>>(json);

            var items = new List<DataItem>();

            foreach (var element in rawItems)
            {
                items.Add(new DataItem
                {
                    Id = element.Id.ToString(),
                    Name = element.Nombre.ToString(),
                    Category = element.Categoria.ToString(),
                    Value = Convert.ToDouble(element.Valor),
                       Source = "JSON"

                });
            }

            return items;
        }
    }
}