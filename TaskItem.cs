public class TaskItem
{
    private readonly int id;
    private readonly string description;
    private bool completed;

    // Propriedades só de leitura
    public int Id
    {
        get { return id; }
    }

    public string Description
    {
        get { return description; }
    }

    public bool Completed
    {
        get { return completed; }
    }

    // Construtor
    public TaskItem(int id, string description)
    {
        this.id = id;
        this.description = description;
        completed = false;
    }

    // Marca a tarefa como concluída
    public void MarkCompleted()
    {
        completed = true;
    }
}