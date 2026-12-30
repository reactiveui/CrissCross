// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using System.Runtime.CompilerServices;
using CsCheck;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Imaging;
using Microsoft.UI.Xaml.Shapes;
using Border = CrissCross.Reactive.WinUI.UI.Controls.Border;
using FontIcon = CrissCross.Reactive.WinUI.UI.Controls.FontIcon;
using Grid = CrissCross.Reactive.WinUI.UI.Controls.Grid;
using PersonPicture = CrissCross.Reactive.WinUI.UI.Controls.PersonPicture;
using TextBlock = Microsoft.UI.Xaml.Controls.TextBlock;
using Window = Microsoft.UI.Xaml.Window;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI.Controls;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Imaging;
using Microsoft.UI.Xaml.Shapes;
using Border = CrissCross.WinUI.UI.Controls.Border;
using FontIcon = CrissCross.WinUI.UI.Controls.FontIcon;
using Grid = CrissCross.WinUI.UI.Controls.Grid;
using PersonPicture = CrissCross.WinUI.UI.Controls.PersonPicture;
using TextBlock = Microsoft.UI.Xaml.Controls.TextBlock;
using Window = Microsoft.UI.Xaml.Window;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#elif REACTIVE_SHIM
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using CrissCross.Reactive.WPF.UI.Controls;
using TextBlock = System.Windows.Controls.TextBlock;
using Window = System.Windows.Window;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using CrissCross.WPF.UI.Controls;
using TextBlock = System.Windows.Controls.TextBlock;
using Window = System.Windows.Window;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks <c>PersonPicture</c>.</summary>
public sealed partial class PersonPicturePropertyTests
{
    /// <summary>Verifies disposing as a finalizer would is accepted, and disposing afterwards does nothing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Dispose_AcceptsAnUnmanagedOnlyRelease()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            var picture = new DerivedPicture();
            picture.DisposeUnmanagedOnly();
            picture.Dispose();
            return true;
        }
    }

    /// <summary>A picture that can be disposed as a finalizer would.</summary>
    private sealed class DerivedPicture : PersonPicture
    {
        /// <summary>Disposes without releasing managed state.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void DisposeUnmanagedOnly() => Dispose(false);
    }
}
