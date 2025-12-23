// State/ICoffeeMachineState.cs
using System;

public interface ICoffeeMachineState
{
    void InsertCoin(CoffeeMachine machine);
    void SelectDrink(CoffeeMachine machine, string drink);
    void DispenseDrink(CoffeeMachine machine);
    void Reset(CoffeeMachine machine);
}

// State/States.cs
public class WaitingForCoinState : ICoffeeMachineState
{
    public void InsertCoin(CoffeeMachine machine)
    {
        Console.WriteLine("Монета принята. Выберите напиток.");
        machine.SetState(new DrinkSelectionState());
    }

    public void SelectDrink(CoffeeMachine machine, string drink) =>
        Console.WriteLine("Сначала внесите монету.");

    public void DispenseDrink(CoffeeMachine machine) =>
        Console.WriteLine("Сначала внесите монету и выберите напиток.");

    public void Reset(CoffeeMachine machine) =>
        Console.WriteLine("Автомат уже в состоянии ожидания.");
}

public class DrinkSelectionState : ICoffeeMachineState
{
    public void InsertCoin(CoffeeMachine machine) =>
        Console.WriteLine("Монета уже внесена.");

    public void SelectDrink(CoffeeMachine machine, string drink)
    {
        Console.WriteLine($"Выбран напиток: {drink}. Начинается выдача...");
        machine.SelectedDrink = drink;
        machine.SetState(new DispensingState());
    }

    public void DispenseDrink(CoffeeMachine machine) =>
        Console.WriteLine("Сначала выберите напиток.");

    public void Reset(CoffeeMachine machine)
    {
        Console.WriteLine("Выбор отменен. Возврат монеты.");
        machine.SetState(new WaitingForCoinState());
    }
}

public class DispensingState : ICoffeeMachineState
{
    public void InsertCoin(CoffeeMachine machine) =>
        Console.WriteLine("Подождите, идет выдача напитка.");

    public void SelectDrink(CoffeeMachine machine, string drink) =>
        Console.WriteLine("Подождите, идет выдача напитка.");

    public void DispenseDrink(CoffeeMachine machine)
    {
        Console.WriteLine($"Выдаем {machine.SelectedDrink}...");
        Thread.Sleep(1000);
        Console.WriteLine("Напиток выдан!");
        machine.SetState(new ReadyState());
    }

    public void Reset(CoffeeMachine machine) =>
        Console.WriteLine("Невозможно отменить во время выдачи.");
}

public class ReadyState : ICoffeeMachineState
{
    public void InsertCoin(CoffeeMachine machine)
    {
        Console.WriteLine("Автомат готов к следующему заказу.");
        machine.SetState(new WaitingForCoinState());
        machine.InsertCoin();
    }

    public void SelectDrink(CoffeeMachine machine, string drink) =>
        Console.WriteLine("Автомат завершает текущий цикл.");

    public void DispenseDrink(CoffeeMachine machine) =>
        Console.WriteLine("Напиток уже выдан.");

    public void Reset(CoffeeMachine machine)
    {
        Console.WriteLine("Возврат в состояние ожидания.");
        machine.SetState(new WaitingForCoinState());
    }
}

// State/CoffeeMachine.cs
public class CoffeeMachine
{
    private ICoffeeMachineState _currentState;
    public string SelectedDrink { get; set; }

    public CoffeeMachine()
    {
        _currentState = new WaitingForCoinState();
        SelectedDrink = string.Empty;
    }

    public void SetState(ICoffeeMachineState state)
    {
        _currentState = state;
    }

    public void InsertCoin() => _currentState.InsertCoin(this);
    public void SelectDrink(string drink) => _currentState.SelectDrink(this, drink);
    public void DispenseDrink() => _currentState.DispenseDrink(this);
    public void Reset() => _currentState.Reset(this);
}