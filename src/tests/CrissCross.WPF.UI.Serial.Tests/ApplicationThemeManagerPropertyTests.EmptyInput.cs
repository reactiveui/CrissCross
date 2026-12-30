// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.ObjectModel;
using System.IO;
using System.Windows;
using System.Windows.Markup;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI;
using CrissCross.Reactive.WPF.UI.Appearance;
using CrissCross.Reactive.WPF.UI.Configuration;
using CrissCross.Reactive.WPF.UI.Controls;
using CrissCross.Reactive.WPF.UI.Extensions;
#else
using CrissCross.WPF.UI;
using CrissCross.WPF.UI.Appearance;
using CrissCross.WPF.UI.Configuration;
using CrissCross.WPF.UI.Controls;
using CrissCross.WPF.UI.Extensions;
#endif
using Border = System.Windows.Controls.Border;
using Trigger = CrissCross.
#if REACTIVELIST_REACTIVE
    Reactive.
#endif
    WPF.UI.Configuration.Trigger;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks <c>ApplicationThemeManager</c>.</summary>
public sealed partial class ApplicationThemeManagerPropertyTests
{
    /// <summary>A theme that was not replaced is not announced, and no dictionary means no known theme.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ApplicationThemeManager_IgnoresAThemeItDidNotReplace()
    {
        var changes = 0;
        EventHandler<ThemeChangedEventArgs> changed = (_, _) => changes++;
        ApplicationThemeManager.Changed += changed;
        ApplicationThemeManager.Announce(false, ApplicationTheme.Dark, WindowBackdropType.None);
        ApplicationThemeManager.Changed -= changed;
        await Assert.That(changes).IsEqualTo(0);
        await Assert.That(ApplicationThemeManager.ThemeOf(null)).IsEqualTo(ApplicationTheme.Unknown);
    }
}
