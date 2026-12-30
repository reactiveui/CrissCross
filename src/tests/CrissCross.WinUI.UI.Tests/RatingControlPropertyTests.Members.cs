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
    /// <summary>The control shows whether it has content.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnContentChanged_GoesToTheContentState() =>
        await Assert.That(await ShownSamples.Sample(
            Gen.Bool.Array[1, 6],
            static (panel, settings) =>
            {
                var rating = new RatingControl();
                _ = ShownSamples.Place(panel, rating);
                foreach (var has in settings)
                {
                    rating.Content = has ? "text" : null;
                    if (ShownSamples.State(rating, "NoContent", "HasContent") is { } state && state != (has ? "HasContent" : "NoContent"))
                    {
                        return false;
                    }
                }

                return true;
            })).IsTrue();
}
