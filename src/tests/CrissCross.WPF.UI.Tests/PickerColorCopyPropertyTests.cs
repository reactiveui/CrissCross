// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
using System.Windows.Media;
using CsCheck;

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI;
using CrissCross.Reactive.WPF.UI.Controls;
using CrissCross.Reactive.WPF.UI.UIExtensions;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using CrissCross.WPF.UI;
using CrissCross.WPF.UI.Controls;
using CrissCross.WPF.UI.UIExtensions;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks the rules of <c>PickerColorCopy</c>.</summary>
public sealed class PickerColorCopyPropertyTests
{
    /// <summary>A color copied to the picker's color and back is unchanged.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Copy_RoundTrips() =>
        await Assert.That(static () => Gen.Select(Gen.Byte, Gen.Byte, Gen.Byte, Gen.Byte, Drawn.Of).Sample(static (a, r, g, b) =>
        {
            var target = new NotifyableColor(new Storage());
            var color = Color.FromArgb(a, r, g, b);
            PickerColorCopy.Copy(color, target);
            return PickerColorCopy.ToColor(target) == color;
        })).ThrowsNothing();

    /// <summary>Holds a color state and nothing else.</summary>
    private sealed class Storage : IColorStateStorage
    {
        /// <inheritdoc/>
        public ColorState ColorState { get; set; }
    }
}
