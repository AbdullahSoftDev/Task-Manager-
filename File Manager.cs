using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

// A class to represent a single task
public class Task
{
    public string Description { get; set; }
    public DateTime DueDate { get; set; }
    public string Priority { get; set; }
    public bool IsComplete { get; set; }
}

// The main class for managing all tasks and file operations
public class TaskScheduler
{
    private const string DataFilePath = "tasks.txt";
    private List<Task> tasks = new List<Task>();

    public TaskScheduler()
    {
        // Load tasks from file when the application starts
        LoadTasks();
    }

    // Displays the main menu and handles user input
    public void Run()
    {
        while (true)
        {
            Console.Clear();
            DisplayMenu();
            Console.Write("\nEnter your choice: ");
            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    AddTask();
                    break;
                case "2":
                    ViewTasks();
                    break;
                case "3":
                    MarkTaskComplete();
                    break;
                case "4":
                    SaveTasks();
                    Console.WriteLine("\nTasks saved. Exiting...");
                    return;
                default:
                    Console.WriteLine("\nInvalid choice. Press any key to try again.");
                    Console.ReadKey();
                    break;
            }
        }
    }

    private void DisplayMenu()
    {
        Console.WriteLine("------------------------------");
        Console.WriteLine("  Simple Console Task Manager");
        Console.WriteLine("------------------------------");
        Console.WriteLine("1. Add a new task");
        Console.WriteLine("2. View all tasks");
        Console.WriteLine("3. Mark a task as complete");
        Console.WriteLine("4. Save and Exit");
        Console.WriteLine("------------------------------");
    }

    private void AddTask()
    {
        Console.Clear();
        Console.WriteLine("--- Add New Task ---");
        
        Console.Write("Enter task description: ");
        string description = Console.ReadLine();

        Console.Write("Enter due date (YYYY-MM-DD): ");
        DateTime dueDate;
        while (!DateTime.TryParse(Console.ReadLine(), out dueDate))
        {
            Console.Write("Invalid format. Use YYYY-MM-DD: ");
        }

        Console.Write("Enter priority (High, Medium, Low): ");
        string priority = Console.ReadLine();

        Task newTask = new Task
        {
            Description = description,
            DueDate = dueDate,
            Priority = priority,
            IsComplete = false
        };

        tasks.Add(newTask);
        Console.WriteLine("\nTask added successfully! Press any key to continue.");
        Console.ReadKey();
    }

    private void ViewTasks()
    {
        Console.Clear();
        Console.WriteLine("--- Current Tasks ---");
        
        // Sort tasks by priority (High > Medium > Low) and then by due date
        var sortedTasks = tasks
            .OrderByDescending(t => t.Priority.ToLower() == "high")
            .ThenByDescending(t => t.Priority.ToLower() == "medium")
            .ThenBy(t => t.DueDate)
            .ToList();

        if (sortedTasks.Any())
        {
            for (int i = 0; i < sortedTasks.Count; i++)
            {
                Task task = sortedTasks[i];
                string status = task.IsComplete ? "[COMPLETE]" : "[PENDING]";
                Console.WriteLine($"\n{i + 1}. {status}");
                Console.WriteLine($"   Description: {task.Description}");
                Console.WriteLine($"   Due Date: {task.DueDate.ToShortDateString()}");
                Console.WriteLine($"   Priority: {task.Priority}");
            }
        }
        else
        {
            Console.WriteLine("No tasks found. Add a new task from the menu.");
        }

        Console.WriteLine("\nPress any key to return to the menu.");
        Console.ReadKey();
    }

    private void MarkTaskComplete()
    {
        Console.Clear();
        ViewTasks();
        if (!tasks.Any()) return;

        Console.Write("\nEnter the number of the task to mark as complete: ");
        if (int.TryParse(Console.ReadLine(), out int taskNumber) && taskNumber > 0 && taskNumber <= tasks.Count)
        {
            tasks[taskNumber - 1].IsComplete = true;
            Console.WriteLine("\nTask marked as complete! Press any key to continue.");
        }
        else
        {
            Console.WriteLine("\nInvalid task number. Press any key to try again.");
        }
        Console.ReadKey();
    }

    private void SaveTasks()
    {
        try
        {
            using (StreamWriter writer = new StreamWriter(DataFilePath))
            {
                foreach (var task in tasks)
                {
                    writer.WriteLine($"{task.Description}|{task.DueDate.ToShortDateString()}|{task.Priority}|{task.IsComplete}");
                }
            }
            Console.WriteLine("Tasks successfully saved to tasks.txt.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error saving tasks: {ex.Message}");
        }
    }

    private void LoadTasks()
    {
        if (File.Exists(DataFilePath))
        {
            try
            {
                tasks.Clear();
                string[] lines = File.ReadAllLines(DataFilePath);
                foreach (string line in lines)
                {
                    string[] parts = line.Split('|');
                    if (parts.Length == 4)
                    {
                        Task loadedTask = new Task
                        {
                            Description = parts[0],
                            DueDate = DateTime.Parse(parts[1]),
                            Priority = parts[2],
                            IsComplete = bool.Parse(parts[3])
                        };
                        tasks.Add(loadedTask);
                    }
                }
                Console.WriteLine($"Loaded {tasks.Count} tasks from file.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading tasks: {ex.Message}");
            }
        }
    }
}

// Entry point of the program
class Program
{
    static void Main(string[] args)
    {
        var scheduler = new TaskScheduler();
        scheduler.Run();
    }
}