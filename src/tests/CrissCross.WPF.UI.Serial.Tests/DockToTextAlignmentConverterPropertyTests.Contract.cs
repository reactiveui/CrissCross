// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI;
using CrissCross.Reactive.WPF.UI.Animations;
using CrissCross.Reactive.WPF.UI.Appearance;
using CrissCross.Reactive.WPF.UI.Controls;
using CrissCross.Reactive.WPF.UI.Converters;
using CrissCross.Reactive.WPF.UI.Designer;
using CrissCross.Reactive.WPF.UI.Hardware;
using CsCheck;
using Button = System.Windows.Controls.Button;

namespace CrissCross.Reactive.WPF.UI.Tests.WpfOnly;

#else
using CrissCross.WPF.UI;
using CrissCross.WPF.UI.Animations;
using CrissCross.WPF.UI.Appearance;
using CrissCross.WPF.UI.Controls;
using CrissCross.WPF.UI.Converters;
using CrissCross.WPF.UI.Designer;
using CrissCross.WPF.UI.Hardware;
using CsCheck;
using Button = System.Windows.Controls.Button;

namespace CrissCross.WPF.UI.Tests.WpfOnly;
#endif

/// <summary>Checks <c>DockToTextAlignmentConverter</c>.</summary>
public sealed class DockToTextAlignmentConverterPropertyTests
{
    /// <summary>Verifies only a left dock aligns text to the right.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DockToTextAlignment_FollowsTheDock()
    {
        Gen.Enum<Dock>().Sample(static dock =>
        {
            var converter = new DockToTextAlignmentConverter();
            var culture = System.Globalization.CultureInfo.InvariantCulture;
            var expected = dock switch
            {
                Dock.Left => TextAlignment.Left,
                Dock.Right => TextAlignment.Right,
                _ => TextAlignment.Center,
            };
            var actual = converter.Convert(dock, typeof(TextAlignment), dock, culture);
            var back = converter.ConvertBack(actual, typeof(Dock), dock, culture);

            // Centered text does not say whether the dock was Top or Bottom, so it reads back as Left.
            return Equals(actual, expected) && Equals(back, dock == Dock.Right ? Dock.Right : Dock.Left);
        });
        await Task.CompletedTask;
    }
}
