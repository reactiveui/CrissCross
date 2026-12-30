// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI;
using CrissCross.Reactive.WPF.UI.Controls;
using CrissCross.Reactive.WPF.UI.Interop;
using CrissCross.Reactive.WPF.UI.TaskBar;
using CrissCross.Reactive.WPF.UI.UIExtensions;
using ContextStyles = CrissCross.Reactive.WPF.UI.Styles.Controls.ContextMenu;
using MenuStyles = CrissCross.Reactive.WPF.UI.Styles.Controls.Menu;
#else
using CrissCross.WPF.UI;
using CrissCross.WPF.UI.Controls;
using CrissCross.WPF.UI.Interop;
using CrissCross.WPF.UI.TaskBar;
using CrissCross.WPF.UI.UIExtensions;
using ContextStyles = CrissCross.WPF.UI.Styles.Controls.ContextMenu;
using MenuStyles = CrissCross.WPF.UI.Styles.Controls.Menu;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks <c>ShObjIdl</c>.</summary>
public sealed partial class ShObjIdlPropertyTests
{
    /// <summary>Verifies the native declarations keep the values the system calls expect.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NativeDeclarations_KeepTheirValues()
    {
        Gen.Select(Gen.Int, Gen.Int, Gen.Int, Gen.Int, Drawn.Of).Sample(static (left, top, right, bottom) =>
        {
            var rectangle = new User32.NativeRectangle(left, top, right, bottom);
            return rectangle.Left == left && rectangle.Top == top && rectangle.Right == right && rectangle.Bottom == bottom;
        });
        await Assert.That(typeof(ShObjIdl.ITaskbarList4).IsInterface).IsTrue();
    }
}
