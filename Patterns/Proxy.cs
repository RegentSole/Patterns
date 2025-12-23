// Proxy/IService.cs
using System;
using System.Threading;

public interface IService
{
    string GetData();
}

// Proxy/RealService.cs
public class RealService : IService
{
    public string GetData()
    {
        // Имитация "тяжелого" запроса
        Thread.Sleep(3000);
        return $"Данные от сервера. Время: {DateTime.Now:HH:mm:ss}";
    }
}

// Proxy/ProxyService.cs
public class ProxyService : IService
{
    private RealService _realService;
    private string _cachedData;
    private DateTime _lastAccessTime;
    private TimeSpan _cacheDuration = TimeSpan.FromSeconds(5);

    public ProxyService()
    {
        _realService = new RealService();
        _cachedData = null;
        _lastAccessTime = DateTime.MinValue;
    }

    public string GetData()
    {
        if (_cachedData == null ||
            DateTime.Now - _lastAccessTime > _cacheDuration)
        {
            Console.WriteLine("Запрос к реальному сервису (занимает 3 секунды)...");
            _cachedData = _realService.GetData();
            _lastAccessTime = DateTime.Now;
            return _cachedData;
        }

        Console.WriteLine("Возвращаем кэшированные данные (мгновенно)...");
        return _cachedData;
    }
}