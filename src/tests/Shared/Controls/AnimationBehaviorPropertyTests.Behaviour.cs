// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.IO;
using CsCheck;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Media.Animation;
using Image = Microsoft.UI.Xaml.Controls.Image;
using Window = CrissCross.Reactive.WinUI.UI.Controls.Window;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI.Controls;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Media.Animation;
using Image = Microsoft.UI.Xaml.Controls.Image;
using Window = CrissCross.WinUI.UI.Controls.Window;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#elif REACTIVE_SHIM
using System.Windows;
using System.Windows.Media.Animation;
using CrissCross.Reactive.WPF.UI.Controls;
using Image = System.Windows.Controls.Image;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using System.Windows;
using System.Windows.Media.Animation;
using CrissCross.WPF.UI.Controls;
using Image = System.Windows.Controls.Image;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks the attached values and events of <c>AnimationBehavior</c>.</summary>
public sealed partial class AnimationBehaviorPropertyTests
{
    /// <summary>Verifies the download cache folder keeps the value it is given.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SetDownloadCacheLocation_ChangesTheFolder()
    {
        var before = AnimationBehavior.DownloadCacheLocation;
        var folder = Path.Combine(Path.GetTempPath(), "gif-cache");
        AnimationBehavior.SetDownloadCacheLocation(folder);
        var changed = AnimationBehavior.DownloadCacheLocation;
        AnimationBehavior.SetDownloadCacheLocation(before);

        await Assert.That(changed).IsEqualTo(folder);
    }
}
