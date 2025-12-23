// Mediator/IChatMediator.cs
using System;
using System.Collections.Generic;

public interface IChatMediator
{
    void RegisterUser(IChatMember user);
    void SendMessage(string message, IChatMember sender);
}

// Mediator/IChatMember.cs
public interface IChatMember
{
    string Name { get; }
    void Send(string message);
    void Receive(string message, string senderName);
    void SetMediator(IChatMediator mediator);
}

// Mediator/ChatMediator.cs
public class ChatMediator : IChatMediator
{
    private List<IChatMember> _users = new();

    public void RegisterUser(IChatMember user)
    {
        _users.Add(user);
        user.SetMediator(this);
        Console.WriteLine($"Пользователь {user.Name} присоединился к чату.");
    }

    public void SendMessage(string message, IChatMember sender)
    {
        foreach (var user in _users.Where(u => u != sender))
        {
            user.Receive(message, sender.Name);
        }
    }
}

// Mediator/ChatUser.cs
public class ChatUser : IChatMember
{
    private IChatMediator _mediator;
    public string Name { get; }

    public ChatUser(string name)
    {
        Name = name;
    }

    public void SetMediator(IChatMediator mediator)
    {
        _mediator = mediator;
    }

    public void Send(string message)
    {
        Console.WriteLine($"{Name} отправляет: {message}");
        _mediator?.SendMessage(message, this);
    }

    public void Receive(string message, string senderName)
    {
        Console.WriteLine($"{Name} получил от {senderName}: {message}");
    }
}