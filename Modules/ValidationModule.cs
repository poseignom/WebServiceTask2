namespace Task2Modules.Modules
{
    // Модуль проверки данных. Ни от кого не зависит.
    public class ValidationModule : IModule
    {
        public string Name => "ValidationModule";
        public string[] Dependencies => Array.Empty<string>(); // нет зависимостей

        public void Initialize()
        {
            Console.WriteLine("[ValidationModule] Запущен — правила проверки данных загружены");
        }
    }
}