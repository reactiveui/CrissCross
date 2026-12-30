// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.Generic;
using System.ComponentModel;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI;
using CrissCross.Reactive.WPF.UI.Configuration;
using CrissCross.Reactive.WPF.UI.Controls;
using CrissCross.Reactive.WPF.UI.Storage;
using CrissCross.Reactive.WPF.UI.UIExtensions;

namespace CrissCross.Reactive.WPF.UI.Tests.WpfOnly;

#else
using CrissCross.WPF.UI;
using CrissCross.WPF.UI.Configuration;
using CrissCross.WPF.UI.Controls;
using CrissCross.WPF.UI.Storage;
using CrissCross.WPF.UI.UIExtensions;

namespace CrissCross.WPF.UI.Tests.WpfOnly;
#endif

/// <summary>Checks <c>ImageIcon</c>.</summary>
public sealed class ImageIconPropertyTests
{
    /// <summary>An image icon passes a new source on to the image it has made.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ImageIcon_PassesANewSourceToItsImage()
    {
        var icon = new ExposedImageIcon();
        _ = VisualTreeHelper.GetChildrenCount(icon);
        icon.Measure(new(double.PositiveInfinity, double.PositiveInfinity));
        DrawingImage source = new();
        icon.Source = source;
        var passed = ReferenceEquals(icon.ExposedImage?.Source, source);
        icon.ExposedImage = null;
        icon.Source = new DrawingImage();
        await Assert.That(passed && icon.ExposedImage is null).IsTrue();
    }

    /// <summary>An image icon that shows its image.</summary>
    private sealed class ExposedImageIcon : ImageIcon
    {
        /// <summary>Gets or sets the image.</summary>
        internal System.Windows.Controls.Image? ExposedImage
        {
            get => Image;
            set => Image = value;
        }
    }
}
