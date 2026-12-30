// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Controls;
#else
using CrissCross.WPF.UI.Controls;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Takes both sides of the choices in <c>BBCodeExternalLinkRequestedEventArgs</c>.</summary>
public sealed class BBCodeExternalLinkRequestedEventArgsPropertyTests
{
    /// <summary>The address is kept, and a missing one is refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Constructor_TakesOnlyAnAddress()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Uri uri = new("https://example.invalid/");
            var kept = new BBCodeExternalLinkRequestedEventArgs(uri).Uri == uri;
            try
            {
                _ = new BBCodeExternalLinkRequestedEventArgs(null!);
                return false;
            }
            catch (ArgumentNullException)
            {
                return kept;
            }
        }
    }
}
