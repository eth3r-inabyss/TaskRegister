
public class TaskManager
{
    private List<TaskItem> tasks = new List<TaskItem>();
    private int taskCount;

	// Constructor
    public TaskManager() {}

    // Regista uma tarefa e devolve o id/identificador
    public int RegisterTask(string description)
	{
		tasks.Add(new TaskItem(description));
		return (tasks.Count);
	}

    // Lista todas as tasks
    public void ListTasks()
    {
        if (tasks.Count == 0)
        {
            Console.WriteLine("No tasks have been registered yet.");
            return;
        }

        Console.WriteLine("Registered tasks:");

        for (int i = 0; i < tasks.Count; i++)
        {
            Console.WriteLine(
                "ID: " + (i + 1)+
                " | Description: " + tasks[i].Description +
                " | Status: " + ((tasks[i].Completed) ? "Completed" : "Pending")
            );
        }
    }

    // Procura uma tarefa pelo ID e marca-a como concluída
    public bool MarkTaskCompleted(int id)
    {
       if (id > tasks.Count || id < 1)
		   return (false);

	   tasks[id - 1].MarkCompleted();
	   return (true);
    }
}
