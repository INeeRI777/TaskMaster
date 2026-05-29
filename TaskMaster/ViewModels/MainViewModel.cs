using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using TaskMaster.Models;
using TaskMaster.Repositories;
using TaskMaster.Services;

namespace TaskMaster.ViewModels
{
    /// <summary>
    /// Główny ViewModel aplikacji — łączy UI z logiką.
    /// Implementuje INotifyPropertyChanged, aby WPF automatycznie
    /// odświeżał widok przy każdej zmianie właściwości.
    /// </summary>
    public class MainViewModel : INotifyPropertyChanged
    {
        // --- Zależności (wstrzykiwane lub tworzone lokalnie) ---
        private readonly TaskRepository _repository;

        // --- Pola prywatne ---
        private TaskItem _selectedTask;
        private string _newTitle = string.Empty;
        private string _newCategory = "General";
        private DateTime _newDueDate = DateTime.Today.AddDays(1);
        private Importance _newImportance = Importance.Medium;

        // --- Właściwości publiczne (bindowane przez WPF) ---

        /// <summary>Kolekcja obserwowalna — WPF aktualizuje listę automatycznie.</summary>
        public ObservableCollection<TaskItem> Tasks { get; } = new();

        public TaskItem SelectedTask
        {
            get => _selectedTask;
            set { _selectedTask = value; OnPropertyChanged(); }
        }

        public string NewTitle
        {
            get => _newTitle;
            set { _newTitle = value; OnPropertyChanged(); }
        }

        public string NewCategory
        {
            get => _newCategory;
            set { _newCategory = value; OnPropertyChanged(); }
        }

        public DateTime NewDueDate
        {
            get => _newDueDate;
            set { _newDueDate = value; OnPropertyChanged(); }
        }

        public Importance NewImportance
        {
            get => _newImportance;
            set { _newImportance = value; OnPropertyChanged(); }
        }

        // Dostarcza wartości enuma do ComboBoxów w XAML
        public Importance[] ImportanceLevels => (Importance[])Enum.GetValues(typeof(Importance));

        // --- Komendy (przyciski w XAML) ---
        public ICommand AddTaskCommand { get; }
        public ICommand DeleteTaskCommand { get; }
        public ICommand ToggleDoneCommand { get; }
        public ICommand ExportCsvCommand { get; }

        // --- Konstruktor ---
        public MainViewModel()
        {
            _repository = new TaskRepository();

            // Wczytaj zadania z pliku i oblicz priorytety
            var loaded = _repository.LoadAll();
            PriorityCalculator.CalculateAll(loaded);

            // Sortuj od najwyższego priorytetu
            foreach (var t in loaded.OrderByDescending(t => t.PriorityScore))
                Tasks.Add(t);

            // Przypisz komendy
            AddTaskCommand = new RelayCommand(_ => AddTask(), _ => CanAddTask());
            DeleteTaskCommand = new RelayCommand(_ => DeleteTask(), _ => SelectedTask != null);
            ToggleDoneCommand = new RelayCommand(_ => ToggleDone(), _ => SelectedTask != null);
            ExportCsvCommand = new RelayCommand(_ => ExportCsv());
        }

        // --- Metody prywatne (logika) ---

        private bool CanAddTask() =>
            !string.IsNullOrWhiteSpace(NewTitle) && NewDueDate >= DateTime.Today;

        private void AddTask()
        {
            var task = new TaskItem(NewTitle, NewDueDate, NewImportance, NewCategory);
            PriorityCalculator.Calculate(task);
            Tasks.Add(task);
            Save();

            // Reset formularza
            NewTitle = string.Empty;
            NewDueDate = DateTime.Today.AddDays(1);
            NewImportance = Importance.Medium;
        }

        private void DeleteTask()
        {
            if (SelectedTask == null) return;
            Tasks.Remove(SelectedTask);
            SelectedTask = null;
            Save();
        }

        private void ToggleDone()
        {
            if (SelectedTask == null) return;
            SelectedTask.Status = SelectedTask.Status == WorkStatus.Done
                ? WorkStatus.ToDo
                : WorkStatus.Done;

            PriorityCalculator.Calculate(SelectedTask);
            OnPropertyChanged(nameof(Tasks));
            Save();
        }

        private void Save() => _repository.SaveAll(Tasks);

        private void ExportCsv()
        {
            string desktop = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
            string path = System.IO.Path.Combine(desktop, "tasks_export.csv");
            var lines = new System.Collections.Generic.List<string>
            {
                "Tytuł;Kategoria;Termin;Ważność;Status;Priorytet"
            };
            foreach (var t in Tasks)
                lines.Add($"{t.Title};{t.Category};{t.DueDate:dd.MM.yyyy};{t.Importance};{t.Status};{t.PriorityScore}");

            System.IO.File.WriteAllLines(path, lines, System.Text.Encoding.UTF8);
        }

        // --- INotifyPropertyChanged ---
        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string name = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}