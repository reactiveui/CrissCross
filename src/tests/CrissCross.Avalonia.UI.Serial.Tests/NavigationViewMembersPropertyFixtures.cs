// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections;
using Avalonia;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;
using Avalonia.Interactivity;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
using NavigationViewItem = CrissCross.Reactive.Avalonia.UI.Controls.NavigationViewItem;
#else
using CrissCross.Avalonia.UI.Controls;
using NavigationViewItem = CrissCross.Avalonia.UI.Controls.NavigationViewItem;
#endif
using Border = Avalonia.Controls.Border;
using Button = Avalonia.Controls.Button;
using ItemsControl = Avalonia.Controls.ItemsControl;
using StackPanel = Avalonia.Controls.StackPanel;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>The setup the navigation view members tests share.</summary>
internal static class NavigationViewMembersPropertyFixtures
{
    /// <summary>The number of samples of the properties which show a window.</summary>
    internal const int Samples = 30;

    /// <summary>The most menu items.</summary>
    internal const int Most = 4;

    /// <summary>Shows a navigation view over its own template and uses its parts.</summary>
    /// <param name="items">The number of menu items.</param>
    /// <param name="footers">The number of footer items.</param>
    /// <param name="presses">For each press, whether it is the toggle rather than the back button.</param>
    /// <returns><see langword="true"/> when the parts did their work.</returns>
    internal static bool Drives(int items, int footers, bool[] presses)
    {
        var view = new ExposedView();
        for (var i = 0; i < items; i++)
        {
            _ = view.MenuItems.Add(new NavigationViewItem { TargetPageTag = $"item {i}" });
        }

        for (var i = 0; i < footers; i++)
        {
            _ = view.FooterMenuItems.Add(new NavigationViewItem { TargetPageTag = $"footer {i}" });
        }

        var toggle = new Button { Name = ExposedView.Part(0) };
        var back = new Button { Name = ExposedView.Part(1) };
        view.Template = new FuncControlTemplate<NavigationView>((_, scope) =>
        {
            scope.Register(toggle.Name!, toggle);
            scope.Register(back.Name!, back);
            return new StackPanel { Children = { toggle, back } };
        });
        using ControlHost host = new(view);
        List<object?> opened = [];
        List<object?> closed = [];
        view.PaneOpened += (_, e) => opened.Add(e);
        view.PaneClosed += (_, e) => closed.Add(e);
        var isOpen = view.IsPaneOpen;
        var toggles = 0;
        var backs = 0;
        foreach (var isToggle in presses)
        {
            (isToggle ? toggle : back).RaiseEvent(new(Button.ClickEvent));
            toggles += isToggle ? 1 : 0;
            backs += isToggle ? 0 : 1;
            isOpen ^= isToggle;
            if (view.IsPaneOpen != isOpen)
            {
                return false;
            }
        }

        var isRegistered = view.Registers(items, footers);
        return Every.One(
            isRegistered && ExposedView.PartsAreNamed(),
            view.Templates == 1,
            view.Toggles == toggles && view.Backs == backs,
            view.PaneChanges == toggles,
            opened.Count + closed.Count == toggles);
    }

    /// <summary>A navigation view which shows its protected members.</summary>
    [System.Diagnostics.DebuggerDisplay("ExposedView: {Templates}")]
    internal sealed class ExposedView : NavigationView
    {
        /// <summary>The registrations made.</summary>
        private int _registrations;

        /// <summary>Gets the templates applied.</summary>
        internal int Templates { get; private set; }

        /// <summary>Gets the presses of the toggle button.</summary>
        internal int Toggles { get; private set; }

        /// <summary>Gets the presses of the back button.</summary>
        internal int Backs { get; private set; }

        /// <summary>Gets the changes of the pane.</summary>
        internal int PaneChanges { get; private set; }

        /// <inheritdoc/>
        protected override Type StyleKeyOverride => typeof(NavigationView);

        /// <summary>Gets the name of a button part.</summary>
        /// <param name="kind">Nought for the toggle button, otherwise the back button.</param>
        /// <returns>The name.</returns>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        internal static string Part(int kind) => kind == 0 ? TemplateElementToggleButton : TemplateElementBackButton;

        /// <summary>Checks each part name is a template part name.</summary>
        /// <returns><see langword="true"/> when they are.</returns>
        internal static bool PartsAreNamed()
        {
            string[] names =
            [
                TemplateElementNavigationViewContentPresenter,
                TemplateElementMenuItemsItemsControl,
                TemplateElementFooterMenuItemsItemsControl,
                TemplateElementAutoSuggestBoxSymbolButton,
            ];
            foreach (var name in names)
            {
                if (!name.StartsWith("PART_", StringComparison.Ordinal))
                {
                    return false;
                }
            }

            return new HashSet<string>(names, StringComparer.Ordinal).Count == names.Length;
        }

        /// <summary>Registers the items again, all of them and then a list of one.</summary>
        /// <param name="items">The number of menu items.</param>
        /// <param name="footers">The number of footer items.</param>
        /// <returns><see langword="true"/> when registering changes no items and each is found by tag.</returns>
        internal bool Registers(int items, int footers)
        {
            if (!Every.Ran(AddItemsToDictionaries))
            {
                return false;
            }

            var added = new NavigationViewItem(typeof(Border)) { TargetPageTag = "added", TargetPageFactory = static () => new Border() };
            AddItemsToDictionaries(new[] { added });
            var isFound = Navigate("added") && ReferenceEquals(SelectedItem, added);
            return isFound && MenuItems.Count == items && FooterMenuItems.Count == footers && _registrations > 0;
        }

        /// <inheritdoc/>
        protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
        {
            if (e is not null)
            {
                Templates++;
            }

            base.OnApplyTemplate(e!);
        }

        /// <inheritdoc/>
        protected override void OnToggleButtonClick(object? sender, RoutedEventArgs e)
        {
            if (e is not null)
            {
                Toggles++;
            }

            base.OnToggleButtonClick(sender, e!);
        }

        /// <inheritdoc/>
        protected override void OnBackButtonClick(object? sender, RoutedEventArgs e)
        {
            if (e is not null)
            {
                Backs++;
            }

            base.OnBackButtonClick(sender, e!);
        }

        /// <inheritdoc/>
        protected override void OnIsPaneOpenChanged(AvaloniaPropertyChangedEventArgs e)
        {
            if (e.Property == IsPaneOpenProperty)
            {
                PaneChanges++;
            }

            base.OnIsPaneOpenChanged(e);
        }

        /// <inheritdoc/>
        protected override void AddItemsToDictionaries()
        {
            if (Every.Ran(base.AddItemsToDictionaries))
            {
                _registrations++;
            }
        }

        /// <inheritdoc/>
        protected override void AddItemsToDictionaries(IEnumerable? list)
        {
            if (list is not null)
            {
                _registrations++;
            }

            base.AddItemsToDictionaries(list);
        }
    }
}
