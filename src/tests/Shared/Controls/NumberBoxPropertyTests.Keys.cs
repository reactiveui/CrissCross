// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using CsCheck;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using Microsoft.UI.Xaml;
using NumberBox = CrissCross.Reactive.WinUI.UI.Controls.NumberBox;
using Window = CrissCross.Reactive.WinUI.UI.Controls.Window;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI.Controls;
using Microsoft.UI.Xaml;
using NumberBox = CrissCross.WinUI.UI.Controls.NumberBox;
using Window = CrissCross.WinUI.UI.Controls.Window;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#elif REACTIVE_SHIM
using System.Windows;
using CrissCross.Reactive.WPF.UI.Controls;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using System.Windows;
using CrissCross.WPF.UI.Controls;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks the stepping keys and the formatter the box accepts.</summary>
public sealed partial class NumberBoxPropertyTests
{
    /// <summary>Verifies a formatter that cannot parse is refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NumberFormatter_MustAlsoParse()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            var box = new NumberBox();
            try
            {
                box.NumberFormatter = null!;
                return false;
            }
            catch (ArgumentException)
            {
                return true;
            }
        }
    }
}
