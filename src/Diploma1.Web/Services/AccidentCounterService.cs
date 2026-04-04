namespace Diploma1.Web.Services;

public interface IAccidentCounterService
{
    int GetCount();
    int Increment();
    void Reset();
}

public class AccidentCounterService : IAccidentCounterService
{
    private readonly object _sync = new();
    private int _count;

    public int GetCount()
    {
        lock (_sync)
        {
            return _count;
        }
    }

    public int Increment()
    {
        lock (_sync)
        {
            _count++;
            return _count;
        }
    }

    public void Reset()
    {
        lock (_sync)
        {
            _count = 0;
        }
    }
}
