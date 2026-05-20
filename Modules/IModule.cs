namespace Task2Modules.Modules
{
    // IModule — это контракт (договор) для всех модулей.
    // Каждый модуль обязан реализовать эти три вещи:
    public interface IModule
    {
        // Имя модуля
        string Name { get; }

        // Список модулей от которых этот модуль зависит
        // Например ExportModule зависит от ReportModule
        string[] Dependencies { get; }

        // Метод инициализации — что модуль делает при запуске
        void Initialize();
    }
}