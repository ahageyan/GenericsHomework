/*
 Top-N Buﬀer
   Implement a generic buﬀer that keeps only top N values using comparer-based ordering.
   Expected result: for values [5,1,9,3,7,2] with N=3 , snapshot is [9,7,5] .
*/


namespace GenericsHomework;

public class TopNBuffer<T>
{
    private T[] _items;
    private int _count;
    private readonly int _capacity;
    private readonly IComparer<T> _comparer;

    public TopNBuffer(int capacity, IComparer<T>? comparer = null)
    {
        _capacity = capacity;
        _items = new T[capacity];
        _count = 0;
        _comparer = comparer ?? Comparer<T>.Default;
    }

    public void Add(T value)
    {
        if (_count < _capacity)
        {
            int insertAt = _count;
            for (int i = 0; i < _count; i++)
            {
                if (_comparer.Compare(value, _items[i]) > 0)
                {
                    insertAt = i;
                    break;
                }
            }

            for (int i = _count; i > insertAt; i--)
            {
                _items[i] = _items[i - 1];
            }

            _items[insertAt] = value;
            _count++;
            return;
        }
        
        T smallest = _items[_capacity - 1];
        if (_comparer.Compare(value, smallest) <= 0)
        {
            return;
        }

        int slot = _capacity - 1;
        for (int i = 0; i < _capacity; i++)
        {
            if (_comparer.Compare(value, _items[i]) > 0)
            {
                slot = i;
                break;
            }
        }

        for (int i = _capacity - 1; i > slot; i--)
        {
            _items[i] = _items[i - 1];
        }

        _items[slot] = value;
    }

    public T[] Snapshot()
    {
        T[] result = new T[_count];
        for (int i = 0; i < _count; i++)
        {
            result[i] = _items[i];
        }
        return result;
    }
}