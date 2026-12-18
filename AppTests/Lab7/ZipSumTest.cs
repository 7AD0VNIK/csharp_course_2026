using App.Lab7;

namespace AppTests.Lab7;

public class ZipSumTaskTests
{
    [Test]
    public void EqualLengthSequences()
    {
        var first = new[] { 1, -2, 3 };
        var second = new[] { 10, 2, -4 };

        var result = ZipSumTask.ZipSum(first, second);

        Assert.That(result, Is.EqualTo(new[] { 11, 0, -1 }));
    }

    [Test]
    public void EmptySequences_ReturnsEmptySequence()
    {
        var empty = Array.Empty<int>();

        Assert.That(ZipSumTask.ZipSum(empty, empty), Is.Empty);
    }
}