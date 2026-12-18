namespace App.Lab7;

public static class ExtensionsTask
{
    public static double Median(this IEnumerable<double> items)
    {
        var sorted = new List<double>(items);

        if (sorted.Count == 0)
            throw new InvalidOperationException("Последовательность пуста");

        sorted.Sort();

        if (sorted.Count % 2 == 0)
            return (sorted[sorted.Count / 2 - 1] + sorted[sorted.Count / 2]) / 2;

        return sorted[sorted.Count / 2];
    }

    public static IEnumerable<(T First, T Second)> Bigrams<T>(this IEnumerable<T> items)
    {
        using var e = items.GetEnumerator();

        if (!e.MoveNext())
            yield break;

        var prev = e.Current;

        while (e.MoveNext())
        {
            var curr = e.Current;
            yield return (prev, curr);
            prev = curr;
        }
    }
}