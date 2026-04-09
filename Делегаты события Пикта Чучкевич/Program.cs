using System;
using System.Collections.Generic;
using System.Linq;

public enum NewsCategory
{
    Politics,
    Technology,
    Sports,
    Health,
    Science,
    Art
}

public class NewsEventArgs : EventArgs
{
    public NewsCategory Category { get; }
    public string Message { get; }

    public NewsEventArgs(NewsCategory category, string message)
    {
        Category = category;
        Message = message;
    }
}
public class NewsProvider
{
    public event EventHandler<NewsEventArgs> NewsPublished;

    private readonly Random _random = new Random();
    private readonly Dictionary<NewsCategory, string[]> _newsDatabase = new Dictionary<NewsCategory, string[]>
    {
        { NewsCategory.Politics, new[] { "Принят новый закон о цифровых активах", "Прошли дебаты кандидатов в президенты", "Подписано торговое соглашение" } },
        { NewsCategory.Technology, new[] { "Представлен процессор нового поколения", "ИИ научился писать код на C#", "Квантовый компьютер решил задачу тысячелетия" } },
        { NewsCategory.Sports, new[] { "Сборная одержала волевую победу", "Установлен мировой рекорд в марафоне", "Трансферный рынок закрылся сделкой" } },
        { NewsCategory.Health, new[] { "Ученые нашли способ замедлить старение", "Разработана вакцина от гриппа", "Медики подтвердили пользу сна" } },
        { NewsCategory.Science, new[] { "Марсоход обнаружил следы океана", "Запущен космический телескоп", "Физики открыли новую частицу" } },
        { NewsCategory.Art, new[] { "Картина нейросети продана на аукционе", "Открылась выставка цифрового искусства", "Найден эскиз великого мастера" } }
    };
    public void PublishRandomNews(NewsCategory category)
    {
        string[] messages = _newsDatabase[category];
        string randomMessage = messages[_random.Next(messages.Length)];

        Console.WriteLine($"\n[СИСТЕМА]: Публикация новости в категории {category}...");
        NewsPublished?.Invoke(this, new NewsEventArgs(category, randomMessage));
    }
}
public class Client
{
    private readonly string _name;
    private readonly List<NewsCategory> _subscriptions = new List<NewsCategory>();

    public Client(string name) => _name = name;

    public void Subscribe(NewsCategory category)
    {
        if (!_subscriptions.Contains(category)) _subscriptions.Add(category);
    }

    public void OnNewsReceived(object sender, NewsEventArgs e)
    {
        if (_subscriptions.Contains(e.Category))
        {
            Console.WriteLine($"\n>>> УВЕДОМЛЕНИЕ ДЛЯ {_name.ToUpper()}:");
            Console.WriteLine($">>> {e.Message}");
        }
    }
}
class Program
{
    static void Main()
    {
        NewsProvider provider = new NewsProvider();
        var categories = Enum.GetValues(typeof(NewsCategory)).Cast<NewsCategory>().ToArray();

        Console.Write("Введите ваше имя: ");
        string name = Console.ReadLine();
        Client userClient = new Client(string.IsNullOrWhiteSpace(name) ? "Пользователь" : name);
        provider.NewsPublished += userClient.OnNewsReceived;

        Console.WriteLine("\nДоступные категории:");
        for (int i = 0; i < categories.Length; i++) Console.WriteLine($"{i} - {categories[i]}");

        Console.WriteLine("\nВыберите категории для подписки (через пробел, например: 0 1 4):");
        var inputs = Console.ReadLine()?.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (inputs != null)
        {
            foreach (var input in inputs)
                if (int.TryParse(input, out int idx) && idx >= 0 && idx < categories.Length)
                    userClient.Subscribe(categories[idx]);
        }
        while (true)
        {
            Console.WriteLine("Введите номер категории (0-5) для генерации новости.");
            Console.WriteLine("Чтобы выйти, введите 'q'.");
            Console.Write("Ваш выбор: ");

            string choice = Console.ReadLine();

            if (choice?.ToLower() == "q") break;

            if (int.TryParse(choice, out int catIdx) && catIdx >= 0 && catIdx < categories.Length)
            {
                provider.PublishRandomNews(categories[catIdx]);
            }
            else
            {
                Console.WriteLine("Ошибка: введите число от 0 до 5 или 'q'.");
            }
        }

        Console.WriteLine("Работа программы завершена.");
    }
}