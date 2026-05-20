namespace Task2Modules.Modules
{
    // Модуль отчётов. Требует чтобы сначала запустился ValidationModule.
    public class ReportModule : IModule
    {
        public string Name => "ReportModule";
        public string[] Dependencies => new[] { "ValidationModule" };

        public void Initialize()
        {
            Console.WriteLine("[ReportModule] Запущен — формирование отчётов готово");
        }
    }
}