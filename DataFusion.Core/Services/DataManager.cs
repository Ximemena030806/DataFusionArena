using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Collections.Generic;
using DataFusion.Core.Models;


namespace DataFusion.Core.Services
{
    public class DataManager
    {
        // Almacenamiento principal (exigido por el documento)
        private List<DataItem> _items;

        // Diccionario para búsqueda rápida por ID
        private Dictionary<string, DataItem> _itemsById;

        // Diccionario para agrupar por categoría
        private Dictionary<string, List<DataItem>> _itemsByCategory;

        public DataManager()
        {
            _items = new List<DataItem>();
            _itemsById = new Dictionary<string, DataItem>();
            _itemsByCategory = new Dictionary<string, List<DataItem>>();
        }

        // Propiedad pública de solo lectura
        public List<DataItem> GetAll()
        {
            return _items;
        }

        public void AddItem(DataItem item)
        {
            // Validación básica
            if (item == null || string.IsNullOrEmpty(item.Id))
                return;

            // Evitar duplicados por ID
            if (_itemsById.ContainsKey(item.Id))
                return;

            // Agregar a lista principal
            _items.Add(item);

            // Agregar al diccionario por ID
            _itemsById[item.Id] = item;

            // Agrupar por categoría
            if (!_itemsByCategory.ContainsKey(item.Category))
            {
                _itemsByCategory[item.Category] = new List<DataItem>();
            }

            _itemsByCategory[item.Category].Add(item);
        }
        public void AddRange(List<DataItem> items)
        {
            foreach (var item in items)
            {
                AddItem(item);
            }
        }
        public DataItem GetById(string id)
        {
            if (_itemsById.ContainsKey(id))
                return _itemsById[id];

            return null;
        }
        public List<DataItem> GetByCategory(string category)
        {
            if (_itemsByCategory.ContainsKey(category))
                return _itemsByCategory[category];

            return new List<DataItem>();
        }
        public List<DataItem> FilterByValue(double minValue)
        {
            var result = new List<DataItem>();

            foreach (var item in _items)
            {
                if (item.Value >= minValue)
                {
                    result.Add(item);
                }
            }

            return result;
        }
        public List<DataItem> SortByValueAscending()
        {
            var sorted = new List<DataItem>(_items);

            for (int i = 0; i < sorted.Count - 1; i++)
            {
                for (int j = 0; j < sorted.Count - i - 1; j++)
                {
                    if (sorted[j].Value > sorted[j + 1].Value)
                    {
                        var temp = sorted[j];
                        sorted[j] = sorted[j + 1];
                        sorted[j + 1] = temp;
                    }
                }
            }

            return sorted;
        }
        public void Clear()
        {
            _items.Clear();
            _itemsById.Clear();
            _itemsByCategory.Clear();
        }
        public Dictionary<string, List<DataItem>> GetAllGroups()
        {
            return _itemsByCategory;
        }
        public List<DataItem> GetDuplicates()
        {
            Dictionary<string, int> contador = new Dictionary<string, int>();
            List<DataItem> duplicados = new List<DataItem>();

            foreach (var item in _items)
            {
                if (!contador.ContainsKey(item.Id))
                {
                    contador[item.Id] = 1;
                }
                else
                {
                    contador[item.Id]++;

                    if (contador[item.Id] == 2)
                    {
                        duplicados.Add(item);
                    }
                }
            }

            return duplicados;
        }
        public Dictionary<string, int> CountByCategory()
        {
            Dictionary<string, int> result = new Dictionary<string, int>();

            foreach (var item in _items)
            {
                if (!result.ContainsKey(item.Category))
                {
                    result[item.Category] = 1;
                }
                else
                {
                    result[item.Category]++;
                }
            }

            return result;
        }
        public double GetTotalValue()
        {
            double total = 0;

            foreach (var item in _items)
            {
                total += item.Value;
            }

            return total;
        }


        public double GetAverageValue()
        {
            if (_items.Count == 0)
                return 0;

            return GetTotalValue() / _items.Count;
        }
    }
}
