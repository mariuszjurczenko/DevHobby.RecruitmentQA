namespace DevHobby.RecruitmentQA;

public class OrderFetcher
{
    private readonly HttpClient _http;

    public OrderFetcher(HttpClient http) => _http = http;

    public async Task<string> GetOrderAsync(int orderId)
    {
        var response = await _http.GetAsync($"/api/orders/{orderId}");

        response.EnsureSuccessStatusCode();
        return await response.Content.ReadAsStringAsync();
    }
}

public class DeadlockDemo
{
    public static string GetDataBad()
    {
        return FetchDataAsync().Result; 
    }

    public static async Task<string> GetDataGoodAsync()
    {
        return await FetchDataAsync().ConfigureAwait(false);
    }

    private static async Task<string> FetchDataAsync()
    {
        await Task.Delay(100); // Symulacja I/O
        return "data";
    }
}

public class BestPracticesDemo
{
    // REGULA 1
    public async Task ProcessOrderAsync(int id)
    {
        var data = await FetchFromDbAsync(id);
        await SaveResultAsync(data);
    }

    private Task<string> FetchFromDbAsync(int id)
        => Task.FromResult($"data-{id}");

    private Task SaveResultAsync(string data)
        => Task.CompletedTask;

    // REGULA 2 
    public async void DangerousAsync()
    {
        await Task.Delay(100);
        throw new Exception("Ten wyjątek ZNIKNIE — nikt go nie złapie!");
    }

    // REGULA 3
    public async Task<(string Orders, string Users)> FetchBothAsync()
    {
        var ordersTask = FetchFromDbAsync(1);
        var usersTask = FetchFromDbAsync(2);

        await Task.WhenAll(ordersTask, usersTask);

        return (await ordersTask, await usersTask);
    }

    // CancellationToken
    public async Task LongOperationAsync(CancellationToken ct = default)
    {
        for (int i = 0; i < 100; i++)
        {
            ct.ThrowIfCancellationRequested();
            await Task.Delay(50, ct);
        }
    }
}

public class AsyncVoidPitfall
{
    public async Task<int> NoAwait()
    {
        return 42;
    }
}
