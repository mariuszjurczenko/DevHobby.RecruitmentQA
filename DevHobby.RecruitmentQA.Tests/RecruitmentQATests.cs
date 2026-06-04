namespace DevHobby.RecruitmentQA.Tests;

public class InterfaceVsAbstractTests
{
    [Fact]
    public void SmtpEmailService_Implements_IEmailService()
    {
        IEmailService service = new SmtpEmailService();
        var task = service.SendAsync("test@test.pl", "Test", "Body");
        Assert.NotNull(task);
    }

    [Fact]
    public void UserRepository_InheritsFrom_BaseRepository()
    {
        var repo = new UserRepository();
        repo.Add(new UserEntity { Id = 1, Name = "Jan" });

        var result = repo.GetById(1);

        Assert.NotNull(result);
        Assert.Equal("Jan", result.Name);
    }

    [Fact]
    public void UserRepository_GetAll_ReturnsAllAdded()
    {
        var repo = new UserRepository();
        repo.Add(new UserEntity { Id = 1, Name = "Jan" });
        repo.Add(new UserEntity { Id = 2, Name = "Anna" });

        Assert.Equal(2, repo.GetAll().Count);
    }

    [Fact]
    public void UserRepository_AddDuplicate_ThrowsInvalidOperation()
    {
        var repo = new UserRepository();
        repo.Add(new UserEntity { Id = 1, Name = "Jan" });

        Assert.Throws<InvalidOperationException>(
            () => repo.Add(new UserEntity { Id = 1, Name = "Jan Duplikat" }));
    }
}

public class DependencyInjectionTests
{
    [Fact]
    public void OrderService_PlaceOrder_SavesAndSendsEmail()
    {
        var repo = new InMemoryOrderRepository();
        var notifier = new FakeEmailNotifier();
        var service = new OrderService(repo, notifier);

        service.PlaceOrder(userId: 1, amount: 299.99m);

        Assert.Single(repo.GetAll());
        Assert.Equal(1, repo.GetAll()[0].UserId);
        Assert.Single(notifier.SentEmails);
        Assert.Equal(1, notifier.SentEmails[0].UserId);
    }

    [Fact]
    public void OrderService_NegativeAmount_ThrowsArgumentException()
    {
        var service = new OrderService(
            new InMemoryOrderRepository(),
            new FakeEmailNotifier());

        Assert.Throws<ArgumentException>(
            () => service.PlaceOrder(userId: 1, amount: -100m));
    }

    [Fact]
    public void OrderService_ZeroAmount_ThrowsArgumentException()
    {
        var service = new OrderService(
            new InMemoryOrderRepository(),
            new FakeEmailNotifier());

        Assert.Throws<ArgumentException>(
            () => service.PlaceOrder(userId: 1, amount: 0m));
    }
}

public class RecordVsClassTests
{
    [Fact]
    public void Record_ValueEquality_TwoIdenticalRecordsAreEqual()
    {
        var r1 = new Address("Marszalkowska 1", "Warszawa");
        var r2 = new Address("Marszalkowska 1", "Warszawa");

        Assert.Equal(r1, r2);
        Assert.True(r1 == r2);
        Assert.Equal(r1.GetHashCode(), r2.GetHashCode());
    }

    [Fact]
    public void Record_WithExpression_CreatesNewInstanceWithChange()
    {
        var original = new Address("Marszalkowska 1", "Warszawa");
        var modified = original with { City = "Krakow" };

        Assert.Equal("Warszawa", original.City);
        Assert.Equal("Krakow", modified.City);
        Assert.Equal(original.Street, modified.Street);
    }

    [Fact]
    public void Money_Add_SameCurrency_ReturnsSum()
    {
        var a = new Money(100m, "PLN");
        var b = new Money(50m, "PLN");

        var sum = a.Add(b);

        Assert.Equal(150m, sum.Amount);
        Assert.Equal("PLN", sum.Currency);
    }

    [Fact]
    public void Money_Add_DifferentCurrency_ThrowsInvalidOperation()
    {
        var pln = new Money(100m, "PLN");
        var eur = new Money(50m, "EUR");

        Assert.Throws<InvalidOperationException>(() => pln.Add(eur));
    }

    [Fact]
    public void Money_InvalidAmount_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() => new Money(0m, "PLN"));
        Assert.Throws<ArgumentException>(() => new Money(-1m, "PLN"));
    }
}

public class GenericsTests
{
    [Fact]
    public void Stack_Push_Pop_ReturnsLastItem()
    {
        var stack = new Stack<int>();
        stack.Push(1);
        stack.Push(2);
        stack.Push(3);

        Assert.Equal(3, stack.Pop());
        Assert.Equal(2, stack.Pop());
        Assert.Equal(1, stack.Count);
    }

    [Fact]
    public void Stack_Pop_Empty_ThrowsInvalidOperation()
    {
        var stack = new Stack<string>();

        Assert.Throws<InvalidOperationException>(() => stack.Pop());
    }

    [Fact]
    public void Stack_WorksWithStrings()
    {
        var stack = new Stack<string>();
        stack.Push("hello");
        stack.Push("world");

        Assert.Equal("world", stack.Pop());
    }

