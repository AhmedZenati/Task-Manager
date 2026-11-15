# Lab 01 MCLDP – Task Manager Report

Ahmed · Master 1 Software Engineering · Design Patterns

## 1. Description of the application

The application is a simple **Task Manager** written in C# with Windows Forms. The user can:

- add a task (title, description, optional due date);
- edit a task;
- delete a task;
- mark a task as done or not done.

Tasks are stored in a SQL Server database (Windows Authentication, ADO.NET).

The application uses a **3-tier architecture**:

| Layer | Project | Role |
| --- | --- | --- |
| Presentation | TaskManager.UI | Windows Forms screen (`MainForm`) |
| Business logic | TaskManager.BLL | Validation rules and task operations (`TaskService`) |
| Data access | TaskManager.DAL | SQL queries with ADO.NET (`TaskDal`, `Database`) |

Each layer only sees the layer just below it: the UI only references the BLL, and the BLL only references the DAL. The UI never uses a DAL class.

Each layer has its own task class: `TaskEntity` in the DAL and `TaskItem` in the BLL. The BLL converts one into the other, so the UI only ever sees `TaskItem`.

## 2. Patterns used

One pattern from each category: **Singleton** (creational), **Facade** (structural), **Strategy** (behavioral).

## 2.1 Singleton (creational)

**Where:** data access layer, class `Database`.

**Problem:** every database operation (get, add, update, delete) needs a connection and the same connection string. If each method wrote its own string and created its own connection setup, the code would be repeated and a change of server would need many edits.

**Why Singleton:** it guarantees there is only one object that knows the connection string, and everyone gets it through `Database.Instance`.

**Simpler alternative rejected:** writing the connection string in every method of `TaskDal`. This duplicates code and is easy to get wrong. A global variable was also rejected because anyone could change it.

**How it is implemented:**

- The constructor is `private`, so nobody can create a second object.
- A `static readonly` field holds the single instance.
- `Database.Instance.GetConnection()` returns a new `SqlConnection` each time. The Singleton shares the *configuration*, not an open connection, because ADO.NET already handles connection pooling and each operation should open and close its own connection.

**Layer:** data access.

## 2.2 Facade (structural)

**Where:** business layer, class `TaskService`.

**Problem:** the form should not know about SQL, `TaskDal`, or validation rules. If the UI called the DAL directly, business rules (for example "title is required") would end up inside button click events, and changing the database code would break the UI.

**Why Facade:** `TaskService` gives the UI one simple entry point (`GetAll`, `Add`, `Update`, `Delete`) and hides the details behind it.

**Simpler alternative rejected:** the UI calling `TaskDal` directly. It is shorter at first, but it mixes the layers, makes validation hard to reuse, and breaks the 3-tier rule.

**How it is implemented:**

- `MainForm` only holds a `TaskService` object and only uses BLL classes (`TaskItem` and the sort strategies).
- When the user clicks Add, `TaskService.Add()` validates the title, creates a `TaskItem`, converts it to a `TaskEntity`, and calls `TaskDal.Add()`.
- The result comes back as `(Success, Message)`; the form only shows the message if something went wrong.
- When the list is loaded, `TaskService.GetAll()` converts every `TaskEntity` from the DAL into a `TaskItem` before the UI sees it.

**Layer:** business logic.

## 2.3 Strategy (behavioral)

**Where:** business layer: the interface `ITaskSortStrategy` and the classes `SortByDueDate`, `SortByTitle` and `SortByStatus`. The UI only chooses one of them in the "Sort by" list.

**Problem:** the user wants to see the task list in different orders: by due date, by title, or by status (not done first).

**Why Strategy:** each sorting is a small class behind one interface. `TaskService` just calls `strategy.Sort(list)` and does not care which one it received. A new sorting is a new class, and no existing code changes.

**Simpler alternative rejected:** one `Sort` method with an `if` / `switch` on the sort name. It works for three sorts, but every new sort means editing that method, and it grows long. A different SQL `ORDER BY` for each choice was also rejected because it puts a display rule in the data access layer.

**How it is implemented:**

1. `ITaskSortStrategy` has a `Name` and one method: `Sort(List<TaskItem>)`.
2. Three classes implement it: `SortByDueDate` (tasks without a date last), `SortByTitle` (A to Z) and `SortByStatus` (not done first).
3. `MainForm` fills the "Sort by" list with one object of each strategy.
4. `TaskService.GetAll(strategy)` reads the tasks from the DAL, converts them to `TaskItem`, and returns `strategy.Sort(list)`.
5. When the user changes the choice, the form calls `GetAll` again with the new strategy.

Flow: user picks "Title" → `TaskService.GetAll(strategy)` → `TaskDal.GetAll()` → `strategy.Sort()` → grid shows the sorted list.

The service depends only on the `ITaskSortStrategy` interface, not on a concrete sorting, and the data access layer does no sorting at all.

**Layer:** business logic (interface and strategies); the presentation layer only picks one.

## 3. Summary

| Pattern | Category | Layer | Problem solved |
| --- | --- | --- | --- |
| Singleton | Creational | Data access | One place for the connection configuration |
| Facade | Structural | Business logic | Simple entry point, UI isolated from DAL |
| Strategy | Behavioral | Business logic → Presentation | Several sort orders chosen at run time, no if/switch |
