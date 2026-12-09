public class TaskItem
{
    public string Description { get; private set; }
    public bool Completed { get; private set; }

    // Construtor
    public TaskItem(string description)
    {
        Description = description;
        Completed = false;
    }

    // Marca a tarefa como concluída
    public void MarkCompleted() { Completed = true; }
}
