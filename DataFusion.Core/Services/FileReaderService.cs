using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataFusion.Core.Models;

namespace DataFusion.Core.Services
{
    
    public class FileReaderService
    {
        public List<DataItem> ReadTxt(string path)
        {
            var items = new List<DataItem>();
            var lines = File.ReadAllLines(path);

            foreach (var line in lines)
            {
                var parts = line.Split(',');

                var item = new DataItem
                {
                    Id = parts[0],
                    Name = parts[1],
                    Category = parts[2],
                    Value = double.Parse(parts[3]),
                    Source = "TXT"
                };

                items.Add(item);
            }

            return items;
        }
    }
}

