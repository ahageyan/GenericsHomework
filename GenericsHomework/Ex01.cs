/*
 Generic Pair
   Create a generic pair type with two type parameters and implement SwapSides()
   to return a new pair with reversed type positions.
   Expected result: input (7, "seven") becomes swapped ("seven", 7)
 */




namespace GenericsHomework;

public class Pair<T1, T2>
{
    public T1 First { get; }
    public T2 Second { get; }
    
    public Pair(T1 first, T2 second)
    {
        First = first;
        Second = second;
    }

    public Pair<T2, T1> SwapSides()
    {
        return new Pair<T2, T1>(Second, First);
    }
    
    public override string ToString() => $"{First}, {Second}";
}