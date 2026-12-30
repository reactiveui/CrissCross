// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
using Microsoft.UI.Xaml;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using Subject = CrissCross.Reactive.WinUI.UI.Controls.ListView;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using Subject = CrissCross.WinUI.UI.Controls.ListView;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the column view and the containers of <c>ListView</c>.</summary>
public sealed partial class ListViewPropertyTests
{
    /// <summary>The view chooses the state and the template, the header row follows it, and a click is reported until disposal.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ViewAndGridViewTemplateAndColumnHeaderClickAndOnApplyTemplateAndDispose_FollowTheView() =>
        await Assert.That(await ColumnViewChecks.FollowsTheView<Subject>(new(
            static () => new Subject(),
            static (control, template) => control.GridViewTemplate = template,
            static (control, view) => control.View = view,
            static control => control.View,
            static control => control.ViewState))).IsTrue();

    /// <summary>A prepared container carries the view and the state, and every change of the state is reported.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PrepareContainerForItemOverrideAndOnViewStateChanged_CarryTheView() =>
        await Assert.That(await UiProperty.Sample(
            static () => new ViewProbe(),
            Gen.Bool.Array[1, 6],
            static (control, shown) =>
            {
                foreach (var show in shown)
                {
                    var changes = control.Changes;
                    var before = control.ViewState;
                    var view = show ? new GridView() : null;
                    control.View = view;
                    var item = new ListViewItem();
                    control.Prepare(item, "item");
                    if (!ReferenceEquals(item.View, view)
                        || item.ViewState != control.ViewState
                        || control.Changes < changes + (before == control.ViewState ? 0 : 1))
                    {
                        return false;
                    }
                }

                return true;
            })).IsTrue();

    /// <summary>Reaches the protected members.</summary>
    private sealed class ViewProbe : Subject
    {
        /// <summary>Gets how often the view state changed.</summary>
        internal int Changes { get; private set; }

        /// <summary>Prepares a container.</summary>
        /// <param name="container">The container.</param>
        /// <param name="item">The item.</param>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        internal void Prepare(DependencyObject container, object item) => PrepareContainerForItemOverride(container, item);

        /// <inheritdoc/>
        protected override void OnViewStateChanged(DependencyPropertyChangedEventArgs e)
        {
            Changes++;
            base.OnViewStateChanged(e);
        }
    }
}
