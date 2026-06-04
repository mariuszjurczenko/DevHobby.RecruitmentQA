namespace DevHobby.RecruitmentQA;

public class IntStackBad
{
    private readonly List<int> _items = new();
    public void Push(int item) => _items.Add(item);
    public int Pop()
    {
        if (_items.Count == 0)
            throw new InvalidOperationException("Stack is empty.");
        var item = _items[^1];
        _items.RemoveAt(_items.Count - 1);
        return item;
    }

    public int Peek() => _items.Count > 0
       ? _items[^1]
       : throw new InvalidOperationException("Stack is empty.");

    public int Count => _items.Count;
}

public class Stack<T>
{
    private readonly List<T> _items = new();

    public void Push(T item) => _items.Add(item);

    public T Pop()
    {
        if (_items.Count == 0)
            throw new InvalidOperationException("Stack is empty.");
        var item = _items[^1];
        _items.RemoveAt(_items.Count - 1);
        return item;
    }

    public T Peek() => _items.Count > 0
        ? _items[^1]
        : throw new InvalidOperationException("Stack is empty.");

    public int Count => _items.Count;
}

public class Demo
{
    public void Test()
    {
        var intStack = new Stack<int>();
        var doubleStack = new Stack<double>();
        var stringStack = new Stack<string>();
    }
}

public class Result<T>
{
    public T? Value { get; private init; }
    public string? Error { get; private init; }
    public bool IsSuccess => Error is null;

    private Result() { }

    public static Result<T> Ok(T value) => new() { Value = value };
    public static Result<T> Fail(string e) => new() { Error = e };

    public Result<TNew> Map<TNew>(Func<T, TNew> mapper) =>
        IsSuccess ? Result<TNew>.Ok(mapper(Value!)) : Result<TNew>.Fail(Error!);
}

public class Repository<T> where T : class, IEntity, new()
{
    private readonly List<T> _store = new();

    public void Add(T entity) => _store.Add(entity);
    public T? FindById(int id) => _store.FirstOrDefault(e => e.Id == id);
    public T CreateNew() => new T(); 
}

public interface IEntity
{
    int Id { get; }
}
