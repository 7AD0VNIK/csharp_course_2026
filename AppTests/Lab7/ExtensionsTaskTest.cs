using App.Lab7;

namespace AppTests.Lab7;

public class ExtensionsTaskTests
{
    [TestCase(new[] { 9.0, 1.0, 5.0 }, 5.0)]
    [TestCase(new[] { 8.0, 1.0, 5.0, 2.0 }, 3.5)]
    public void Median_WithUnsortedNumbers_ReturnsMedian(double[] items, double expected)
    {
        Assert.That(items.Median(), Is.EqualTo(expected));
    }

    [Test]
    public void Median_WithEmptySequence_ThrowsInvalidOperationException()
    {
        Assert.Throws<InvalidOperationException>(() => Array.Empty<double>().Median());
    }

    [Test]
    public void Median_PreservesInputOrder()
    {
        var items = new[] { 3.0, 1.0, 2.0 };

        items.Median();

        Assert.That(items, Is.EqualTo(new[] { 3.0, 1.0, 2.0 }));
    }

    [Test]
    public void Bigrams_WithThreeItems_ReturnsPairsInInputOrder()
    {
        var items = new[] { "b", "a", "c" };

        Assert.That(items.Bigrams(), Is.EqualTo(new[] { ("b", "a"), ("a", "c") }));
    }

    [TestCase(0)]
    [TestCase(1)]
    public void Bigrams_WithFewerThanTwoItems_ReturnsEmptySequence(int count)
    {
        Assert.That(new int[count].Bigrams(), Is.Empty);
    }
}