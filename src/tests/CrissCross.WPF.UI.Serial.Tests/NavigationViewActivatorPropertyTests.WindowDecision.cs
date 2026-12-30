// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics;
using System.IO;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;
using CsCheck;

#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Appearance;
using CrissCross.Reactive.WPF.UI.Controls;
using CrissCross.Reactive.WPF.UI.Markup;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using CrissCross.WPF.UI.Appearance;
using CrissCross.WPF.UI.Controls;
using CrissCross.WPF.UI.Markup;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks <c>NavigationViewActivator</c>.</summary>
public sealed partial class NavigationViewActivatorPropertyTests
{
    /// <summary>Verifies only a designer gets the placeholder in place of the page.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CreateInstance_GivesAPlaceholderOnlyToADesigner()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.Bool.Sample(
                static designing => NavigationViewActivator.CreateInstance(typeof(System.Windows.Controls.Border), null, designing)
                    is System.Windows.Controls.Page == designing,
                threads: 1);
            return true;
        }
    }
}
