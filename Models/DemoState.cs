namespace asp_net_mvc_authentication.Models;

public sealed class DemoState
{
    private readonly object _profileLock = new();
    private string _firstName;
    private string _lastName;
    private int _counter;

    public DemoState(IConfiguration configuration)
    {
        _firstName = configuration["DefaultCredential:FirstName"] ?? string.Empty;
        _lastName = configuration["DefaultCredential:LastName"] ?? string.Empty;
    }

    public (string FirstName, string LastName) GetProfile()
    {
        lock (_profileLock)
        {
            return (_firstName, _lastName);
        }
    }

    public void UpdateProfile(string firstName, string lastName)
    {
        lock (_profileLock)
        {
            _firstName = firstName;
            _lastName = lastName;
        }
    }

    public int Counter => Volatile.Read(ref _counter);

    public int IncrementCounter() => Interlocked.Increment(ref _counter);

    public int DecrementCounter() => Interlocked.Decrement(ref _counter);
}
