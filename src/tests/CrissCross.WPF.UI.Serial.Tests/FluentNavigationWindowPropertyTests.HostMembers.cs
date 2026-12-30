// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Controls;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI;
using CrissCross.Reactive.WPF.UI.Controls;
#else
using CrissCross.WPF.UI;
using CrissCross.WPF.UI.Controls;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks the less used members of <c>FluentNavigationWindow</c>.</summary>
public sealed partial class FluentNavigationWindowPropertyTests
{
    /// <summary>Both forms offer back navigation before and after their templates, and name their messages.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CanNavigateBack_IsOfferedWithAndWithoutAFrame()
    {
        FluentNavigationWindow plain = new() { Name = "fluentPlain" };
        FluentNavigationWindow<GenericModel> typed = new() { Name = "fluentTyped" };
        var before = plain.CanNavigateBack is not null && typed.CanNavigateBack is not null;
        var owner = ((ICanShowMessages)typed).Owner == "fluentTyped";
        typed.Template = new(typeof(FluentNavigationWindow<GenericModel>));
        _ = typed.ApplyTemplate();
        typed.OnApplyTemplate();
        var without = typed.CanNavigateBack is not null;
        _ = plain.ApplyTemplate();
        plain.OnApplyTemplate();
        var after = plain.CanNavigateBack is not null;
        plain.Close();
        typed.Close();
        await Assert.That(before && owner && without && after).IsTrue();
    }
}
