// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Text.Json;
using CsCheck;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Animation;
using Windows.UI;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI;
using CrissCross.Reactive.WinUI.UI.Animations;
using CrissCross.Reactive.WinUI.UI.Appearance;
using CrissCross.Reactive.WinUI.UI.Controls;
using CrissCross.Reactive.WinUI.UI.Controls.BBCode;
using CrissCross.Reactive.WinUI.UI.Hardware;
using CrissCross.Reactive.WinUI.UI.Markup;
using CrissCross.Reactive.WinUI.UI.Storage;
using CrissCross.Reactive.WinUI.UI.TaskBar;
using Border = Microsoft.UI.Xaml.Controls.Border;
using FontIcon = Microsoft.UI.Xaml.Controls.FontIcon;
using Grid = Microsoft.UI.Xaml.Controls.Grid;
using Image = Microsoft.UI.Xaml.Controls.Image;
using TextBox = Microsoft.UI.Xaml.Controls.TextBox;
using Window = Microsoft.UI.Xaml.Window;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI;
using CrissCross.WinUI.UI.Animations;
using CrissCross.WinUI.UI.Appearance;
using CrissCross.WinUI.UI.Controls;
using CrissCross.WinUI.UI.Controls.BBCode;
using CrissCross.WinUI.UI.Hardware;
using CrissCross.WinUI.UI.Markup;
using CrissCross.WinUI.UI.Storage;
using CrissCross.WinUI.UI.TaskBar;
using Border = Microsoft.UI.Xaml.Controls.Border;
using FontIcon = Microsoft.UI.Xaml.Controls.FontIcon;
using Grid = Microsoft.UI.Xaml.Controls.Grid;
using Image = Microsoft.UI.Xaml.Controls.Image;
using TextBox = Microsoft.UI.Xaml.Controls.TextBox;
using Window = Microsoft.UI.Xaml.Window;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the rules of <c>BbRemoteImage</c>.</summary>
public sealed class BbRemoteImagePropertyTests
{
    /// <summary>A picture is shown exactly when it is within both limits.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task LoadAsync_ShowsOnlyWhatIsWithinTheLimits()
    {
        var check = static async () =>
        {
            const int Side = 4;
            var content = Bitmaps.Make(Side, Side);
            using var server = new LoopbackServer(content, content.Length);
            ImageLimits[] limits =
            [
                new(content.Length, Side * Side),
                new(content.Length - 1, Side * Side),
                new(content.Length, (Side * Side) - 1),
            ];
            foreach (var (bytes, pixels) in limits)
            {
                var image = new Image();
                await BbRemoteImage.LoadAsync(image, new(server.Address.ToString()), bytes, pixels, CancellationToken.None);
                if (image.Source is not null != (bytes >= content.Length && pixels >= Side * Side))
                {
                    return false;
                }
            }

            return true;
        };
        await Assert.That(await check()).IsTrue();
    }
}
