// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Controls;
using static CrissCross.Maui.UI.Tests.MauiPropertyTestSupport;

namespace CrissCross.Maui.UI.Tests;

/// <summary>Checks the resource and builder registration helpers.</summary>
public sealed class MauiUiAppBuilderExtensionsPropertyTests
{
    /// <summary>Checks a theme subscription drops a collected dictionary and copes with a collected application.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ThemeSubscription_CopesWithCollectedTargets()
    {
        var application = new Application();
        var resources = new ResourceDictionary();
        using var orphaned = new MauiUiAppBuilderExtensions.MauiUiThemeSubscription(new WeakReference<ResourceDictionary>(null!), new WeakReference<Application>(application));
        using var homeless = new MauiUiAppBuilderExtensions.MauiUiThemeSubscription(new WeakReference<ResourceDictionary>(resources), new WeakReference<Application>(null!));

        orphaned.HandleRequestedThemeChanged(application, new(AppTheme.Dark));
        homeless.HandleRequestedThemeChanged(application, new(AppTheme.Dark));

        await Assert.That(OfKind<CrissCrossMauiDarkTheme>(resources.MergedDictionaries).Count).IsEqualTo(1);
    }
}
