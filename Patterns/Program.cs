// Program.cs
using System;
using System.Threading;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("=== Демонстрация паттернов ===\n");

        Console.WriteLine("1. Prototype (Клонирование 3D-объектов):");
        DemonstratePrototype();

        Console.WriteLine("\n2. State (Кофейный автомат):");
        DemonstrateState();

        Console.WriteLine("\n3. Mediator (Чат):");
        DemonstrateMediator();

        Console.WriteLine("\n4. Decorator (Онлайн-заказ):");
        DemonstrateDecorator();

        Console.WriteLine("\n5. Proxy (Кэширование запросов):");
        DemonstrateProxy();
    }

    static void DemonstratePrototype()
    {
        var originalSphere = new Sphere(0, 0, 0, 10, "Red");
        Console.WriteLine($"Оригинал: {originalSphere.GetInfo()}");

        var clonedSphere = (Sphere)originalSphere.Clone();
        clonedSphere.SetPosition(5, 5, 5);
        clonedSphere.SetColor("Blue"); // Используем метод вместо прямого присваивания
        Console.WriteLine($"Клон: {clonedSphere.GetInfo()}");

        // Проверяем, что оригинал не изменился
        Console.WriteLine($"Оригинал после изменения клона: {originalSphere.GetInfo()}");

        // Дополнительный пример с кубом
        Console.WriteLine("\nДополнительный пример с Cube:");
        var originalCube = new Cube(1, 2, 3, 5, "Green");
        var clonedCube = (Cube)originalCube.Clone();
        clonedCube.SetPosition(10, 20, 30);
        clonedCube.SetColor("Yellow");

        Console.WriteLine($"Оригинальный куб: {originalCube.GetInfo()}");
        Console.WriteLine($"Клонированный куб: {clonedCube.GetInfo()}");
    }

    static void DemonstrateState()
    {
        var machine = new CoffeeMachine();

        Console.WriteLine("Клиент 1:");
        machine.InsertCoin();
        machine.SelectDrink("Капучино");
        machine.DispenseDrink();
        machine.Reset();

        Console.WriteLine("\nКлиент 2:");
        machine.InsertCoin();
        machine.SelectDrink("Эспрессо");
        machine.DispenseDrink();
        machine.InsertCoin(); // Начинаем новый заказ
    }

    static void DemonstrateMediator()
    {
        var mediator = new ChatMediator();

        var user1 = new ChatUser("Анна");
        var user2 = new ChatUser("Борис");
        var user3 = new ChatUser("Виктор");

        mediator.RegisterUser(user1);
        mediator.RegisterUser(user2);
        mediator.RegisterUser(user3);

        Console.WriteLine();
        user1.Send("Привет всем!");
        Console.WriteLine();
        user2.Send("Привет! Как дела?");
    }

    static void DemonstrateDecorator()
    {
        IOrder order = new BaseOrder(100);
        Console.WriteLine($"Базовый заказ: {order.GetDescription()}, Цена: {order.GetPrice()}");

        order = new ExpressDeliveryDecorator(order, 30);
        Console.WriteLine($"С доставкой: {order.GetDescription()}, Цена: {order.GetPrice()}");

        order = new GiftWrapDecorator(order, 20);
        Console.WriteLine($"С упаковкой: {order.GetDescription()}, Цена: {order.GetPrice()}");

        order = new DrinkDecorator(order, 15, "Кола");
        Console.WriteLine($"С напитком: {order.GetDescription()}, Цена: {order.GetPrice()}");
    }

    static void DemonstrateProxy()
    {
        var proxy = new ProxyService();

        Console.WriteLine("Первый вызов (должен быть медленным):");
        var data1 = proxy.GetData();
        Console.WriteLine($"Результат: {data1}");

        Console.WriteLine("\nВторой вызов через 2 секунды (должен быть быстрым):");
        Thread.Sleep(2000);
        var data2 = proxy.GetData();
        Console.WriteLine($"Результат: {data2}");

        Console.WriteLine("\nТретий вызов через 4 секунды (должен быть медленным):");
        Thread.Sleep(4000);
        var data3 = proxy.GetData();
        Console.WriteLine($"Результат: {data3}");
    }
}