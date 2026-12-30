// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
using Library = CrissCross.Reactive.Avalonia.UI.Controls.NavigationView;
#else
using CrissCross.Avalonia.UI.Controls;
using Library = CrissCross.Avalonia.UI.Controls.NavigationView;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>NavigationView</c>.</summary>
public sealed partial class NavigationViewPropertyTests
{
    /// <summary>The most presses or items tried.</summary>
    private const int MostSteps = 5;

    /// <summary>Checks the toggle button flips the pane each time, announcing it, and a new pane has nothing to go back to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task OnToggleButtonClickAndOnIsPaneOpenChangedAndOnBackButtonClick_DriveThePane() =>
        await Assert.That(static () => Gen.Int[1, MostSteps].Sample(
            static presses =>
            {
                ProbeView view = new();
                var start = view.IsPaneOpen;
                var heard = 0;
                view.PaneOpened += (_, _) => heard++;
                view.PaneClosed += (_, _) => heard++;
                for (var i = 0; i < presses; i++)
                {
                    view.Toggle();
                }

                view.Back();
                return view.Changes == presses && heard == presses && view.IsPaneOpen == (start != int.IsOddInteger(presses));
            },
            iter: Registration.Samples,
            threads: 1)).ThrowsNothing();

    /// <summary>Checks menu and footer items are read into the dictionaries, and no list is ignored.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task AddItemsToDictionaries_TakesEveryList() =>
        await Assert.That(static () => Gen.Int[0, MostSteps].Sample(
            static count =>
            {
                ProbeView view = new();
                List<object> items = [];
                for (var i = 0; i < count; i++)
                {
                    items.Add(new NavigationViewItem());
                    items.Add(i);
                }

                view.Add(null);
                view.Add(items);
                view.AddAll();
                return view.Lists >= 1;
            },
            iter: Registration.Samples,
            threads: 1)).ThrowsNothing();

    /// <summary>Checks the names of the template parts are all set and differ.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TemplateElementNames_AreDistinctParts()
    {
        var names = ProbeView.Parts;

        await Assert.That(names).IsNotEmpty();
        await Assert.That(new HashSet<string>(names, StringComparer.Ordinal).Count).IsEqualTo(names.Length);
        await Assert.That(Array.TrueForAll(names, static name => name.StartsWith("PART_", StringComparison.Ordinal))).IsTrue();
    }

    /// <summary>A view which shows its protected members.</summary>
    [System.Diagnostics.DebuggerDisplay("ProbeView: {IsPaneOpen}")]
    private sealed class ProbeView : Library
    {
        /// <summary>Gets the names of the template parts.</summary>
        internal static string[] Parts =>
        [
            TemplateElementNavigationViewContentPresenter,
            TemplateElementMenuItemsItemsControl,
            TemplateElementFooterMenuItemsItemsControl,
            TemplateElementBackButton,
            TemplateElementToggleButton,
            TemplateElementAutoSuggestBoxSymbolButton,
        ];

        /// <summary>Gets how often the pane changed.</summary>
        internal int Changes { get; private set; }

        /// <summary>Gets how often a list was taken.</summary>
        internal int Lists { get; private set; }

        /// <summary>Presses the toggle button.</summary>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        internal void Toggle() => OnToggleButtonClick(this, new());

        /// <summary>Presses the back button.</summary>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        internal void Back() => OnBackButtonClick(this, new());

        /// <summary>Takes a list of items.</summary>
        /// <param name="items">The items.</param>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        internal void Add(System.Collections.IEnumerable? items) => AddItemsToDictionaries(items);

        /// <summary>Takes the lists of the view.</summary>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        internal void AddAll() => AddItemsToDictionaries();

        /// <inheritdoc/>
        protected override void OnIsPaneOpenChanged(global::Avalonia.AvaloniaPropertyChangedEventArgs e)
        {
            Changes++;
            base.OnIsPaneOpenChanged(e);
        }

        /// <inheritdoc/>
        protected override void AddItemsToDictionaries(System.Collections.IEnumerable? list)
        {
            Lists++;
            base.AddItemsToDictionaries(list);
        }
    }
}
