namespace DevHobby.RecruitmentQA;

public static class LinqLazy
{
    public static void LazyEvaluationDemo()
    {
        var products = GetProducts();

        var expensiveQuery = products
            .Where(p => p.Price > 100)
            .OrderBy(p => p.Name);

        var result = expensiveQuery.ToList();

        Console.WriteLine($"Znaleziono: {result.Count} produktów");
    }

    public static void CommonPitfalls()
    {
        var products = GetProducts();

        var filtered = products.Where(p => p.Price > 100);
        var count = filtered.Count(); 
        var first = filtered.First(); 

        var filteredList = products.Where(p => p.Price > 100).ToList();
        var count2 = filteredList.Count;
        var first2 = filteredList.First();
    }

    private static IQueryable<Product> GetProducts()
    {
        return new List<Product>
        {
            new(1, "Laptop",  3999m, "Electronics", 5),
            new(2, "Mouse",    99m, "Electronics", 50),
            new(3, "Desk",   599m, "Furniture",   10),
            new(4, "Chair",  299m, "Furniture",   15),
        }.AsQueryable();
    }
}

public record Product(int Id, string Name, decimal Price, string Category, int Stock);
