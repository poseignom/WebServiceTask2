namespace Task2Modules.Modules
{
    // Специально созданные модули для демонстрации цикла:
    // A зависит от B, B зависит от A — это цикл!
    public class CyclicModuleA : IModule
    {
        public string Name => "CyclicModuleA";
        public string[] Dependencies => new[] { "CyclicModuleB" };
        public void Initialize() => Console.WriteLine("[CyclicModuleA] Запущен");
    }

    public class CyclicModuleB : IModule
    {
        public string Name => "CyclicModuleB";
        public string[] Dependencies => new[] { "CyclicModuleA" };
        public void Initialize() => Console.WriteLine("[CyclicModuleB] Запущен");
    }
}