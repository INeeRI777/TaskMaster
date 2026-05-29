# TaskMaster Pro

A desktop task management application built with **C# and WPF**, featuring an automatic priority scoring algorithm that helps you focus on what matters most.

![Platform](https://img.shields.io/badge/platform-Windows-blue)
![Framework](https://img.shields.io/badge/.NET-8.0-512BD4)
![Language](https://img.shields.io/badge/language-C%23-239120)
![Architecture](https://img.shields.io/badge/architecture-MVVM-blueviolet)
![License](https://img.shields.io/badge/license-MIT-green)

---

## Overview

TaskMaster Pro automatically calculates a **priority score** for each task based on its deadline and importance level. Tasks with tighter deadlines and higher importance are ranked at the top, so you always know what to work on next — without manual sorting.

---

## Features

- **Automatic priority scoring** — score calculated from deadline proximity and importance weight
- **Task management** — add, delete, and toggle tasks between active and completed states
- **Categories** — organize tasks into custom categories
- **Persistent storage** — tasks are saved automatically to a local JSON file
- **CSV export** — export your task list to a `.csv` file on the Desktop
- **Dark UI** — clean, modern dark theme built entirely in XAML

---

## Priority Algorithm

```
PriorityScore = (ImportanceWeight × 10) − DaysUntilDue
```

| Importance | Weight |
|------------|--------|
| Low        | 1      |
| Medium     | 2      |
| High       | 3      |

A task due tomorrow with **High** importance scores `(3 × 10) − 1 = 29`.  
A task due in 20 days with **Low** importance scores `(1 × 10) − 20 = −10`.  
Completed tasks are always scored `0`.

---

## Tech Stack

| Layer      | Technology                        |
|------------|-----------------------------------|
| Language   | C# 12                             |
| UI         | WPF (Windows Presentation Foundation) |
| Pattern    | MVVM (Model-View-ViewModel)       |
| Storage    | JSON via `System.Text.Json`       |
| Framework  | .NET 8.0                          |
| IDE        | Visual Studio 2022                |

---

## Project Structure

```
TaskMaster/
├── Models/
│   ├── TaskItem.cs          # Core task model with encapsulation
│   ├── Category.cs          # Category model
│   └── Enums.cs             # WorkStatus, Importance enums
├── Services/
│   └── PriorityCalculator.cs  # Priority scoring logic (SRP)
├── Repositories/
│   └── TaskRepository.cs    # JSON read/write (Repository pattern)
├── ViewModels/
│   ├── MainViewModel.cs     # Main ViewModel (INotifyPropertyChanged)
│   └── RelayCommand.cs      # ICommand implementation for MVVM
├── Views/
│   └── MainWindow.xaml      # UI layout and styles
└── MainWindow.xaml.cs       # Minimal code-behind
```

---

## Getting Started

### Requirements

- Windows 10 or later
- [.NET 8.0 SDK](https://dotnet.microsoft.com/download)
- Visual Studio 2022 (with **.NET desktop development** workload)

### Run locally

```bash
git clone https://github.com/YOUR-USERNAME/TaskMasterPro.git
cd TaskMasterPro
```

Open `TaskMaster.sln` in Visual Studio, then press **F5** to build and run.

### Data storage

Tasks are saved automatically to:
```
C:\Users\<YourName>\AppData\Roaming\TaskMasterPro\tasks.json
```

CSV exports are saved to your **Desktop** as `tasks_export.csv`.

---

## OOP Concepts Demonstrated

- **Encapsulation** — private fields with public properties and validation in `TaskItem`
- **Single Responsibility** — `PriorityCalculator` handles only scoring logic
- **MVVM pattern** — clean separation between UI, logic, and data
- **Repository pattern** — data access isolated from business logic
- **INotifyPropertyChanged** — reactive UI updates without code-behind
- **ObservableCollection** — automatic ListView refresh on data changes

---

## License

MIT — feel free to use, modify, and distribute.
