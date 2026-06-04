namespace DevHobby.RecruitmentQA;

public class AddressClass
{
    public string Street { get; set; } = "";
    public string City { get; set; } = "";
}

public record Address(string Street, string City);

public static class RecordDemo
{
    public static void Demo()
    { 
        var r1 = new Address("Marszalkowska 1", "Warszawa");
        var r2 = new Address("Marszalkowska 1", "Warszawa");
        Console.WriteLine(r1 == r2); // true

        var a1 = new AddressClass { Street = "Marszalkowska 1", City = "Warszawa" };
        var a2 = new AddressClass { Street = "Marszalkowska 1", City = "Warszawa" };
        Console.WriteLine(a1 == a2); // false

        var r3 = r1 with { City = "Krakow" };
        Console.WriteLine(r3);
    }
}

public record Money
{
    public decimal Amount { get; init; }
    public string Currency { get; init; }

    public Money(decimal amount, string currency)
    {
        if (amount <= 0)
            throw new ArgumentException("Amount must be > 0", nameof(amount));
        if (string.IsNullOrWhiteSpace(currency))
            throw new ArgumentException("Currency required", nameof(currency));
        Amount = amount;
        Currency = currency;
    }

    public Money Add(Money other)
    {
        if (Currency != other.Currency)
            throw new InvalidOperationException($"Cannot add {Currency} and {other.Currency}");
        return this with { Amount = Amount + other.Amount };
    }
    public override string ToString() => $"{Amount:N2} {Currency}";
}
