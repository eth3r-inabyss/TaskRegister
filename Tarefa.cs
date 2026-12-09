public class Tarefa
{
    private readonly int id;
    private readonly string descricao;
    private bool concluida;

    // Propriedades só de leitura
    public int Id
    {
        get { return id; }
    }

    public string Descricao
    {
        get { return descricao; }
    }

    public bool Concluida
    {
        get { return concluida; }
    }

    // Construtor
    public Tarefa(int id, string descricao)
    {
        this.id = id;
        this.descricao = descricao;
        concluida = false;
    }

    // Marca a tarefa como concluída
    public void MarcarConcluida()
    {
        concluida = true;
    }
}