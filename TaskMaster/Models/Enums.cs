namespace TaskMaster.Models
{
    /// <summary>
    /// Poziom ważności zadania wybierany przez użytkownika.
    /// Wartości liczbowe są używane w algorytmie priorytetu.
    /// </summary>
    public enum Importance
    {
        Low = 1,
        Medium = 2,
        High = 3
    }

    /// <summary>
    /// Aktualny stan zadania w cyklu życia.
    /// </summary>
    public enum WorkStatus
    {
        ToDo,
        InProgress,
        Done
    }
}