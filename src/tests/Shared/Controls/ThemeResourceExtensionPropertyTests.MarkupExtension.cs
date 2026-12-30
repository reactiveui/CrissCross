// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using CrissCross.Reactive.WinUI.UI.Markup;
using Microsoft.UI.Xaml.Media;
using FontIcon = CrissCross.Reactive.WinUI.UI.Controls.FontIcon;
using ImageIcon = CrissCross.Reactive.WinUI.UI.Controls.ImageIcon;
using SymbolIcon = CrissCross.Reactive.WinUI.UI.Controls.SymbolIcon;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI.Controls;
using CrissCross.WinUI.UI.Markup;
using Microsoft.UI.Xaml.Media;
using FontIcon = CrissCross.WinUI.UI.Controls.FontIcon;
using ImageIcon = CrissCross.WinUI.UI.Controls.ImageIcon;
using SymbolIcon = CrissCross.WinUI.UI.Controls.SymbolIcon;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#elif REACTIVE_SHIM
using System.Windows.Media;
using CrissCross.Reactive.WPF.UI.Controls;
using CrissCross.Reactive.WPF.UI.Markup;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using System.Windows.Media;
using CrissCross.WPF.UI.Controls;
using CrissCross.WPF.UI.Markup;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks <c>ThemeResourceExtension</c>.</summary>
public sealed class ThemeResourceExtensionPropertyTests
{
    /// <summary>Verifies the theme resource extension names every resource and refuses the unknown one.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ThemeResourceExtension_NamesTheResource()
    {
        var named = string.Equals($"{new ThemeResourceExtension().ResourceKey}", nameof(ThemeResource.ApplicationBackgroundBrush), StringComparison.Ordinal);
        foreach (var resource in Enum.GetValues<ThemeResource>())
        {
            if (resource != ThemeResource.Unknown)
            {
                named &= string.Equals($"{new ThemeResourceExtension(resource).ResourceKey}", resource.ToString(), StringComparison.Ordinal);
                continue;
            }

            try
            {
                _ = new ThemeResourceExtension(resource);
                named = false;
            }
            catch (ArgumentNullException)
            {
                // The unknown resource is refused.
            }
        }

        await Assert.That(named).IsTrue();
    }
}
