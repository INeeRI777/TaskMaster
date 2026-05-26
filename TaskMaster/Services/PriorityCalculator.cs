using System;
using TaskMaster.Models;

namespace TaskMaster.Services
{
    /// <summary>
    /// Serwis odpowiedzialny wyłącznie za obliczanie priorytetu zadań.
    /// Zasada Single Responsibility Principle (SRP) z Clean Code.
    ///
    /// WZÓR: PriorityScore = (ImportanceWeight * 10) - DaysUntilDue
    ///   Im wyższy wynik → zadanie pilniejsze i ważniejsze.
    /// </summary>
    public static class PriorityCalculator
    {
        /// <summary>
        /// Oblicza i przypisuje PriorityScore do zadania.
        /// Zadania przeterminowane otrzymują maksymalny priorytet bazowy.
        /// </summary>
        /// <param name="task">Zadanie do oceny.</param>
        public static void Calculate(TaskItem task)
        {
            if (task == null)
                throw new ArgumentNullException(nameof(task));

            int daysUntilDue = (task.DueDate.Date - DateTime.Today).Days;
            int importanceWeight = (int)task.Importance; // 1, 2 lub 3

            // Zadania ukończone zawsze mają priorytet 0
            if (task.Status == WorkStatus.Done)
            {
                task.PriorityScore = 0;
                return;
            }

            // Zadania przeterminowane — duży bonus priorytetowy
            if (daysUntilDue < 0)
                daysUntilDue = 0;

            task.PriorityScore = (importanceWeight * 10) - daysUntilDue;
        }

        /// <summary>
        /// Oblicza priorytety dla całej kolekcji zadań.
        /// </summary>
        public static void CalculateAll(System.Collections.Generic.IEnumerable<TaskItem> tasks)
        {
            foreach (var task in tasks)
                Calculate(task);
        }
    }
}