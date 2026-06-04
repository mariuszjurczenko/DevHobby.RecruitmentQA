namespace DevHobby.RecruitmentQA;

public class OrderServiceBad
{
    private readonly SqlOrderRepositoryBad _repository = new SqlOrderRepositoryBad();
    private readonly SmtpEmailServiceBad _email = new SmtpEmailServiceBad();

    public void PlaceOrder(int userId, decimal amount)
    {
        _repository.Save(userId, amount);
        _email.Send(userId, amount);
    }
}

public class SqlOrderRepositoryBad
{
    public void Save(int userId, decimal amount)
        => Console.WriteLine($"[DB] Saving order: user={userId}, amount={amount}");
}

public class SmtpEmailServiceBad
{
    public void Send(int userId, decimal amount)
        => Console.WriteLine($"[SMTP] Sending confirmation to user {userId}");
}

// Krok 1
public interface IOrderRepository
{
    void Save(int userId, decimal amount);
    IReadOnlyList<(int UserId, decimal Amount)> GetAll();
}

public interface IEmailNotifier
{
    void SendConfirmation(int userId, decimal amount);
}

// Krok 2
public class SqlOrderRepository : IOrderRepository
{
    private readonly List<(int, decimal)> _orders = new();

    public void Save(int userId, decimal amount)
    {
        _orders.Add((userId, amount));
        Console.WriteLine($"[DB] Order saved: user={userId}, amount={amount:C}");
    }

    public IReadOnlyList<(int UserId, decimal Amount)> GetAll()
        => _orders.AsReadOnly();
}

public class SmtpEmailNotifier : IEmailNotifier
{
    public void SendConfirmation(int userId, decimal amount)
        => Console.WriteLine($"[SMTP] Confirmation sent to user {userId}, amount: {amount:C}");
}

// Krok 3:
public class OrderService
{
    private readonly IOrderRepository _repository;
    private readonly IEmailNotifier _notifier;

    public OrderService(IOrderRepository repository, IEmailNotifier notifier)
    {
        _repository = repository;
        _notifier = notifier;
    }

    public void PlaceOrder(int userId, decimal amount)
    {
        if (amount <= 0)
            throw new ArgumentException("Amount must be > 0");

        _repository.Save(userId, amount);
        _notifier.SendConfirmation(userId, amount);
    }
}

public class InMemoryOrderRepository : IOrderRepository
{
    private readonly List<(int, decimal)> _orders = new();

    public void Save(int userId, decimal amount)
        => _orders.Add((userId, amount));

    public IReadOnlyList<(int UserId, decimal Amount)> GetAll()
        => _orders.AsReadOnly();
}

public class FakeEmailNotifier : IEmailNotifier
{
    public List<(int UserId, decimal Amount)> SentEmails { get; } = new();

    public void SendConfirmation(int userId, decimal amount)
        => SentEmails.Add((userId, amount));
}
