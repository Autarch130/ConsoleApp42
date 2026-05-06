using System;
using System.Collections.Generic;
using System.Threading;

namespace CityResourceSystem
{
    public class TreeType
    {
        public string Name { get; }
        public string Color { get; }
        public byte[] TextureData { get; }

        public TreeType(string name, string color, byte[] textureData)
        {
            Name = name;
            Color = color;
            TextureData = textureData;
        }

        public void Draw(int x, int y)
        {
            Console.WriteLine($"Рисуем {Name} цвета {Color} в координатах ({x}, {y}). Размер текстуры: {TextureData.Length} байт.");
        }
    }

    public class Tree
    {
        private int _x;
        private int _y;
        private TreeType _type;

        public Tree(int x, int y, TreeType type)
        {
            _x = x;
            _y = y;
            _type = type;
        }

        public void Draw()
        {
            _type.Draw(_x, _y);
        }
    }

    public static class TreeFactory
    {
        private static Dictionary<string, TreeType> _treeTypes = new Dictionary<string, TreeType>();

        public static TreeType GetTreeType(string name, string color, int textureSize)
        {
            string key = $"{name}_{color}";

            if (!_treeTypes.ContainsKey(key))
            {
                byte[] textureData = new byte[textureSize];
                new Random().NextBytes(textureData);

                _treeTypes[key] = new TreeType(name, color, textureData);
                Console.WriteLine($"[Flyweight] Создан новый тип дерева: {key} (размер текстуры: {textureSize} байт)");
            }

            return _treeTypes[key];
        }

        public static int GetTreeTypeCount()
        {
            return _treeTypes.Count;
        }
    }

    public interface ICamera
    {
        string GetStream(string accessToken);
    }

    public class RealCamera : ICamera
    {
        private string _cameraId;

        public RealCamera(string cameraId)
        {
            _cameraId = cameraId;
            Console.WriteLine($"  [RealCamera] Камера {_cameraId}: инициализация... (тяжелый процесс)");
            Thread.Sleep(2000);
            Console.WriteLine($"  [RealCamera] Камера {_cameraId}: готова к работе.");
        }

        public string GetStream(string accessToken)
        {
            return $"Поток с камеры {_cameraId}: LIVE-трансляция в формате 4K";
        }
    }

    public class CameraProxy : ICamera
    {
        private string _cameraId;
        private RealCamera _realCamera;
        private string _validToken = "secure_token_123";

        public CameraProxy(string cameraId)
        {
            _cameraId = cameraId;
            Console.WriteLine($"[Proxy] Создан прокси для камеры {_cameraId}. Реальная камера пока не загружена.");
        }

        public string GetStream(string accessToken)
        {
            if (string.IsNullOrEmpty(accessToken) || accessToken != _validToken)
            {
                Console.WriteLine($"[Proxy] ОТКАЗАНО: Неверный токен доступа для камеры {_cameraId}");
                return "Ошибка доступа: недействительный токен";
            }

            Console.WriteLine($"[Proxy] Токен принят. Запрос к камере {_cameraId}");

            if (_realCamera == null)
            {
                Console.WriteLine($"[Proxy] Первый вызов - инициализируем RealCamera {_cameraId}");
                _realCamera = new RealCamera(_cameraId);
            }

            string result = _realCamera.GetStream(accessToken);
            Console.WriteLine($"[Proxy] Лог: {DateTime.Now:HH:mm:ss} - Камера {_cameraId} - трансляция выдана");

            return result;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("=== Система управления городскими ресурсами ===\n");

            Console.WriteLine("--- 1. Создание парка с деревьями (Flyweight) ---");

            var trees = new List<Tree>();
            int treeCount = 100000;

            for (int i = 0; i < treeCount; i++)
            {
                int x = i % 1000;
                int y = i / 1000;

                TreeType type;

                if (i % 2 == 0)
                {
                    type = TreeFactory.GetTreeType("Дуб", "Зеленый", 1024);
                }
                else
                {
                    type = TreeFactory.GetTreeType("Береза", "Светло-зеленый", 896);
                }

                trees.Add(new Tree(x, y, type));
            }

            Console.WriteLine($"\n[Статистика Flyweight]");
            Console.WriteLine($"Всего создано деревьев: {trees.Count:N0}");
            Console.WriteLine($"Уникальных типов деревьев (TreeType): {TreeFactory.GetTreeTypeCount()}");
            Console.WriteLine($"Экономия памяти: {treeCount} деревьев используют всего {TreeFactory.GetTreeTypeCount()} легковеса(ов)");

            Console.WriteLine("\n[Пример отрисовки первых 5 деревьев:]");
            for (int i = 0; i < 5; i++)
            {
                trees[i].Draw();
            }

            Console.WriteLine("\n--- 2. Система видеонаблюдения (Proxy) ---");

            var cameras = new ICamera[]
            {
                new CameraProxy("Камера_Северный_парк"),
                new CameraProxy("Камера_Южный_парк"),
                new CameraProxy("Камера_Центральная_площадь"),
                new CameraProxy("Камера_Восточный_район"),
                new CameraProxy("Камера_Западный_район")
            };

            string correctToken = "secure_token_123";
            string wrongToken = "hacker_token";

            Console.WriteLine("\n[Попытка доступа с НЕВЕРНЫМ токеном:]");
            string result1 = cameras[0].GetStream(wrongToken);
            Console.WriteLine($"Результат: {result1}\n");

            Console.WriteLine("[Доступ с ВЕРНЫМ токеном к первой камере:]");
            string result2 = cameras[0].GetStream(correctToken);
            Console.WriteLine($"Результат: {result2}\n");

            Console.WriteLine("[Доступ с ВЕРНЫМ токеном ко второй камере:]");
            string result3 = cameras[1].GetStream(correctToken);
            Console.WriteLine($"Результат: {result3}\n");

            Console.WriteLine("[Повторный доступ к первой камере (уже инициализирована):]");
            string result4 = cameras[0].GetStream(correctToken);
            Console.WriteLine($"Результат: {result4}\n");

            Console.WriteLine("=== ИТОГОВАЯ СТАТИСТИКА ===");
            Console.WriteLine($"Flyweight: {treeCount:N0} деревьев используют {TreeFactory.GetTreeTypeCount()} легковесных объектов");
            Console.WriteLine($"Proxy: 5 прокси-камер, из которых реально инициализированы только 2 (первая и вторая)");
            Console.WriteLine("Экономия ресурсов: тяжелая инициализация камер выполняется только при реальном обращении.");
        }
    }
}