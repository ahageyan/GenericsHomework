/*
 Implement Filter<T> and Project<TIn, TOut> using loops and delegates ( Predicate<T> , Func<TIn, TOut> ).
  What it is:
   * Filter<T> keeps only items that match a condition.
   * Project<TIn, TOut> transforms each item into a new shape/type.
   Example:
   * Source: [1, 2, 3, 4, 5]
   * Filter condition: n % 2 == 0 -> [2, 4]
   * Projection: n => $"N{n}"-> ["N2", "N4"]
 
   Expected result: filtering [1,2,3,4,5] by even and projecting to labels gives ["N2", "N4"] .
*/




namespace GenericsHomework;

public static class Sequence
{
    public static T[] Filter<T>(T[] source, Predicate<T> condition)
    {
        T[] result = new T[source.Length];
        int count = 0;

        for (int i = 0; i < source.Length; i++)
        {
            if (condition(source[i]))
            {
                result[count] = source[i];
                count++;
            }
        }
        
        T[] trimmed = new T[count];
        for (int i = 0; i < count; i++)
        {
            trimmed[i] = result[i];
        }
        return trimmed;
    }

    public static TOut[] Project<TIn, TOut>(TIn[] source, Func<TIn, TOut> selector)
    {
        TOut[] result = new TOut[source.Length];

        for (int i = 0; i < source.Length; i++)
        {
            result[i] = selector(source[i]);
        }
        
        return result;
    }
}