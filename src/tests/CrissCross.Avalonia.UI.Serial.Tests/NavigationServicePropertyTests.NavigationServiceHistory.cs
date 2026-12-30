// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia.Controls;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI;
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI;
using CrissCross.Avalonia.UI.Controls;
#endif
using static CrissCross.Avalonia.UI.Tests.NavigationServiceHistoryPropertyFixtures;
using Border = Avalonia.Controls.Border;
using Grid = Avalonia.Controls.Grid;
using StackPanel = Avalonia.Controls.StackPanel;
using TextBlock = Avalonia.Controls.TextBlock;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>NavigationService</c>.</summary>
public sealed partial class NavigationServicePropertyTests
{
    /// <summary>Checks the service refuses to work without its parts.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task Service_RefusesMissingParts()
    {
        Gen.Int[0, PageTypes.Count - 1].Sample(
            static index =>
            {
                // Each guard is tried on a new service.
                var type = PageTypes[index];
                var service = new ExposedService();
                return IsRefused(service.RequireControl)
                    && IsRefused(service.RequirePages)
                    && IsRefused(() => _ = service.GetNavigationControl())
                    && IsRefused(() => _ = service.Navigate(type))
                    && IsRefused(() => _ = service.Navigate(type, null))
                    && IsRefused(() => _ = service.Navigate(type.Name))
                    && IsRefused(() => _ = service.Navigate(type.Name, null))
                    && IsRefused(() => _ = service.NavigateWithHierarchy(type))
                    && IsRefused(() => _ = service.NavigateWithHierarchy(type, null))
                    && IsRefused(() => _ = service.GoBack())
                    && IsRefused(() => _ = service.GoForward())
                    && HasParts(service);
            },
            threads: 1);

        await Assert.That(static () => new ExposedService().SetPageService(null!)).Throws<ArgumentNullException>();
    }
}
