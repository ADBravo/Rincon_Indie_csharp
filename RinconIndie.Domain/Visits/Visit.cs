namespace RinconIndie.Domain.Visits;

public sealed class Visit
{
    public int Count { get; private set; }

    private Visit()
    {
    }

    public static Visit CreateNew() => new()
    {
        Count = 0,
    };

    public static Visit Restore(int count) => new()
    {
        Count = count,
    };

    public void Increment() => Count++;
}