# TaskRegister

A simple command-line task manager built with **C# and .NET**. It allows users to register tasks, list them and mark them as completed through a straightforward command-based interface.

## Features

- **Register Tasks:** Create tasks with a custom description.
- **List Tasks:** Display all registered tasks, including their IDs, descriptions and completion status.
- **Complete Tasks:** Mark an existing task as completed using its unique ID.
- **Command-Based Interface:** Interact with the application through simple commands.
- **Input Validation:** Handles empty descriptions, invalid IDs and unrecognized commands.

## Technologies

- C#
- .NET
- Console Application

## Getting Started

### Prerequisites

- [.NET SDK](https://dotnet.microsoft.com/download)

Verify your installation:

```bash
dotnet --version
```

### Installation

Clone the repository:

```bash
git clone https://github.com/YOUR_USERNAME/TaskRegister.git
cd TaskRegister
```

### Running the Application

Run the project using:

```bash
dotnet run
```

## Usage

Once the application starts, it displays the available commands:

| Command | Description |
|---|---|
| `RT <description>` | Register a new task. |
| `LT` | List all registered tasks. |
| `MT <ID>` | Mark a task as completed. |
| `Q` | Exit the application. |

### Examples

**1. Register a task**

```text
> RT Study C#
Task registered. The identifier is: 1
```

You can also enter `RT` without a description. The application will prompt you to provide one.

**2. List tasks**

```text
> LT

Registered tasks:
ID: 1 | Description: Study C# | Status: Pending
```

**3. Mark a task as completed**

```text
> MT 1
Task marked as completed.
```

**4. Exit the application**

```text
> Q
Exiting the application. See you next time!
```

## Project Structure

```text
TaskRegister/
├── Program.cs          # Application entry point and command handling
├── GestorTarefas.cs    # Task management logic
├── Tarefa.cs           # Task entity and its properties
├── TaskRegister.csproj # Project configuration
└── README.md
```

## Implementation Details

The application follows a simple object-oriented structure:

- **Program:** Handles user interaction, reads commands and delegates operations to the task manager.
- **GestorTarefas:** Manages task registration, listing and completion.
- **Tarefa:** Represents an individual task, storing its ID, description and completion status.

Tasks are stored in an in-memory array with a maximum capacity of **100 tasks**. Each task receives a unique, incrementing identifier during the application's execution.

## Limitations

- Tasks are stored in memory and are lost when the application terminates.
- The application supports a maximum of 100 tasks per execution.
- Tasks cannot currently be edited or deleted.
- There is no persistent storage or database integration.

## License

No license has been specified yet.
