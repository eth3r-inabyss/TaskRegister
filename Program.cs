using System;

public class Program
{
    static void Main()
    {
        GestorTarefas gestor = new GestorTarefas();
        bool continuar = true;

        Console.WriteLine("==================================");
        Console.WriteLine("        GESTOR DE TAREFAS");
        Console.WriteLine("==================================");

        while (continuar)
        {
            Console.WriteLine();
            Console.WriteLine("Comandos disponíveis:");
            Console.WriteLine("RT <descrição>  - Registar uma tarefa");
            Console.WriteLine("LT              - Listar as tarefas");
            Console.WriteLine("MT <ID>         - Marcar uma tarefa como concluída");
            Console.WriteLine("Q               - Terminar o programa");
            Console.Write("> ");

            string entrada = (Console.ReadLine() ?? "").Trim();

            if (entrada == "")
                continue;

            int posicaoEspaco = entrada.IndexOf(' ');
            string comando;
            string argumento;

            if (posicaoEspaco == -1)
            {
                comando = entrada.ToUpper();
                argumento = "";
            }
            else
            {
                comando = entrada.Substring(0, posicaoEspaco).ToUpper();
                argumento = entrada.Substring(posicaoEspaco + 1).Trim();
            }

            switch (comando)
            {
                case "RT":
                {
                    if (argumento == "")
                    {
                        Console.Write("Introduza a descrição da tarefa: ");
                        argumento = (Console.ReadLine() ?? "").Trim();
                    }

                    if (argumento == "")
                        Console.WriteLine("A descrição não pode estar vazia.");
                    else
                    {
                        int id = gestor.RegistarTarefa(argumento);

                        if (id == -1)
                        {
                            Console.WriteLine("Não é possível registar mais tarefas.");
                        }
                        else
                        {
                            Console.WriteLine("Tarefa registada. O identificador é: " + id);
                        }
                    }

                    break;
                }

                case "LT":
                    gestor.ListarTarefas();
                    break;

                case "MT":
                {
                    if (argumento == "")
                    {
                        Console.Write("Introduza o ID da tarefa: ");
                        argumento = (Console.ReadLine() ?? "").Trim();
                    }

                    int idTarefa;

                    if (int.TryParse(argumento, out idTarefa))
                    {
                        bool encontrada = gestor.MarcarTarefaConcluida(idTarefa);

                        if (encontrada)
                            Console.WriteLine("Tarefa marcada como concluída.");
                        else
                            Console.WriteLine("Não foi encontrada uma tarefa com esse ID.");
                    }
                    else
                        Console.WriteLine("ID inválido.");

                    break;
                }

                case "Q":
                    Console.WriteLine("A terminar o programa. Até à próxima!");
                    continuar = false;
                    break;

                default:
                    Console.WriteLine("Comando inválido. Usa RT, LT, MT ou Q.");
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
