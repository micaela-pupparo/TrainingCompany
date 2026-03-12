using TrainingCompany.Delegates;

namespace TrainingCompany.Extensions;

public static class GenericUtilities
{
    public static List<T> Filter<T>(IEnumerable<T> source, Rule<T> rule)
    {
        List<T> output = [];

        foreach (T item in source)
        {
            if (rule(item))
            {
                output.Add(item);
            }
        }

        return output;
    }

    public static Dictionary<TKey, TValue> ToDictionarySafe<T, TKey, TValue>(
        IEnumerable<T> source,
        Func<T, TKey> keySelector,
        Func<T, TValue> valueSelector)
        where TKey : notnull
    {
        Dictionary<TKey, TValue> map = new();

        foreach (T item in source)
        {
            TKey key = keySelector(item);
            map[key] = valueSelector(item);
        }

        return map;
    }
}
