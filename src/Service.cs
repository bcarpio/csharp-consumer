using Shared.Math;

namespace Consumer;

/// <summary>Consumes csharp-shared across the repo boundary.</summary>
public class Service
{
    public int Compute(int x, int y, int z)
    {
        return MathUtils.Add(MathUtils.Multiply(x, y), z);
    }
}
