using System;
using System.Collections.Generic;
using System.IO;
using DataFusion.Core.Models;
using DataFusion.Core.Services;
using Microsoft.Data.SqlClient;

using DataFusion.Core.Database;
using DataFusion.Core.Interfaces;
using DataFusion.Core.FileLoaders;

namespace DataFusion.ConsoleApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataManager manager = new DataManager();
            bool exit = false;

            while (!exit)
            {
                Console.Clear();
                Console.WriteLine("===== DATA FUSION ARENA =====");
                Console.WriteLine("1. Cargar archivo");
                Console.WriteLine("2. Mostrar todos");
                Console.WriteLine("3. Filtrar por valor mínimo");
                Console.WriteLine("4. Ordenar por valor ascendente");
                Console.WriteLine("5. Buscar por ID");
                Console.WriteLine("6. Ver gráfica de barras");
                Console.WriteLine("7. Mostrar duplicados");
                Console.WriteLine("8. Mostrar categorías (conteo)");
                Console.WriteLine("9. Salir");
                Console.Write("Seleccione opción: ");

                string option = Console.ReadLine();

                switch (option)
                {
                    case "1":
                        Console.Write("Ruta del archivo: ");
                        string path = Console.ReadLine().Trim().Replace("\"", "");

                        string extension = Path.GetExtension(path).ToLower();

                        IDataFileLoader loader = null;

                        switch (extension)
                        {
                            case ".json":
                                loader = new JsonLoader();
                                break;
                            case ".csv":
                                loader = new CsvLoader();
                                break;
                            case ".txt":
                                loader = new TxtLoader();
                                break;
                            case ".xml":
                                loader = new XmlLoader();
                                break;
                            default:
                                Console.WriteLine("Formato no soportado");
                                Pause();
                                break;
                        }

                        if (loader != null)
                        {
                            try
                            {
                                var items = loader.Load(path);

                                manager.Clear(); // 👈 evita duplicados
                                manager.AddRange(items);

                                Console.WriteLine("\nArchivo cargado correctamente.");
                                Console.WriteLine($"Total de registros: {manager.GetAll().Count}\n");

                                // 🔥 GUARDAR EN SQL SERVER
                                SqlServerService db = new SqlServerService();
                                db.InsertRange(manager.GetAll());

                                Console.WriteLine("\n¿A qué base de datos deseas enviar?");
                                Console.WriteLine("1. SQL Server");
                                Console.WriteLine("2. SQLite");
                                Console.WriteLine("3. MariaDB");
                                Console.WriteLine("4. PostgreSQL");
                                Console.Write("Seleccione opción: ");

                                string dbOption = Console.ReadLine();

                                switch (dbOption)
                                {
                                    case "1":
                                        SqlServerService sqlServer = new SqlServerService();
                                        sqlServer.InsertRange(manager.GetAll());
                                        Console.WriteLine("Datos guardados en SQL Server.");
                                        break;

                                    case "2":
                                        SqliteService sqlite = new SqliteService();
                                        sqlite.InitializeDatabase();
                                        sqlite.InsertRange(manager.GetAll());
                                        Console.WriteLine("Datos guardados en SQLite.");
                                        break;

                                    case "3":
                                        MySqlService mysql = new MySqlService();
                                        mysql.InsertRange(manager.GetAll());
                                        Console.WriteLine("Datos guardados en MariaDB.");
                                        break;

                                    case "4":
                                        PostgreSqlService postgres = new PostgreSqlService();
                                        postgres.InsertRange(manager.GetAll());
                                        Console.WriteLine("Datos guardados en PostgreSQL.");
                                        break;

                                    default:
                                        Console.WriteLine("Opción inválida. No se guardaron datos.");
                                        break;
                                }
                            }
                            catch (Exception ex)
                            {
                                Console.WriteLine("Error: " + ex.Message);
                            }
                        }

                        Pause();
                        break;

                    case "2":
                        ShowTable(manager.GetAll());
                        Pause();
                        break;

                    case "3":
                        Console.Write("Ingrese valor mínimo: ");
                        if (double.TryParse(Console.ReadLine(), out double min))
                        {
                            ShowTable(manager.FilterByValue(min));
                        }
                        else
                        {
                            Console.WriteLine("Valor inválido.");
                        }
                        Pause();
                        break;

                    case "4":
                        ShowTable(manager.SortByValueAscending());
                        Pause();
                        break;

                    case "5":
                        Console.Write("Ingrese ID: ");
                        string id = Console.ReadLine();
                        var item = manager.GetById(id);

                        if (item != null)
                            ShowTable(new List<DataItem> { item });
                        else
                            Console.WriteLine("No encontrado.");

                        Pause();
                        break;
                    case "6":
                        var duplicados = manager.GetDuplicates();

                        if (duplicados.Count == 0)
                        {
                            Console.WriteLine("No hay duplicados.");
                        }
                        else
                        {
                            Console.WriteLine("\n=== DUPLICADOS ===\n");
                            ShowTable(duplicados);
                        }

                        Pause();
                        break;
                    case "7":
                        var categorias = manager.CountByCategory();

                        Console.WriteLine("\n=== CANTIDAD POR CATEGORÍA ===\n");

                        foreach (var categoria in categorias)
                        {
                            Console.WriteLine($"{categoria.Key}: {categoria.Value}");
                        } 

                        Pause();
                        break;

                    case "8":
                        exit = true;
                        break;

                    default:
                        Console.WriteLine("Opción inválida.");
                        Pause();
                        break;
                }
            }
        }
        static void ShowBarChart(List<DataItem> items)
        {
            Console.WriteLine("\n=== GRÁFICA DE BARRAS ===\n");

            var grouped = items
                .GroupBy(x => x.Category)
                .Select(g => new
                {
                    Category = g.Key,
                    Total = g.Sum(x => x.Value)
                });

            foreach (var item in grouped)
            {
                int barras = (int)(item.Total / 10); // escala

                Console.Write(item.Category.PadRight(15));
                Console.Write("| ");

                for (int i = 0; i < barras; i++)
                {
                    Console.Write("#");
                }

                Console.WriteLine($" ({item.Total})");
            }
        }
        static void ShowTable(List<DataItem> items)
        {
            Console.Write("¿Cuántos registros quieres mostrar?: ");

            int limit;
            if (!int.TryParse(Console.ReadLine(), out limit) || limit <= 0)
            {
                Console.WriteLine("Número inválido. Se mostrarán 10 por defecto.");
                limit = 10;
            }

            Console.WriteLine("-------------------------------------------------------");
            Console.WriteLine("ID\tName\tCategory\tValue\tSource");
            Console.WriteLine("-------------------------------------------------------");

            int count = 0;

            foreach (var item in items)
            {
                if (count >= limit)
                    break;

                Console.WriteLine($"{item.Id}\t{item.Name}\t{item.Category}\t{item.Value}\t{item.Source}");
                count++;
            }

            Console.WriteLine($"\nMostrando {count} de {items.Count} registros.");
        }

        static void Pause()
        {
            Console.WriteLine("\nPresione una tecla para continuar...");
            Console.ReadKey();
        }
    }
}