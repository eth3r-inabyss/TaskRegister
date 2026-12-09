
public class TaskManager
{
    private TaskItem[] tasks;
    private int taskCount;
    private int nextId;

    public TaskManager()
    {
        tasks = new TaskItem[100];
        taskCount = 0;
        nextId = 1;
    }

    // Regista uma tarefa e devolve o seu identificador
    public int RegisterTask(string description)
    {
        if (taskCount >= tasks.Length)
        {
            return -1;
        }

        int id = nextId;

        tasks[taskCount] = new TaskItem(id, description);
        taskCount++;
        nextId++;

        return id;
    }

    // Lista todas as tasks
    public void ListTasks()
    {
        if (taskCount == 0)
        {
            Console.WriteLine("No tasks have been registered yet.");
            return;
        }

        Console.WriteLine("Registered tasks:");

        for (int i = 0; i < taskCount; i++)
        {
            string status;

            if (tasks[i].Completed)
            {
                status = "Completed";
            }
            else
            {
                status = "Pending";
            }

            Console.WriteLine(
                "ID: " + tasks[i].Id +
                " | Description: " + tasks[i].Description +
                " | Status: " + status
            );
        }
    }

    // Procura uma tarefa pelo ID e marca-a como concluída
    public bool MarkTaskCompleted(int id)
    {
        for (int i = 0; i < taskCount; i++)
        {
            if (tasks[i].Id == id)
            {
                tasks[i].MarkCompleted();
                return true;
            }
        }

        return false;
    }
}