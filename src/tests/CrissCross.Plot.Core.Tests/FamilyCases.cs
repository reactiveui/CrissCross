// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.TickGenerators;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the promises that every member of a family of interchangeable parts keeps, for every member the library ships.</summary>
internal static class FamilyCases
{
    /// <summary>The largest palette position tried.</summary>
    internal const int MaximumIndex = 500;

    /// <summary>The largest number of time steps tried.</summary>
    internal const int MaximumSteps = 40;

    /// <summary>The most days after the first date.</summary>
    internal const int MaximumDays = 30_000;

    /// <summary>The width and height of a picture.</summary>
    internal const int Size = 80;

    /// <summary>The position of the near end of a line.</summary>
    internal const int Near = 1;

    /// <summary>The smallest far end of a line.</summary>
    internal const int Far = 5;

    /// <summary>The largest far end of a line.</summary>
    internal const int Farthest = 9;

    /// <summary>The first date tried.</summary>
    internal static readonly DateTime First = new(1980, 1, 1, 0, 0, 0, DateTimeKind.Unspecified);

    /// <summary>Backs <see cref="SamplePalettes"/>.</summary>
    private static readonly IPalette[] _samplePalettes = PublicTypes.AllPalettes();

    /// <summary>Backs <see cref="SampleColormaps"/>.</summary>
    private static readonly IColormap[] _sampleColormaps = PublicTypes.AllColormaps();

    /// <summary>Backs <see cref="Units"/>.</summary>
    private static readonly ITimeUnit[] _units = PublicTypes.AllTimeUnits();

    /// <summary>Backs <see cref="SampleHatches"/>.</summary>
    private static readonly IHatch[] _sampleHatches = PublicTypes.AllHatches();

    /// <summary>Backs <see cref="SampleArrows"/>.</summary>
    private static readonly IArrowShape[] _sampleArrows = PublicTypes.AllArrowShapes();

    /// <summary>Gets makes every built in palette.</summary>
    internal static IPalette[] SamplePalettes => [.. _samplePalettes];

    /// <summary>Gets makes every built in color map.</summary>
    internal static IColormap[] SampleColormaps => [.. _sampleColormaps];

    /// <summary>Gets makes every built in unit of time.</summary>
    internal static ITimeUnit[] Units => [.. _units];

    /// <summary>Gets makes every built in hatch.</summary>
    internal static IHatch[] SampleHatches => [.. _sampleHatches];

    /// <summary>Gets makes every built in arrow shape.</summary>
    internal static IArrowShape[] SampleArrows => [.. _sampleArrows];
}
