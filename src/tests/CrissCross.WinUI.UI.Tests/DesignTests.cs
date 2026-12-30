// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.IO;
using Microsoft.UI.Xaml.Media;
using Windows.UI;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using CrissCross.Reactive.WinUI.UI.Controls.BBCode;
using CrissCross.Reactive.WinUI.UI.Markup;
using Border = Microsoft.UI.Xaml.Controls.Border;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using CrissCross.WinUI.UI.Controls.BBCode;
using CrissCross.WinUI.UI.Markup;
using Border = Microsoft.UI.Xaml.Controls.Border;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks <c>Design</c>.</summary>
public sealed partial class DesignTests
{
    /// <summary>The design brush is shown only in the designer.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ShowBackground_OnlyInTheDesigner()
    {
        var border = new Border();
        var brush = new SolidColorBrush(Color.FromArgb(byte.MaxValue, byte.MaxValue, 0, 0));
        Design.ShowBackground(border, brush, false);
        var hidden = border.Background is null;
        Design.ShowBackground(border, brush, true);
        await Assert.That((hidden && ReferenceEquals(border.Background, brush))).IsTrue();
    }
}
