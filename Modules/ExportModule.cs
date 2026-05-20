namespace Task2Modules.Modules
{
    // Модуль экспорта. Требует чтобы сначала запустился ReportModule.
    public class ExportModule : IModule
    {
        public string Name => "ExportModule";
        public string[] Dependencies => new[] { "ReportModule" };

        public void Initialize()
        {
            Console.WriteLine("[ExportModule] Запущен — экспорт данных в файл готов");
        }
    }
}