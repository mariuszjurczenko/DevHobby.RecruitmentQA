namespace DevHobby.RecruitmentQA;

public interface IEmailService
{
    Task SendAsync(string to, string subject, string body);
}

public class SmtpEmailService : IEmailService
{
    public Task SendAsync(string to, string subject, string body)
    {
        Console.WriteLine($"[SMTP] {to}: {subject}");
        return Task.CompletedTask;
    }
}

public class SendGridEmailService : IEmailService
{
    public Task SendAsync(string to, string subject, string body)
    {
        Console.WriteLine($"[SendGrid] {to}: {subject}");
        return Task.CompletedTask;
    }
}

public abstract class BaseRepository<T> where T : class
{
    protected readonly List<T> _store = new();

    public abstract T? GetById(int id);
    public abstract void Add(T entity);

    public virtual IReadOnlyList<T> GetAll() => _store.AsReadOnly();

    public void AddRange(IEnumerable<T> entities)
    {
        foreach (var e in entities) Add(e);
    }
}

public class UserRepository : BaseRepository<UserEntity>
{
    public override UserEntity? GetById(int id)
        => _store.FirstOrDefault(u => u.Id == id);

    public override void Add(UserEntity user)
    {
        if (_store.Any(u => u.Id == user.Id))
            throw new InvalidOperationException($"User {user.Id} already exists.");
        _store.Add(user);
    }
}

public class ProductRepository : BaseRepository<ProductEntity>
{
    public override ProductEntity? GetById(int id)
        => _store.FirstOrDefault(p => p.Id == id);

    public override void Add(ProductEntity product)
    {
        if (product.Price <= 0)
            throw new ArgumentException("Price must be > 0");
        _store.Add(product);
    }
}

public interface ILogger
{
    void Log(string message);
    void LogWarning(string message) => Log($"[WARN] {message}");
    void LogError(string message) => Log($"[ERROR] {message}");
}

public class UserEntity
{
    public int Id { get; init; }
    public required string Name { get; init; }
}

public class ProductEntity
{
    public int Id { get; init; }
    public required string Name { get; init; }
    public decimal Price { get; init; }
}
