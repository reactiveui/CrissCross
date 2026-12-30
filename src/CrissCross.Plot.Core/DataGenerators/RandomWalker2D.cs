// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot.DataGenerators;

/// <summary>Generates a two-dimensional random walk.</summary>
/// <param name="seed">An optional random-number seed.</param>
[System.Diagnostics.DebuggerDisplay("RandomWalker2D: {Generator}")]
public class RandomWalker2D(int? seed = null)
{
    /// <summary>Half of the unit interval used to center random steps.</summary>
    private const double HalfUnitInterval = 0.5;

    /// <summary>What changes as this is used.</summary>
    private RandomWalker2DState _state;

    /// <summary>Gets the random-number generator used by the walk.</summary>
    private RandomDataGenerator Generator { get; } = new(seed);

    /// <summary>Advances the walk and returns its new position.</summary>
    /// <returns>The new two-dimensional position.</returns>
    public Coordinates Next()
    {
        var velocityX = _state.VelocityX + (Generator.RandomNumber() - HalfUnitInterval);
        var velocityY = _state.VelocityY + (Generator.RandomNumber() - HalfUnitInterval);

        var absoluteVelocityX = Math.Abs(velocityX);
        if (absoluteVelocityX > 1)
        {
            velocityX *= 1 - absoluteVelocityX;
        }

        var absoluteVelocityY = Math.Abs(velocityY);
        if (absoluteVelocityY > 1)
        {
            velocityY *= 1 - absoluteVelocityY;
        }

        _state = new(_state.X + velocityX, _state.Y + velocityY, velocityX, velocityY);

        return new(_state.X, _state.Y);
    }

    /// <summary>Generates the requested number of successive positions.</summary>
    /// <param name="count">The number of positions to generate.</param>
    /// <returns>The generated positions.</returns>
    public IEnumerable<Coordinates> Next(int count)
    {
        ArgumentOutOfRangeExceptionHelper.ThrowIfNegative(count);
        return GeneratePositions(count);
    }

    /// <summary>Enumerates positions from the walk.</summary>
    /// <param name="count">The number of positions to generate.</param>
    /// <returns>The generated positions.</returns>
    private IEnumerable<Coordinates> GeneratePositions(int count)
    {
        for (int i = 0; i < count; i++)
        {
            yield return Next();
        }
    }
}
