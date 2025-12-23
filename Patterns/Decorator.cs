// Decorator/IOrder.cs
public interface IOrder
{
    decimal GetPrice();
    string GetDescription();
}

// Decorator/BaseOrder.cs
public class BaseOrder : IOrder
{
    private decimal _basePrice;

    public BaseOrder(decimal basePrice)
    {
        _basePrice = basePrice;
    }

    public decimal GetPrice() => _basePrice;

    public string GetDescription() => "Базовый заказ";
}

// Decorator/OrderDecorator.cs
public abstract class OrderDecorator : IOrder
{
    protected IOrder _order;

    protected OrderDecorator(IOrder order)
    {
        _order = order;
    }

    public virtual decimal GetPrice() => _order.GetPrice();
    public virtual string GetDescription() => _order.GetDescription();
}

// Decorator/ConcreteDecorators.cs
public class ExpressDeliveryDecorator : OrderDecorator
{
    private decimal _deliveryCost;

    public ExpressDeliveryDecorator(IOrder order, decimal deliveryCost)
        : base(order)
    {
        _deliveryCost = deliveryCost;
    }

    public override decimal GetPrice() =>
        _order.GetPrice() + _deliveryCost;

    public override string GetDescription() =>
        _order.GetDescription() + ", экспресс-доставка";
}

public class GiftWrapDecorator : OrderDecorator
{
    private decimal _wrapCost;

    public GiftWrapDecorator(IOrder order, decimal wrapCost)
        : base(order)
    {
        _wrapCost = wrapCost;
    }

    public override decimal GetPrice() =>
        _order.GetPrice() + _wrapCost;

    public override string GetDescription() =>
        _order.GetDescription() + ", упаковка подарка";
}

public class DrinkDecorator : OrderDecorator
{
    private decimal _drinkCost;
    private string _drinkName;

    public DrinkDecorator(IOrder order, decimal drinkCost, string drinkName)
        : base(order)
    {
        _drinkCost = drinkCost;
        _drinkName = drinkName;
    }

    public override decimal GetPrice() =>
        _order.GetPrice() + _drinkCost;

    public override string GetDescription() =>
        _order.GetDescription() + $", напиток: {_drinkName}";
}