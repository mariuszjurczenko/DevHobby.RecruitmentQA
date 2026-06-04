namespace DevHobby.RecruitmentQA;

public class ExceptionGuidelines
{
    // Rzucaj gdy: warunek wskazuje na BUG w kodzie (nie na dane użytkownika)
    public void ProcessOrder(Order? order)
    {
        // caller przekazał null, to BUG callera
        ArgumentNullException.ThrowIfNull(order);

        // nieprawidłowe dane wejściowe od callera
        if (order.Amount <= 0)
            throw new ArgumentOutOfRangeException(nameof(order.Amount),
                "Amount must be > 0");

        // zły stan obiektu
        if (order.Status == OrderStatus.Cancelled)
            throw new InvalidOperationException(
                $"Cannot process cancelled order #{order.Id}");
    }

    // Zwracaj Result/null/bool gdy: brak = normalny przypadek
    public Order? FindOrder(int id)
    {
        // Nie znaleziono = normalny case — nie rzucaj wyjątku
        return _orders.FirstOrDefault(o => o.Id == id);
    }

    private readonly List<Order> _orders = new();
}

public class DomainException(string message) : Exception(message);

public class OrderNotFoundException(int orderId)
    : DomainException($"Order #{orderId} not found.")
{
    public int OrderId { get; } = orderId;
}

public class InsufficientInventoryException(string product, int requested, int available)
    : DomainException($"Product '{product}': requested {requested}, available {available}.")
{
    public string ProductName { get; } = product;
    public int Requested { get; } = requested;
    public int Available { get; } = available;
}

public class OrderProcessor
{
    public async Task ProcessAsync(int orderId)
    {
        try
        {
            await DoProcessAsync(orderId);
        }
        // Łap selektywnie — tylko to co umiesz obsłużyć
        catch (OrderNotFoundException ex)
        {
            Console.WriteLine($"Order not found: {ex.OrderId}");
            // Loguj, zwróć 404, etc.
        }
        catch (InsufficientInventoryException ex)
        {
            Console.WriteLine($"Not enough stock for {ex.ProductName}");
            // Loguj, powiadom warehouse, etc.
        }
        // NIE rób catch(Exception) bez re-throw lub logowania
        // NIE łap wyjątków żeby je zignorować (puste catch {})
    }

    private Task DoProcessAsync(int id) => Task.CompletedTask;
}

public class Order
{
    public int Id { get; init; }
    public decimal Amount { get; init; }
    public OrderStatus Status { get; init; }
}

public enum OrderStatus { Pending, Confirmed, Shipped, Cancelled }
