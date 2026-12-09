using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;

namespace sem_1_lab_05_save_manager
{

    public class SaveEntry
    {
        [JsonProperty("name")]
        public string Name { get; set; }
        [JsonProperty("file")]
        public string FileName { get; set; }
        [JsonProperty("updatedAt")]
        public string UpdatedAt { get; set; }
    }

    public class SaveData
    {
        [JsonProperty("character")]
        public string Character { get; set; }
        [JsonProperty("map")]
        public string Map { get; set; }
        [JsonProperty("position")]
        public Position Position { get; set; }
        [JsonProperty("health")]
        public int Health { get; set; }
        [JsonProperty("inventory")]
        public List<string> Inventory { get; set; }
    }

    public class Position
    {
        [JsonProperty("x")]
        public int X { get; set; }
        [JsonProperty("y")]
        public int Y { get; set; }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            string indexPath = "index.json";
            string savesDirectory = "saves";
            string backupsDirectory = "backups";

            if (!Directory.Exists(savesDirectory)) Directory.CreateDirectory(savesDirectory);
            if (!Directory.Exists(backupsDirectory)) Directory.CreateDirectory(backupsDirectory);

            var entries = LoadIndex(indexPath);

            while (true)
            {
                Console.WriteLine("\n--- МЕНЕДЖЕР СОХРАНЕНИЙ ---");
                Console.WriteLine("1. Показать список сохранений");
                Console.WriteLine("2. Посмотреть данные сохранения");
                Console.WriteLine("3. Изменить данные персонажа");
                Console.WriteLine("4. Создать резервную копию");
                Console.WriteLine("5. Восстановить из резервной копии");
                Console.WriteLine("6. Удалить сохранение");
                Console.WriteLine("7. Выйти");
                Console.Write("Выберите действие: ");

                string choice = Console.ReadLine();

                if (choice == "7") break;

                if (choice == "1")
                {
                    Console.WriteLine("\nСписок сохранений:");
                    foreach (var e in entries)
                    {
                        Console.WriteLine($"- {e.Name} (Файл: {e.FileName}, Обновлено: {e.UpdatedAt})");
                    }
                }
                else if (choice == "2" || choice == "3" || choice == "4" || choice == "5" || choice == "6")
                {
                    Console.Write("Введите имя сохранения: ");
                    string name = Console.ReadLine();
                    var entry = FindByName(entries, name);

                    if (entry == null)
                    {
                        Console.WriteLine("Сохранение с таким именем не найдено.");
                        continue;
                    }

                    if (choice == "2")
                    {
                        var save = LoadSave(savesDirectory, entry);
                        if (save != null) PrintSave(entry, save);
                    }
                    else if (choice == "3")
                    {
                        var save = LoadSave(savesDirectory, entry);
                        if (save == null) continue;

                        Console.Write($"Текущая карта ({save.Map}). Введите новую (Enter - пропустить): ");
                        string newMap = Console.ReadLine();
                        if (!string.IsNullOrWhiteSpace(newMap)) save.Map = newMap;

                        Console.Write($"Текущее здоровье ({save.Health}). Введите новое (Enter - пропустить): ");
                        string newHealthStr = Console.ReadLine();
                        if (int.TryParse(newHealthStr, out int newHealth)) save.Health = newHealth;

                        Console.Write($"Текущая координата X ({save.Position.X}). Введите новую: ");
                        string newXStr = Console.ReadLine();
                        if (int.TryParse(newXStr, out int newX)) save.Position.X = newX;

                        Console.Write($"Текущая координата Y ({save.Position.Y}). Введите новую: ");
                        string newYStr = Console.ReadLine();
                        if (int.TryParse(newYStr, out int newY)) save.Position.Y = newY;

                        Console.Write($"Текущий инвентарь ({string.Join(", ", save.Inventory)}). Введите новый через запятую: ");
                        string newInv = Console.ReadLine();
                        if (!string.IsNullOrWhiteSpace(newInv))
                        {
                            save.Inventory = new List<string>(newInv.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries));
                        }

                        SaveGame(savesDirectory, entry, save);
                        entry.UpdatedAt = DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss");
                        SaveIndex(indexPath, entries);
                    }
                    else if (choice == "4")
                    {
                        CreateBackup(savesDirectory, backupsDirectory, entry);
                    }
                    else if (choice == "5")
                    {
                        RestoreBackup(savesDirectory, backupsDirectory, entry);
                    }
                    else if (choice == "6")
                    {
                        DeleteSave(savesDirectory, indexPath, entries, entry);
                    }
                }
                else
                {
                    Console.WriteLine("Неверный ввод.");
                }
            }
        }

        public static List<SaveEntry> LoadIndex(string indexPath)
        {
            if (!File.Exists(indexPath))
            {
                Console.WriteLine("Файл индекса не найден.");
                return new List<SaveEntry>();
            }

            try
            {
                string json = File.ReadAllText(indexPath);
                return JsonConvert.DeserializeObject<List<SaveEntry>>(json) ?? new List<SaveEntry>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка чтения индекса: {ex.Message}");
                return new List<SaveEntry>();
            }
        }

        public static SaveData LoadSave(string savesDirectory, SaveEntry entry)
        {
            string path = Path.Combine(savesDirectory, entry.FileName);
            if (!File.Exists(path))
            {
                Console.WriteLine($"Файл {entry.FileName} не найден.");
                return null;
            }

            try
            {
                string json = File.ReadAllText(path);
                return JsonConvert.DeserializeObject<SaveData>(json);
            }
            catch
            {
                Console.WriteLine($"Ошибка чтения файла {entry.FileName}.");
                return null;
            }
        }

        public static void SaveGame(string savesDirectory, SaveEntry entry, SaveData save)
        {
            string path = Path.Combine(savesDirectory, entry.FileName);
            string json = JsonConvert.SerializeObject(save, Formatting.Indented);
            File.WriteAllText(path, json);
            Console.WriteLine("Сохранение обновлено.");
        }

        public static void SaveIndex(string indexPath, List<SaveEntry> entries)
        {
            string json = JsonConvert.SerializeObject(entries, Formatting.Indented);
            File.WriteAllText(indexPath, json);
        }

        public static void CreateBackup(string savesDirectory, string backupsDirectory, SaveEntry entry)
        {
            string source = Path.Combine(savesDirectory, entry.FileName);
            string dest = Path.Combine(backupsDirectory, entry.FileName);

            if (File.Exists(source))
            {
                if (!Directory.Exists(backupsDirectory)) Directory.CreateDirectory(backupsDirectory);
                File.Copy(source, dest, overwrite: true);
                Console.WriteLine("Резервная копия создана.");
            }
            else
            {
                Console.WriteLine("Файл сохранения не найден, бэкап не создан.");
            }
        }

        public static void RestoreBackup(string savesDirectory, string backupsDirectory, SaveEntry entry)
        {
            string source = Path.Combine(backupsDirectory, entry.FileName);
            string dest = Path.Combine(savesDirectory, entry.FileName);

            if (File.Exists(source))
            {
                File.Copy(source, dest, overwrite: true);
                Console.WriteLine("Сохранение восстановлено из бэкапа.");
            }
            else
            {
                Console.WriteLine("Резервная копия не найдена.");
            }
        }

        public static void PrintSave(SaveEntry entry, SaveData save)
        {
            Console.WriteLine($"\n=== Сохранение: {entry.Name} ===");
            Console.WriteLine($"Персонаж: {save.Character}");
            Console.WriteLine($"Карта: {save.Map}");
            Console.WriteLine($"Координаты: X={save.Position.X}, Y={save.Position.Y}");
            Console.WriteLine($"Здоровье: {save.Health}");
            Console.WriteLine("Инвентарь:");
            if (save.Inventory != null && save.Inventory.Count > 0)
            {
                foreach (var item in save.Inventory)
                {
                    Console.WriteLine($" - {item}");
                }
            }
            else
            {
                Console.WriteLine(" (пусто)");
            }
            Console.WriteLine();
        }

        public static SaveEntry FindByName(List<SaveEntry> entries, string name)
        {
            for (var i = 0; i < entries.Count; i++)
            {
                if (string.Equals(entries[i].Name, name, StringComparison.OrdinalIgnoreCase))
                {
                    return entries[i];
                }
            }
            return null;
        }

        public static void DeleteSave(string savesDirectory, string indexPath, List<SaveEntry> entries, SaveEntry entry)
        {
            string filePath = Path.Combine(savesDirectory, entry.FileName);

            if (File.Exists(filePath))
            {
                File.Delete(filePath);
                Console.WriteLine("Файл сохранения удален.");
            }
            else
            {
                Console.WriteLine("Файл сохранения не найден на диске, но запись будет удалена из индекса.");
            }

            entries.Remove(entry);
            SaveIndex(indexPath, entries);
            Console.WriteLine("Запись удалена из индекса.");
        }
    }
}
