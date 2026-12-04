# Lab3Uml – Wine Cellar (C# Console App)

## Run
```bash
cd Lab3Uml
dotnet run
```

## Files
- `Program.cs` – classic template (namespace renamed `MyApp` → `Lab3Uml`), 3 parts:
  1. **Data types**: string, char, int, double, float, decimal, bool, var, casting, const
  2. **Methods**: void / with parameters / with return value
  3. **Class & objects**: 3 `WineBottle` objects, calls to their methods
- `WineBottle.cs` – the class: 6 private fields, 6 properties (with validation, one read-only), 2 constructors, 4 methods

## Demo / Q&A cheat sheet
| Question | Answer |
|---|---|
| Field vs property? | Field = private variable. Property = public get/set access to it, can validate (Vintage, Price). |
| Why private fields? | Encapsulation: the object controls its own data. |
| Constructor? | Same name as the class, no return type, runs with `new`. Here: default + parameterized (overloading). |
| `this`? | The current object; distinguishes field `this.name` from parameter `name`. |
| `static`? | `Main` and Part 2 methods belong to the class, no object needed. `WineBottle` methods are instance methods. |
| Read-only property? | `IsOpened` has only `get`; only `Open()` can change it. |
| double vs decimal? | decimal is more precise, used for money (`m` suffix); float needs `f`. |
