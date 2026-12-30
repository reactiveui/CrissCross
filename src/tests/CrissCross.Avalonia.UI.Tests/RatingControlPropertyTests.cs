// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Media;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif
using CsCheck;
using Grid = Avalonia.Controls.Grid;
using StackPanel = Avalonia.Controls.StackPanel;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Checks ratings stay in range, follow the pointer and fill the right stars.</summary>
public sealed partial class RatingControlPropertyTests
{
    /// <summary>The samples taken in one step.</summary>
    private const int TenthsPerStep = 10;

    /// <summary>The offset that keeps a sample off a boundary.</summary>
    private const double Halfway = 0.5D;

    /// <summary>The part of a step the pointer must be into it.</summary>
    private const double Fifth = 0.2D;

    /// <summary>Checks a half star counts once the pointer is a fifth of the way into it, as on the other platforms.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PointerPosition_CountsAStepOnceAFifthIntoIt() =>
        await Assert.That(static () => Gen.Select(Gen.Int[0, MostStars * StepsPerStar * TenthsPerStep], Gen.Int[1, MostStars], Gen.Int[1, MostStars], Gen.Bool, Drawn.Of)
            .Sample(static (tenths, width, stars, halves) =>
            {
                // Halfway between tenths of a half star, so that no sample sits on a boundary.
                var halfStarsIn = (tenths + Halfway) / TenthsPerStep;
                var units = 0;
                while (units < stars * StepsPerStar && halfStarsIn >= units + Fifth)
                {
                    units++;
                }

                if (!halves)
                {
                    units = units < StepsPerStar ? 0 : units + (units % StepsPerStar);
                }

                var chosen = RatingControl.GetRating(halfStarsIn * width / StepsPerStar, width, stars, halves);
                return Exactly.Same(chosen, units / (double)StepsPerStar);
            })).ThrowsNothing();
}
