// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CsCheck;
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

/// <summary>Protected members of <c>NumberPad</c>.</summary>
public sealed partial class NumberPadPropertyTests
{
    /// <summary>A press from anything but a button leaves the number as it was.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DigitPress_FromSomethingElse_ChangesNothing()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.String.Sample(
                static sender =>
                {
                    using NumberPad pad = new(new KeypadOwner());
                    var before = pad.Accept.IsEnabled;
                    var shown = pad.Unit.Content;
                    DigitPressed(pad, sender, new());
                    Initialized(pad, EventArgs.Empty);
                    return pad.Accept.IsEnabled == before && Equals(pad.Unit.Content, shown);
                },
                threads: 1,
                iter: 4);
            return true;
        }
    }

    /// <summary>Calls the protected key handler.</summary>
    /// <param name="pad">The pad.</param>
    /// <param name="sender">The sender.</param>
    /// <param name="e">The event.</param>
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "DigitPress")]
    private static extern void DigitPressed(NumberPad pad, object sender, System.Windows.RoutedEventArgs e);

    /// <summary>Raises the protected initialization.</summary>
    /// <param name="pad">The pad.</param>
    /// <param name="e">The event.</param>
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "OnInitialized")]
    private static extern void Initialized(NumberPad pad, EventArgs e);
}
