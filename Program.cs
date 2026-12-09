using System;

public class Program
{
    static void Main()
    {
        TaskManager taskManager = new TaskManager();
        bool running = true;

        Console.WriteLine("==================================");
        Console.WriteLine("           TASK MANAGER");
        Console.WriteLine("==================================");

        while (running)
        {
            Console.WriteLine();
            Console.WriteLine("Available commands:");
            Console.WriteLine("RT <description>  - Register a task");
            Console.WriteLine("LT                - List the tasks");
            Console.WriteLine("MT <ID>           - Mark a task as completed");
            Console.WriteLine("Q                 - Exit the application");
            Console.Write("> ");

            string input = (Console.ReadLine() ?? "").Trim();

            if (input == "")
                continue;

            int spaceIndex = input.IndexOf(' ');
            string command;
            string argument;

            if (spaceIndex == -1)
            {
                command = input.ToUpper();
                argument = "";
            }
            else
            {
                command = input.Substring(0, spaceIndex).ToUpper();
                argument = input.Substring(spaceIndex + 1).Trim();
            }

            switch (command)
            {
                case "RT":
                {
                    if (argument == "")
                    {
                        Console.Write("Enter the task description: ");
                        argument = (Console.ReadLine() ?? "").Trim();
                    }

                    if (argument == "")
                        Console.WriteLine("The description cannot be empty.");
                    else
                    {
                        int id = taskManager.RegisterTask(argument);

                        if (id == -1)
                        {
                            Console.WriteLine("No more tasks can be registered.");
                        }
                        else
                        {
                            Console.WriteLine("Task registered. The identifier is: " + id);
                        }
                    }

                    break;
                }

                case "LT":
                    taskManager.ListTasks();
                    break;

                case "MT":
                {
                    if (argument == "")
                    {
                        Console.Write("Enter the task ID: ");
                        argument = (Console.ReadLine() ?? "").Trim();
                    }

                    int taskId;

                    if (int.TryParse(argument, out taskId))
                    {
                        bool found = taskManager.MarkTaskCompleted(taskId);

                        if (found)
                            Console.WriteLine("Task marked as completed.");
                        else
                            Console.WriteLine("No task was found with that ID.");
                    }
                    else
                        Console.WriteLine("Invalid ID.");

                    break;
                }

                case "Q":
                    Console.WriteLine("Exiting the application. See you next time!");
                    running = false;
                    break;

                default:
                    Console.WriteLine("Invalid command. Use RT, LT, MT or Q.");
                    break;
            }
        }
    }
}


// ToUpper():
// Converte todas as letras de uma string para maiúsculas.
// Exemplo: "rt".ToUpper() resulta em "RT".

// Trim():
// Remove espaços em branco do início e do fim da string.
// Exemplo: "  RT Estudar C#  ".Trim() resulta em "RT Estudar C#".

// IndexOf(' '):
// Procura o primeiro espaço na string e devolve a sua posição.
// As posições começam em 0. Se não encontrar o espaço, devolve -1.
// Exemplo: em "RT Estudar C#", o primeiro espaço está na posição 2.

// Substring(inicio, quantidade):
// Extrai uma parte da string, começando na posição indicada,
// pelo número de caracteres indicado.
// Exemplo: "RT Estudar C#".Substring(0, 2) resulta em "RT".

// Substring(inicio):
// Extrai a string desde a posição indicada até ao fim.
// Exemplo: "RT Estudar C#".Substring(3) resulta em "Estudar C#".
