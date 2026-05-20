using Task2Modules.Modules;

namespace Task2Modules
{
    public class ModuleLoader
    {
        private readonly Dictionary<string, IModule> _modules = new();

        public void Register(IModule module)
        {
            _modules[module.Name] = module;
        }

        public void LoadAll()
        {
            // Шаг 1 — проверяем что все зависимости существуют
            foreach (var module in _modules.Values)
            {
                foreach (var dep in module.Dependencies)
                {
                    if (!_modules.ContainsKey(dep))
                    {
                        Console.WriteLine($"Ошибка: модуль '{module.Name}' требует '{dep}', но он не найден!");
                        return;
                    }
                }
            }

            // Шаг 2 — строим порядок запуска
            var sorted = new List<string>();
            var visited = new HashSet<string>();
            var inProgress = new HashSet<string>();

            foreach (var name in _modules.Keys)
            {
                if (!visited.Contains(name))
                {
                    if (!Visit(name, visited, inProgress, sorted))
                        return; // была ошибка цикла — останавливаемся
                }
            }

            // Шаг 3 — запускаем в правильном порядке
            Console.WriteLine("\nПорядок запуска модулей:");
            foreach (var name in sorted)
            {
                Console.Write("  ");
                _modules[name].Initialize();
            }
        }

        private bool Visit(string name, HashSet<string> visited, HashSet<string> inProgress, List<string> sorted)
        {
            // Если модуль сейчас в процессе обхода — есть цикл!
            if (inProgress.Contains(name))
            {
                Console.WriteLine($"Ошибка: обнаружен цикл зависимостей через модуль '{name}'!");
                return false;
            }

            if (visited.Contains(name)) return true;

            inProgress.Add(name);

            foreach (var dep in _modules[name].Dependencies)
            {
                if (!Visit(dep, visited, inProgress, sorted))
                    return false;
            }

            inProgress.Remove(name);
            visited.Add(name);
            sorted.Add(name);
            return true;
        }
    }
}