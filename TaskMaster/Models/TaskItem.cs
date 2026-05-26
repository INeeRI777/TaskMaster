using System;
using TaskMaster.Models;

namespace TaskMaster.Models
{
    /// <summary>
    /// Reprezentuje pojedyncze zadanie w aplikacji.
    /// Hermetyzacja: pola prywatne, dostęp przez właściwości.
    /// Używamy nazwy TaskItem (nie Task) aby uniknąć konfliktu
    /// z System.Threading.Tasks.Task.
    /// </summary>
    public class TaskItem
    {
        // --- Pola prywatne (hermetyzacja) ---
        private string _title;
        private string _description;
        private DateTime _dueDate;

        // --- Właściwości publiczne ---

        /// <summary>Unikalny identyfikator zadania (generowany automatycznie).</summary>
        public Guid Id { get; private set; }

        /// <summary>Tytuł zadania — wymagany, nie może być pusty.</summary>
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

        /// <summary>Opcjonalny opis szczegółów zadania.</summary>
        public string Description
        {
            get => _description;
            set => _description = value ?? string.Empty;
        }

        /// <summary>Termin realizacji zadania.</summary>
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

        /// <summary>Ważność zadania (Low/Medium/High).</summary>
        public Importance Importance { get; set; }

        /// <summary>Aktualny status zadania.</summary>
        public WorkStatus Status { get; set; }

        /// <summary>Kategoria zadania (np. "Praca", "Dom").</summary>
        public string Category { get; set; }

        /// <summary>
        /// Obliczony priorytet — tylko do odczytu z zewnątrz.
        /// Ustawiany przez PriorityCalculator.
        /// </summary>
        public int PriorityScore { get; set; }

        // --- Konstruktor ---

        /// <summary>
        /// Tworzy nowe zadanie z wymaganymi polami.
        /// Id jest generowane automatycznie (GUID).
        /// </summary>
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

        /// <summary>
        /// Konstruktor bezparametrowy wymagany przez System.Text.Json
        /// do deserializacji (odczytu z pliku JSON).
        /// </summary>
        public TaskItem() { Id = Guid.NewGuid(); }

        public override string ToString() =>
            $"[{Status}] {Title} | Termin: {DueDate:dd.MM.yyyy} | Priorytet: {PriorityScore}";
    }
}