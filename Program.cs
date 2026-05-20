using Task2Modules.Modules;
using Task2Modules;

Console.WriteLine("=== Тест 1: нормальный запуск ===");
var loader = new ModuleLoader();
loader.Register(new ValidationModule());
loader.Register(new ReportModule());
loader.Register(new ExportModule());
loader.LoadAll();

Console.WriteLine("\n=== Тест 2: отсутствующий модуль ===");
var loader2 = new ModuleLoader();
loader2.Register(new ReportModule()); // ValidationModule не зарегистрирован!
loader2.LoadAll();

Console.WriteLine("\n=== Тест 3: цикл зависимостей ===");
var loader3 = new ModuleLoader();
loader3.Register(new CyclicModuleA());
loader3.Register(new CyclicModuleB());
loader3.LoadAll();