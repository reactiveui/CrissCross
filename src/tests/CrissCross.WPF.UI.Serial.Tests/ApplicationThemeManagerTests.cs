// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Appearance;
#else
using CrissCross.WPF.UI.Appearance;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Examples of the theme manager's notification.</summary>
public sealed class ApplicationThemeManagerTests
{
    /// <summary>A listener hears the theme, and raising with nobody listening does nothing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Raise_WorksWithAndWithoutAListener()
    {
        List<ApplicationTheme> heard = [];
        ApplicationThemeManager.Raise(null, ApplicationTheme.Dark, default);
        ApplicationThemeManager.Raise((_, args) => heard.Add(args.CurrentApplicationTheme), ApplicationTheme.Light, default);
        await Assert.That(heard).IsEquivalentTo([ApplicationTheme.Light]);
    }
}
