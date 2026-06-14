using System;
using TaskMaster.Models;

namespace TaskMaster.Models
{
    public class TaskItem
    {
        private string _title;
        private string _description;
        private DateTime _dueDate;

        public Guid Id { get; private set; }

        public string Title
        {
            get => _title;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Tytuł zadania nie może być pusty.");
                _title = value;
            }
        }

        public string Description
        {
            get => _description;
            set => _description = value ?? string.Empty;
        }

        public DateTime DueDate
        {
            get => _dueDate;
            set
            {
                if (value < DateTime.Today)
                    throw new ArgumentException("Termin nie może być datą z przeszłości.");
                _dueDate = value;
            }
        }

        public Importance Importance { get; set; }
        public WorkStatus Status { get; set; }
        public string Category { get; set; }
        public int PriorityScore { get; set; }

        // Polska etykieta statusu do wyświetlania w tabeli
        public string StatusLabel => Status switch
        {
            WorkStatus.Done => "✓ Ukończone",
            WorkStatus.InProgress => "⏳ W toku",
            _ => "○ Do zrobienia"
        };

        public TaskItem(string title, DateTime dueDate, Importance importance, string category = "Ogólne")
        {
            Id = Guid.NewGuid();
            Title = title;
            DueDate = dueDate;
            Importance = importance;
            Category = category;
            Status = WorkStatus.ToDo;
            Description = string.Empty;
        }

        public TaskItem() { Id = Guid.NewGuid(); }

        public override string ToString() =>
            $"[{StatusLabel}] {Title} | Termin: {DueDate:dd.MM.yyyy} | Priorytet: {PriorityScore}";
    }
}