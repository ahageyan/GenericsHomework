/*
   Implement a method with constraints that creates an instance and calls Initialize() before returning it.
   Expected result: returned object exists and Initialize() side eﬀect is visible (e.g. IsInitialized = true)
 */




namespace GenericsHomework;

public interface IInitializable
{
    void Initialize();
    bool IsInitialized { get; }
}


public static class Factory
{
    public static T CreateInitialized<T>() where T : IInitializable, new()
    {
        T instance  = new T();
        instance.Initialize();
        return instance;
    }
}

public class Widget : IInitializable
{
    public bool IsInitialized { get; private set; }
    public void Initialize()
    {
        IsInitialized = true;
    }
}
