using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using TaskMaster.Models;

namespace TaskMaster.Repositories
{
    /// <summary>
    /// Odpowiada za trwały zapis i odczyt zadań z pliku JSON.
    /// Wzorzec Repository — oddziela logikę persystencji od modelu.
    /// Plik jest zapisywany w folderze AppData użytkownika.
    /// </summary>
    public class TaskRepository
    {
        // --- Ścieżka do pliku danych ---
        private readonly string _filePath;

        private readonly JsonSerializerOptions _jsonOptions = new JsonSerializerOptions
        {
            WriteIndented = true,          // Czytelny JSON (wcięcia)
            Converters = { new System.Text.Json.Serialization.JsonStringEnumConverter() }
        };

        public TaskRepository()
        {
            // Zapis w: C:\Users\<nazwa>\AppData\Roaming\TaskMaster\tasks.json
            string folder = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "TaskMaster");

            Directory.CreateDirectory(folder); // Tworzy folder jeśli nie istnieje
            _filePath = Path.Combine(folder, "tasks.json");
        }

        /// <summary>Wczytuje listę zadań z pliku JSON.</summary>
        /// <returns>Lista zadań lub pusta lista jeśli plik nie istnieje.</returns>
        public List<TaskItem> LoadAll()
        {
            if (!File.Exists(_filePath))
                return new List<TaskItem>();

            try
            {
                string json = File.ReadAllText(_filePath);
                return JsonSerializer.Deserialize<List<TaskItem>>(json, _jsonOptions)
                       ?? new List<TaskItem>();
            }
            catch (JsonException)
            {
                // Jeśli plik jest uszkodzony, zacznij od nowa
                return new List<TaskItem>();
            }
        }

        /// <summary>Zapisuje całą listę zadań do pliku JSON.</summary>
        public void SaveAll(IEnumerable<TaskItem> tasks)
        {
            string json = JsonSerializer.Serialize(tasks, _jsonOptions);
            File.WriteAllText(_filePath, json);
        }
    }
}