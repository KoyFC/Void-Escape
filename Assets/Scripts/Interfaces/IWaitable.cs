
using System.Collections.Generic;

public interface IWaitable
{
    public bool WaitableValue { get; }
}

// In order to use this, we must use a dictionary in the class that implements this interface.
// private Dictionary<string, System.Func<bool>> waitables = new Dictionary<string, System.Func<bool>>();
public interface IMultiWaitable
{
    protected void InitializeWaitables();
    public bool GetWaitableValue(string key);
    public IEnumerable<string> GetWaitableKeys();
    public void RegisterWaitable(string key, System.Func<bool> condition);
    public void UnregisterWaitable(string key);

    public IReadOnlyDictionary<string, System.Func<bool>> Waitables { get; }

    // Child must implement something like this:
    /*
    private Dictionary<string, System.Func<bool>> waitables = new Dictionary<string, System.Func<bool>>();
    private IReadOnlyDictionary<string, System.Func<bool>> Waitables 
    { 
        get 
        { 
            InitializeWaitables(); 
            return waitables; 
        } 
    }
    */
}