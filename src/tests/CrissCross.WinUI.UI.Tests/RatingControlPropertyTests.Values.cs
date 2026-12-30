// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVE_SHIM
using RatingControl = CrissCross.Reactive.WinUI.UI.Controls.RatingControl;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using RatingControl = CrissCross.WinUI.UI.Controls.RatingControl;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Properties of the members of <c>RatingControl</c>.</summary>
public sealed partial class RatingControlPropertyTests
{
    /// <summary>The number of stars.</summary>
    private const int Stars = 5;

    /// <summary>The value is held on the scale of the stars.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnValueChanged_KeepsTheValueOnTheScale() =>
        await Assert.That(await UiProperty.Sample(
            static () => new List<int>(),
            Gen.Int[-20, 20].Array[1, 5],
            static (_, values) =>
            {
                var rating = new RatingControl { MaxRating = Stars };
                foreach (var value in values)
                {
                    rating.Value = value;
                    if (rating.Value < 0D || rating.Value > Stars)
                    {
                        return false;
                    }
                }

                return true;
            })).IsTrue();
}
