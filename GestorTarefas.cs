
public class GestorTarefas
{
    private Tarefa[] tarefas;
    private int quantidadeTarefas;
    private int proximoId;

    public GestorTarefas()
    {
        tarefas = new Tarefa[100];
        quantidadeTarefas = 0;
        proximoId = 1;
    }

    // Regista uma tarefa e devolve o seu identificador
    public int RegistarTarefa(string descricao)
    {
        if (quantidadeTarefas >= tarefas.Length)
        {
            return -1;
        }

        int id = proximoId;

        tarefas[quantidadeTarefas] = new Tarefa(id, descricao);
        quantidadeTarefas++;
        proximoId++;

        return id;
    }

    // Lista todas as tarefas
    public void ListarTarefas()
    {
        if (quantidadeTarefas == 0)
        {
            Console.WriteLine("Ainda não existem tarefas registadas.");
            return;
        }

        Console.WriteLine("Tarefas registadas:");

        for (int i = 0; i < quantidadeTarefas; i++)
        {
            string estado;

            if (tarefas[i].Concluida)
            {
                estado = "Concluída";
            }
            else
            {
                estado = "Pendente";
            }

            Console.WriteLine(
                "ID: " + tarefas[i].Id +
                " | Descrição: " + tarefas[i].Descricao +
                " | Estado: " + estado
            );
        }
    }

    // Procura uma tarefa pelo ID e marca-a como concluída
    public bool MarcarTarefaConcluida(int id)
    {
        for (int i = 0; i < quantidadeTarefas; i++)
        {
            if (tarefas[i].Id == id)
            {
                tarefas[i].MarcarConcluida();
                return true;
            }
        }

        return false;
    }
}