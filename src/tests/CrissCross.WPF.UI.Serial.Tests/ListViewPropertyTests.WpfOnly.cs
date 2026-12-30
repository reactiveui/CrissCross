// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Controls;

namespace CrissCross.Reactive.WPF.UI.Tests.WpfOnly;

#else
using CrissCross.WPF.UI.Controls;

namespace CrissCross.WPF.UI.Tests.WpfOnly;
#endif

/// <summary>Checks the members of <c>ListView</c>.</summary>
public sealed partial class ListViewPropertyTests
{
    /// <summary>Verifies ViewState follows whether the list uses a grid view.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ViewState_FollowsTheView()
    {
        await Assert.That(await HoldsAsync()).IsTrue();

        static async Task<bool> HoldsAsync()
        {
            var list = new ListView { View = new System.Windows.Controls.GridView() };
            var window = new System.Windows.Window { Content = list };
            try
            {
                window.Show();
                if (!await UiWait.Until(list, () => list.ViewState == ListViewViewState.GridView, ListView.ViewStateProperty)
                    && list.ViewState != ListViewViewState.GridView)
                {
                    return false;
                }

                list.View = null;
                var plain = list.ViewState == ListViewViewState.Default;
                list.View = new System.Windows.Controls.GridView();
                return plain && list.ViewState == ListViewViewState.GridView;
            }
            finally
            {
                window.Close();
            }
        }
    }
}
