// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Controls;
#else
using CrissCross.WPF.UI.Controls;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Properties of the view state hook of the grid view.</summary>
public sealed partial class VirtualizingGridViewPropertyTests
{
    /// <summary>The hook hears every change of the view state, with the new value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnViewStateChanged_HearsEveryChange()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.Enum<ListViewViewState>().Array[0, 8].Sample(
                static states =>
                {
                    using HeardView view = new();
                    var current = view.ViewState;
                    List<ListViewViewState> expected = [];
                    foreach (var state in states)
                    {
                        view.ViewState = state;
                        if (state == current)
                        {
                            continue;
                        }

                        expected.Add(state);
                        current = state;
                    }

                    return view.Heard.SequenceEqual(expected);
                },
                threads: 1,
                iter: 20);
            return true;
        }
    }

    /// <summary>A grid view that records what its hook hears.</summary>
    private sealed class HeardView : VirtualizingGridView
    {
        /// <summary>Gets the states heard, in order.</summary>
        internal List<ListViewViewState> Heard { get; } = [];

        /// <inheritdoc />
        protected override void OnViewStateChanged(DependencyPropertyChangedEventArgs e)
        {
            base.OnViewStateChanged(e);
            Heard.Add((ListViewViewState)e.NewValue);
        }
    }
}
