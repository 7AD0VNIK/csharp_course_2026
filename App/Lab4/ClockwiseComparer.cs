namespace App.Lab4;

public class ClockwiseComparer : IComparer<I2DVertex>
{
    private readonly I2DVertex center;

    public ClockwiseComparer(I2DVertex center)
    {
        ArgumentNullException.ThrowIfNull(center);
        this.center = new Vertex(center.X, center.Y);
    }

    public int Compare(I2DVertex? first, I2DVertex? second)
    {
        if (first is null)
            return second is null ? 0 : -1;

        if (second is null)
            return 1;
        
        return GetAngle(first).CompareTo(GetAngle(second));
    }

    private double GetAngle(I2DVertex vertex)
    {
        var angle = Math.Atan2(vertex.Y - center.Y, vertex.X - center.X);
        return angle < 0 ? angle + 2 * Math.PI : angle;
    }
}