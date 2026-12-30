// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Windows;

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Controls;
using GridView = System.Windows.Controls.GridView;
using ListView = CrissCross.Reactive.WPF.UI.Controls.ListView;

namespace CrissCross.Reactive.WPF.UI.Tests.WpfOnly;

#else
using CrissCross.WPF.UI.Controls;
using GridView = System.Windows.Controls.GridView;
using ListView = CrissCross.WPF.UI.Controls.ListView;

namespace CrissCross.WPF.UI.Tests.WpfOnly;
#endif

/// <summary>Checks how <c>ListView</c> is disposed.</summary>
public sealed partial class ListViewPropertyTests
{
    /// <summary>A list view that was shown is disposed cleanly.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Dispose_AfterLoading_Succeeds()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            var list = new CrissCross.
#if REACTIVELIST_REACTIVE
                Reactive.
#endif
                WPF.UI.Controls.ListView { View = new GridView() };
            list.RaiseEvent(new(FrameworkElement.LoadedEvent));
            list.Dispose();
            return true;
        }
    }
}
