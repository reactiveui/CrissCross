// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Windows.Controls;
using CsCheck;
#if REACTIVELIST_REACTIVE
using SplitButton = CrissCross.Reactive.WPF.UI.Controls.SplitButton;
#else
using SplitButton = CrissCross.WPF.UI.Controls.SplitButton;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Menu hooks of <c>SplitButton</c>.</summary>
public sealed partial class SplitButtonPropertyTests
{
    /// <summary>The menu hooks move the open state, and the open hook alone leaves it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MenuHooks_FollowTheMenu()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.Bool.Array[0, 6].Sample(
                static events =>
                {
                    using ProbedSplit split = new();
                    split.Attach(new ContextMenu());
                    var open = false;
                    foreach (var opened in events)
                    {
                        split.MenuChanged(opened);
                        open = opened;
                        split.OpenStateChanged(open);
                        if (split.IsDropDownOpen != open)
                        {
                            return false;
                        }
                    }

                    return true;
                },
                threads: 1,
                iter: 10);
            return true;
        }
    }

    /// <summary>A split button whose hooks the test can call.</summary>
    private sealed class ProbedSplit : SplitButton
    {
        /// <summary>Attaches a flyout.</summary>
        /// <param name="value">The flyout.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void Attach(object value) => OnFlyoutChangedCallback(value);

        /// <summary>Reports the menu opened or closed.</summary>
        /// <param name="opened">Whether it opened.</param>
        internal void MenuChanged(bool opened)
        {
            if (opened)
            {
                OnContextMenuOpened(this, new());
            }
            else
            {
                OnContextMenuClosed(this, new());
            }
        }

        /// <summary>Reports the open state.</summary>
        /// <param name="open">The state.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void OpenStateChanged(bool open) => OnIsDropDownOpenChanged(open);
    }
}
