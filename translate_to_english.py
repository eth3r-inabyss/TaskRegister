#!/usr/bin/env python3
"""Passa o TaskRegister para inglês: mensagens do ecrã, nomes de classes/métodos/variáveis
e nomes dos ficheiros .cs. Percorre o diretório indicado (por defeito, o atual).

Uso:
    python translate_to_english.py [diretorio] [--dry-run]

NÃO traduz comentários. Faz commit (ou backup) antes de correr.
"""
import os
import re
import sys

args = [a for a in sys.argv[1:] if not a.startswith("--")]
DRY = "--dry-run" in sys.argv
ROOT = args[0] if args else "."
EXTS = {".cs", ".md", ".py"}                       # tipos de ficheiro processados
SKIP_DIRS = {".git", "bin", "obj", "node_modules", "__pycache__"}
SKIP_FILES = {os.path.basename(__file__)}

# 1) Textos completos, aplicados ANTES dos nomes (alguns contêm a palavra "Tarefa").
def menu(cmd, text):  # mantém o alinhamento do menu (o hífen na mesma coluna)
    return f"{cmd:<18}- {text}"

STRINGS = [
    ("        GESTOR DE TAREFAS", " " * 11 + "TASK MANAGER"),
    ("Comandos disponíveis:", "Available commands:"),
    ("RT <descrição>  - Registar uma tarefa", menu("RT <description>", "Register a task")),
    ("LT              - Listar as tarefas", menu("LT", "List the tasks")),
    ("MT <ID>         - Marcar uma tarefa como concluída", menu("MT <ID>", "Mark a task as completed")),
    ("Q               - Terminar o programa", menu("Q", "Exit the application")),
    ("Introduza a descrição da tarefa: ", "Enter the task description: "),
    ("A descrição não pode estar vazia.", "The description cannot be empty."),
    ("Não é possível registar mais tarefas.", "No more tasks can be registered."),
    ("Tarefa registada. O identificador é: ", "Task registered. The identifier is: "),
    ("Introduza o ID da tarefa: ", "Enter the task ID: "),
    ("Tarefa marcada como concluída.", "Task marked as completed."),
    ("Não foi encontrada uma tarefa com esse ID.", "No task was found with that ID."),
    ("ID inválido.", "Invalid ID."),
    ("A terminar o programa. Até à próxima!", "Exiting the application. See you next time!"),
    ("Comando inválido. Usa RT, LT, MT ou Q.", "Invalid command. Use RT, LT, MT or Q."),
    ("Ainda não existem tarefas registadas.", "No tasks have been registered yet."),
    ("Tarefas registadas:", "Registered tasks:"),
    ("├── GestorTarefas.cs    # ", f"├── {'TaskManager.cs':<20}# "),   # mantém a árvore do README alinhada
    ("├── Tarefa.cs           # ", f"├── {'TaskItem.cs':<20}# "),
    ('"Concluída"', '"Completed"'),
    ('"Pendente"', '"Pending"'),
    ('" | Descrição: "', '" | Description: "'),
    ('" | Estado: "', '" | Status: "'),
]

# 2) Identificadores (palavra inteira).
IDENTS = {
    "GestorTarefas": "TaskManager", "Tarefa": "TaskItem",
    "RegistarTarefa": "RegisterTask", "ListarTarefas": "ListTasks",
    "MarcarTarefaConcluida": "MarkTaskCompleted", "MarcarConcluida": "MarkCompleted",
    "quantidadeTarefas": "taskCount", "proximoId": "nextId", "tarefas": "tasks",
    "Descricao": "Description", "descricao": "description",
    "Concluida": "Completed", "concluida": "completed",
    "gestor": "taskManager", "continuar": "running", "entrada": "input",
    "posicaoEspaco": "spaceIndex", "comando": "command", "argumento": "argument",
    "idTarefa": "taskId", "encontrada": "found", "estado": "status",
}
IDENT_RE = re.compile(r"\b(" + "|".join(sorted(IDENTS, key=len, reverse=True)) + r")\b")
FILE_RENAMES = {"GestorTarefas.cs": "TaskManager.cs", "Tarefa.cs": "TaskItem.cs"}

changed, renamed = [], []
for folder, dirs, files in os.walk(ROOT):
    dirs[:] = [d for d in dirs if d not in SKIP_DIRS]
    for name in files:
        path = os.path.join(folder, name)
        if name in SKIP_FILES or os.path.splitext(name)[1] not in EXTS:
            continue
        with open(path, encoding="utf-8", newline="") as fh:   # newline="" preserva CRLF
            original = fh.read()                                 # utf-8 preserva o BOM
        text = original
        for old, new in STRINGS:
            text = text.replace(old, new)
        text = IDENT_RE.sub(lambda m: IDENTS[m.group(1)], text)
        if text != original:
            changed.append(path)
            if not DRY:
                with open(path, "w", encoding="utf-8", newline="") as fh:
                    fh.write(text)
        if name in FILE_RENAMES:
            renamed.append((path, os.path.join(folder, FILE_RENAMES[name])))

if not DRY:
    for old, new in renamed:
        os.rename(old, new)

print(("[dry-run] " if DRY else "") + f"{len(changed)} ficheiro(s) alterado(s):")
for p in changed:
    print("  ~", p)
for old, new in renamed:
    print("  >", old, "->", new)
