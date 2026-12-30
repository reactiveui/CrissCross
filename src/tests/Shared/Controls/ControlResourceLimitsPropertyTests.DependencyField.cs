// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI;
using CrissCross.Reactive.WinUI.UI.Controls;
using AppBar = CrissCross.Reactive.WinUI.UI.AppBar;
using BreadcrumbBar = CrissCross.Reactive.WinUI.UI.Controls.BreadcrumbBar;
using InfoBar = CrissCross.Reactive.WinUI.UI.Controls.InfoBar;
using TitleBar = CrissCross.Reactive.WinUI.UI.Controls.TitleBar;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI;
using CrissCross.WinUI.UI.Controls;
using AppBar = CrissCross.WinUI.UI.AppBar;
using BreadcrumbBar = CrissCross.WinUI.UI.Controls.BreadcrumbBar;
using InfoBar = CrissCross.WinUI.UI.Controls.InfoBar;
using TitleBar = CrissCross.WinUI.UI.Controls.TitleBar;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#elif REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI;
using CrissCross.Reactive.WPF.UI.Controls;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using CrissCross.WPF.UI;
using CrissCross.WPF.UI.Controls;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks <c>ControlResourceLimits</c>.</summary>
#if CRISSCROSS_WINUI
public sealed class ControlResourceLimitsPropertyTests
#else
public sealed partial class ControlResourceLimitsPropertyTests
#endif
{
    /// <summary>A small length for the other limits.</summary>
    private const int OtherLength = 2;

    /// <summary>Verifies limits with the same values are equal, and one changed value makes them differ.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ResourceLimits_CompareByValue()
    {
        Gen.Select(Gen.Int[1, int.MaxValue], Gen.Int[1, int.MaxValue], Drawn.Of).Sample(static (length, depth) =>
        {
            var first = ControlResourceLimits.Default with { MaximumTagLength = length, MaximumNestingDepth = depth };
            var same = first with { };
            var other = first with { MaximumTagLength = length == 1 ? OtherLength : length - 1 };
            return first == same
                && first != other
                && first.Equals(same)
                && first.Equals((object)same)
                && !first.Equals(other)
                && first.GetHashCode() == same.GetHashCode()
                && first.ToString().Contains(nameof(ControlResourceLimits.MaximumTagLength), StringComparison.Ordinal);
        });
        await Task.CompletedTask;
    }
}
