<p align="center">
  <img src="assets/readme/banner.png" alt="TaskRegister: a simple command-line task manager" width="100%">
</p>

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
git clone https://github.com/eth3r-inabyss/TaskRegister.git
cd TaskRegister
```

### Running the Application

Run the project using:

```bash
dotnet run
```

## Usage

Once the application starts, it displays the available commands:

<table width="100%">
  <thead>
    <tr>
      <th colspan="2" align="left">Command</th>
      <th align="left">Description</th>
    </tr>
  </thead>
  <tbody>
    <tr>
      <td width="72" align="center"><img src="assets/brand/icons/cmd-rt.png" alt="RT" width="40"></td>
      <td width="30%"><code>RT &lt;description&gt;</code></td>
      <td>Register a new task.</td>
    </tr>
    <tr>
      <td width="72" align="center"><img src="assets/brand/icons/cmd-lt.png" alt="LT" width="40"></td>
      <td><code>LT</code></td>
      <td>List all registered tasks.</td>
    </tr>
    <tr>
      <td width="72" align="center"><img src="assets/brand/icons/cmd-mt.png" alt="MT" width="40"></td>
      <td><code>MT &lt;ID&gt;</code></td>
      <td>Mark a task as completed.</td>
    </tr>
    <tr>
      <td width="72" align="center"><img src="assets/brand/icons/cmd-q.png" alt="Q" width="40"></td>
      <td><code>Q</code></td>
      <td>Exit the application.</td>
    </tr>
  </tbody>
</table>

<img src="assets/illustrations/terminal-session.png" alt="Example session: RT Study C#, LT, MT 1 and Q" width="100%">

### Examples

The command menu is printed again before every prompt; the examples below leave it out for brevity.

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
├── assets/             # Logo, banner, diagrams and other visual assets
├── Program.cs          # Application entry point and command handling
├── TaskManager.cs      # Task management logic
├── TaskItem.cs         # Task entity and its properties
├── TaskRegister.csproj # Project configuration
└── README.md
```

## Implementation Details

The application follows a simple object-oriented structure:

- **Program:** Handles user interaction, reads commands and delegates operations to the task manager.
- **TaskManager:** Manages task registration, listing and completion.
- **TaskItem:** Represents an individual task, storing its ID, description and completion status.

<img src="assets/diagrams/classes.png" alt="Class diagram: Program uses TaskManager, which holds up to 100 TaskItem objects" width="100%">

### Command loop

`Program` reads a line, splits it into a command and an argument, and handles it according to the command until `Q` is entered.

<img src="assets/diagrams/command-loop.png" alt="Flow diagram of the command loop in Program.Main" width="100%">

### Storage

Tasks are stored in an in-memory list with no fixed capacity. The list grows dynamically as tasks are created. Each task receives a unique, incrementing identifier during the application's execution.
> [NOTE!]
> Outdated image: it still shows the old 100-task limit. It will be updated soon.

<!-- ![old diagram](old-link.png) -->

### Task lifecycle

A task starts as pending when it is registered and becomes completed when marked with `MT`.

<img src="assets/diagrams/task-states.png" alt="Task states: Pending to Completed" width="100%">

## Limitations

- Tasks are stored in memory and are lost when the application terminates. 
- The application supports a maximum of 100 tasks per execution `✓ Overcome`
- Tasks cannot currently be edited or deleted.
- There is no persistent storage or database integration.

## License

No license has been specified yet.
