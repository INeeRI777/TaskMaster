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
    public class MainViewModel : INotifyPropertyChanged
    {
        private readonly TaskRepository _repository;
        private TaskItem _selectedTask;
        private string _newTitle = string.Empty;
        private string _newCategory = string.Empty;
        private DateTime _newDueDate = DateTime.Today.AddDays(1);
        private Importance _newImportance = Importance.Medium;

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

        public Importance[] ImportanceLevels => (Importance[])Enum.GetValues(typeof(Importance));

        public int CompletedCount => Tasks.Count(t => t.Status == WorkStatus.Done);

        public double CompletionRate => Tasks.Count == 0
            ? 0
            : Math.Round(CompletedCount * 100.0 / Tasks.Count, 1);

        public ICommand AddTaskCommand { get; }
        public ICommand DeleteTaskCommand { get; }
        public ICommand ToggleDoneCommand { get; }
        public ICommand ExportCsvCommand { get; }

        public MainViewModel()
        {
            _repository = new TaskRepository();
            var loaded = _repository.LoadAll();
            PriorityCalculator.CalculateAll(loaded);
            foreach (var t in loaded.OrderByDescending(t => t.PriorityScore))
                Tasks.Add(t);

            AddTaskCommand = new RelayCommand(_ => AddTask(), _ => CanAddTask());
            DeleteTaskCommand = new RelayCommand(_ => DeleteTask(), _ => SelectedTask != null);
            ToggleDoneCommand = new RelayCommand(_ => ToggleDone(), _ => SelectedTask != null);
            ExportCsvCommand = new RelayCommand(_ => ExportCsv());
        }

        private bool CanAddTask() =>
            !string.IsNullOrWhiteSpace(NewTitle) && NewDueDate >= DateTime.Today;

        private void AddTask()
        {
            var cat = string.IsNullOrWhiteSpace(NewCategory) ? "Ogólne" : NewCategory;
            var task = new TaskItem(NewTitle, NewDueDate, NewImportance, cat);
            PriorityCalculator.Calculate(task);
            Tasks.Add(task);
            Save();
            NewTitle = string.Empty;
            NewCategory = string.Empty;
            NewDueDate = DateTime.Today.AddDays(1);
            NewImportance = Importance.Medium;
            OnPropertyChanged(nameof(CompletedCount));
            OnPropertyChanged(nameof(CompletionRate));
        }

        private void DeleteTask()
        {
            if (SelectedTask == null) return;
            Tasks.Remove(SelectedTask);
            SelectedTask = null;
            Save();
            OnPropertyChanged(nameof(CompletedCount));
            OnPropertyChanged(nameof(CompletionRate));
        }

        private void ToggleDone()
        {
            if (SelectedTask == null) return;
            SelectedTask.Status = SelectedTask.Status == WorkStatus.Done
                ? WorkStatus.ToDo
                : WorkStatus.Done;
            PriorityCalculator.Calculate(SelectedTask);
            Save();
            OnPropertyChanged(nameof(CompletedCount));
            OnPropertyChanged(nameof(CompletionRate));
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
                lines.Add($"{t.Title};{t.Category};{t.DueDate:dd.MM.yyyy};{t.Importance};{t.StatusLabel};{t.PriorityScore}");
            System.IO.File.WriteAllLines(path, lines, System.Text.Encoding.UTF8);
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}