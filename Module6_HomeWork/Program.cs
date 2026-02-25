#region STRATEGY

public interface IPaymentStrategy
{
    void Pay(decimal amount);
}

public class PaymentStrategy : IPaymentStrategy
{
    private string type;

    public PaymentStrategy(string type)
    {
        this.type = type;
    }

    public void Pay(decimal amount)
    {
        Console.WriteLine("Оплата " + amount + "tg выполнена через " + type);
    }
}

public class PaymentContext
{
    public IPaymentStrategy Strategy { get; set; }

    public void Execute(decimal amount)
    {
        if (Strategy == null)
        {
            Console.WriteLine("Стратегия не выбрана!");
            return;
        }

        Strategy.Pay(amount);
    }
}

#endregion

#region OBSERVER

public interface IObserver
{
    void Update(string currency, decimal rate);
}

public interface ISubject
{
    void Attach(IObserver o);
    void Detach(IObserver o);
    void Notify(string c, decimal r);
}

public class CurrencyExchange : ISubject
{
    private List<IObserver> observers = new List<IObserver>();

    public void Attach(IObserver o)
    {
        observers.Add(o);
    }

    public void Detach(IObserver o)
    {
        observers.Remove(o);
    }

    public void SetRate(string c, decimal r)
    {
        Console.WriteLine("\nКурс " + c + " изменён: " + r);
        Notify(c, r);
    }

    public void Notify(string c, decimal r)
    {
        foreach (IObserver o in observers)
        {
            o.Update(c, r);
        }
    }
}

public class ExchangeObserver : IObserver
{
    private string name;

    public ExchangeObserver(string name)
    {
        this.name = name;
    }

    public void Update(string c, decimal r)
    {
        Console.WriteLine(name + " получил обновление " + c + ": " + r);
    }
}

#endregion

class Program
{
    static void Main()
    {
        Console.WriteLine("=== STRATEGY ===");

        PaymentContext context = new PaymentContext();

        Dictionary<string, string> strategies =
            new Dictionary<string, string>();

        strategies.Add("1", "Банковская карта");
        strategies.Add("2", "PayPal");
        strategies.Add("3", "Криптовалюта");

        Console.WriteLine("1-Карта  2-PayPal  3-Крипта");
        string choice = Console.ReadLine();

        if (strategies.ContainsKey(choice))
            context.Strategy = new PaymentStrategy(strategies[choice]);
        else
            return;

        context.Execute(10000);

        Console.WriteLine("\n=== OBSERVER ===");

        CurrencyExchange exchange = new CurrencyExchange();

        IObserver bank = new ExchangeObserver("Банк");
        IObserver investor = new ExchangeObserver("Инвестор");
        IObserver office = new ExchangeObserver("Обменник");

        exchange.Attach(bank);
        exchange.Attach(investor);
        exchange.Attach(office);

        exchange.SetRate("USD", 470);
        exchange.Detach(investor);
        exchange.SetRate("BTC", 25000000);
    }
}