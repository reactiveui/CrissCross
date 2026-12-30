// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI;
using CrissCross.Reactive.WinUI.UI.Markup;
using Microsoft.UI.Xaml;
using Window = Microsoft.UI.Xaml.Window;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI;
using CrissCross.WinUI.UI.Markup;
using Microsoft.UI.Xaml;
using Window = Microsoft.UI.Xaml.Window;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#elif REACTIVE_SHIM
using System.Windows;
using CrissCross.Reactive.WPF.UI;
using CrissCross.Reactive.WPF.UI.Markup;
using Window = System.Windows.Window;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using System.Windows;
using CrissCross.WPF.UI;
using CrissCross.WPF.UI.Markup;
using Window = System.Windows.Window;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks the members of <c>UiApplication</c>.</summary>
public sealed class UiApplicationPropertyTests
{
    /// <summary>Verifies a wrapper without an application keeps its own window and resources.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task WithoutAnApplication_KeepsItsOwnState()
    {
        var alone = new UiApplication(null!);
        var window = new Window();
        var empty = alone.MainWindow is null && !alone.IsApplication;
        alone.MainWindow = window;
        Gen.String.Sample(
            key =>
            {
                var value = new object();
                try
                {
                    alone.Resources[key] = value;
                }
                catch (System.Runtime.InteropServices.COMException)
                {
                    // A WinUI dictionary refuses the empty name.
                    return key.Length == 0;
                }

                return ReferenceEquals(alone.TryFindResource(key), value);
            },
            iter: 20,
            threads: 1);
        alone.Shutdown();
        await Assert.That(empty && ReferenceEquals(alone.MainWindow, window)).IsTrue();
    }
}
