// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;
using System.Windows.Media.Animation;

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Controls;
using CsCheck;
using Button = CrissCross
#if REACTIVELIST_REACTIVE
    .Reactive
#endif
    .WPF.UI.Controls.Button;

namespace CrissCross.Reactive.WPF.UI.Tests.WpfOnly;

#else
using CrissCross.WPF.UI.Controls;
using CsCheck;
using Button = CrissCross
#if REACTIVELIST_REACTIVE
    .Reactive
#endif
    .WPF.UI.Controls.Button;

namespace CrissCross.WPF.UI.Tests.WpfOnly;
#endif

/// <summary>Checks <c>ContextMenu</c>.</summary>
public sealed class ContextMenuPropertyTests
{
    /// <summary>Verifies a split button can lose its template parts, and controls that need parts say so.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TemplateHooks_HandleAMissingTemplate()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.Bool.Sample(
                static open =>
                {
                    using var split = new ProbeSplit();
                    split.Attach(new ContextMenu());
                    split.Opened();
                    var opened = split.IsDropDownOpen;
                    split.Closed();
                    split.Changed(open);
                    split.Release();
                    split.Attach(new ContextMenu());

                    // With no template applied, none of these has its parts, and each carries on.
                    new ProbeSuggest().OnApplyTemplate();
                    new NavigationView().OnApplyTemplate();
                    new FluentNavigationWindow().OnApplyTemplate();
                    return opened && !split.IsDropDownOpen;
                },
                iter: 4,
                threads: 1);
            return true;
        }
    }

    /// <summary>A split button.</summary>
    [DebuggerDisplay("ProbeSplit: {IsDropDownOpen}")]
    private sealed class ProbeSplit : SplitButton
    {
        /// <summary>Reports the menu opened.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void Opened() => OnContextMenuOpened(this, new());

        /// <summary>Reports the menu closed.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void Closed() => OnContextMenuClosed(this, new());

        /// <summary>Reports an open state.</summary>
        /// <param name="open">The state.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void Changed(bool open) => OnIsDropDownOpenChanged(open);

        /// <summary>Releases the template parts.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void Release() => ReleaseTemplateResources();

        /// <summary>Attaches a flyout.</summary>
        /// <param name="value">The flyout.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void Attach(object value) => OnFlyoutChangedCallback(value);
    }

    /// <summary>A suggestion box.</summary>
    [DebuggerDisplay("ProbeSuggest")]
    private sealed class ProbeSuggest : AutoSuggestBox;
}
