using System;
using System.Collections.Generic;

class ToDoItem
{
    public int Id { get; set; }
    public string Task { get; set; }
    public bool IsDone { get; set; }
}

class Program
{
    static List<ToDoItem> tasks = new List<ToDoItem>();
    static int nextId = 1;

    static void Main(string[] args)
    {
        Console.Title = "To-Do List App";
        ShowMenu();
    }

    static void ShowMenu()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("====== TO-DO LIST APP ======");
            Console.WriteLine("1. View Tasks");
            Console.WriteLine("2. Add Task");
            Console.WriteLine("3. Mark Task as Done");
            Console.WriteLine("4. Delete Task");
            Console.WriteLine("5. Exit");
            Console.Write("\nChoose an option: ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1": ViewTasks(); break;
                case "2": AddTask(); break;
                case "3": MarkTaskDone(); break;
                case "4": DeleteTask(); break;
                case "5": Environment.Exit(0); break;
                default:
                    Console.WriteLine("Invalid choice. Press Enter to continue...");
                    Console.ReadLine();
                    break;
            }
        }
    }

    static void ViewTasks()
    {
        Console.Clear();
        Console.WriteLine("====== YOUR TASKS ======");

        if (tasks.Count == 0)
        {
            Console.WriteLine("No tasks yet! Add some.");
        }
        else
        {
            foreach (var task in tasks)
            {
                Console.WriteLine($"{task.Id}. [{(task.IsDone ? "✔" : " ")}] {task.Task}");
            }
        }

        Console.WriteLine("\nPress Enter to return to menu...");
        Console.ReadLine();
    }

    static void AddTask()
    {
        Console.Clear();
        Console.WriteLine("====== ADD NEW TASK ======");
        Console.Write("Enter task description: ");
        string description = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(description))
        {
            Console.WriteLine("Task cannot be empty. Press Enter...");
            Console.ReadLine();
            return;
        }

        tasks.Add(new ToDoItem
        {
            Id = nextId++,
            Task = description,
            IsDone = false
        });

        Console.WriteLine("Task added! Press Enter...");
        Console.ReadLine();
    }

    static void MarkTaskDone()
    {
        Console.Clear();
        Console.WriteLine("====== MARK TASK AS DONE ======");
        Console.Write("Enter task ID: ");

        if (int.TryParse(Console.ReadLine(), out int id))
        {
            var task = tasks.Find(t => t.Id == id);
            if (task != null)
            {
                task.IsDone = true;
                Console.WriteLine("Task marked as done! Press Enter...");
            }
            else
            {
                Console.WriteLine("Task not found. Press Enter...");
            }
        }
        else
        {
            Console.WriteLine("Invalid input. Press Enter...");
        }

        Console.ReadLine();
    }

    static void DeleteTask()
    {
        Console.Clear();
        Console.WriteLine("====== DELETE TASK ======");
        Console.Write("Enter task ID: ");

        if (int.TryParse(Console.ReadLine(), out int id))
        {
            var task = tasks.Find(t => t.Id == id);
            if (task != null)
            {
                tasks.Remove(task);
                Console.WriteLine("Task deleted! Press Enter...");
            }
            else
            {
                Console.WriteLine("Task not found. Press Enter...");
            }
        }
        else
        {
            Console.WriteLine("Invalid input. Press Enter...");
        }

        Console.ReadLine();
    }
}
