using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataFusion.Core.Models
{
    public class DataItem
    {
        public string Id { get; set; }
        public string Source { get; set; } // De dónde viene
        public string Category { get; set; }
        public string Name { get; set; }
        public double Value { get; set; }
    }
    internal class Models
    {
    }
}