    [Fact]
    public void Result_Ok_IsSuccess()
    {
        var result = Result<int>.Ok(42);

        Assert.True(result.IsSuccess);
        Assert.Equal(42, result.Value);
        Assert.Null(result.Error);
    }

    [Fact]
    public void Result_Fail_IsNotSuccess()
    {
        var result = Result<int>.Fail("Something went wrong");

        Assert.False(result.IsSuccess);
        Assert.Equal("Something went wrong", result.Error);
    }

    [Fact]
    public void Result_Map_TransformsValue()
    {
        var result = Result<int>.Ok(5)
            .Map(x => x * 2)
            .Map(x => $"Result: {x}");

        Assert.True(result.IsSuccess);
        Assert.Equal("Result: 10", result.Value);
    }

    [Fact]
    public void Result_Map_OnFailure_PropagatesError()
    {
        var result = Result<int>.Fail("error")
            .Map(x => x * 2);

        Assert.False(result.IsSuccess);
        Assert.Equal("error", result.Error);
    }
}

public class ExceptionHandlingTests
{
    [Fact]
    public void OrderNotFoundException_ContainsOrderId()
    {
        var ex = new OrderNotFoundException(42);

        Assert.Equal(42, ex.OrderId);
        Assert.Contains("42", ex.Message);
    }

    [Fact]
    public void InsufficientInventoryException_ContainsDetails()
    {
        var ex = new InsufficientInventoryException("Laptop", 10, 3);

        Assert.Equal("Laptop", ex.ProductName);
        Assert.Equal(10, ex.Requested);
        Assert.Equal(3, ex.Available);
    }

    [Fact]
    public void ExceptionGuidelines_NullOrder_ThrowsArgumentNull()
    {
        var processor = new ExceptionGuidelines();

        Assert.Throws<ArgumentNullException>(
            () => processor.ProcessOrder(null));
    }

    [Fact]
    public void ExceptionGuidelines_NegativeAmount_ThrowsArgumentOutOfRange()
    {
        var processor = new ExceptionGuidelines();
        var order = new Order { Id = 1, Amount = -50m, Status = OrderStatus.Pending };

        Assert.Throws<ArgumentOutOfRangeException>(() => processor.ProcessOrder(order));
    }
}

public class IDisposableTests
{
    [Fact]
    public void DatabaseConnection_AfterDispose_ThrowsObjectDisposed()
    {
        var conn = new DatabaseConnection("Server=test;Password=test123");
        conn.Dispose();

        Assert.Throws<ObjectDisposedException>(() => conn.ExecuteQuery("SELECT 1"));
    }

    [Fact]
    public void DatabaseConnection_Using_DisposesAutomatically()
    {
        DatabaseConnection? capturedRef = null;

        using (var conn = new DatabaseConnection("Server=test;Password=test123"))
        {
            capturedRef = conn;
            conn.ExecuteQuery("SELECT 1");
        }

        Assert.Throws<ObjectDisposedException>(() => capturedRef.ExecuteQuery("SELECT 2"));
    }
}

public class SrpTests
{
    private class FakeUserRepo : IUserRepository
    {
        private readonly Dictionary<string, string> _users = new();
        public void Save(string email, string hash) => _users[email] = hash;
        public bool Exists(string email) => _users.ContainsKey(email);
    }

    private class FakeEmailSender : IWelcomeEmailSender
    {
        public List<string> SentTo { get; } = new();
        public Task SendAsync(string email) { SentTo.Add(email); return Task.CompletedTask; }
    }

    [Fact]
    public async Task Register_ValidUser_SavesAndSendsEmail()
    {
        var repo = new FakeUserRepo();
        var sender = new FakeEmailSender();
        var service = new UserRegistrationService(
            new UserValidator(),
            new Sha256PasswordHasher(),
            repo,
            sender);

        await service.RegisterAsync(new RegisterUserCommand("jan@test.pl", "Password123!"));

        Assert.True(repo.Exists("jan@test.pl"));
        Assert.Contains("jan@test.pl", sender.SentTo);
    }

    [Fact]
    public async Task Register_InvalidEmail_ThrowsArgumentException()
    {
        var service = new UserRegistrationService(
            new UserValidator(),
            new Sha256PasswordHasher(),
            new FakeUserRepo(),
            new FakeEmailSender());

        await Assert.ThrowsAsync<ArgumentException>(
            () => service.RegisterAsync(new RegisterUserCommand("nie-email", "Password123!")));
    }

    [Fact]
    public async Task Register_DuplicateUser_ThrowsInvalidOperation()
    {
        var repo = new FakeUserRepo();
        var service = new UserRegistrationService(
            new UserValidator(),
            new Sha256PasswordHasher(),
            repo,
            new FakeEmailSender());

        await service.RegisterAsync(new RegisterUserCommand("jan@test.pl", "Password123!"));

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.RegisterAsync(new RegisterUserCommand("jan@test.pl", "Password123!")));
    }

    [Fact]
    public void PasswordHasher_HashAndVerify_WorksCorrectly()
    {
        var hasher = new Sha256PasswordHasher();
        var hash = hasher.Hash("MySecretPassword");

        Assert.True(hasher.Verify("MySecretPassword", hash));
        Assert.False(hasher.Verify("WrongPassword", hash));
    }
}
