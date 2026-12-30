// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Tests;

/// <summary>Tests for ViewModelRoutedViewHostMixins class.</summary>
public partial class ViewModelRoutedViewHostMixinsTests
{
    /// <summary>Verifies that navigation through the default host rejects a null view model.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task NavigateToView_WithIUseNavigation_ThrowsWhenVmIsNull()
    {
        // Arrange
        TestViewModel? vm = null;

        // Act & Assert
        await Assert
            .That(() => ((IUseNavigation)vm!).NavigateToView(new NavigationKeyRequest<TestViewModel>()))
            .Throws<ArgumentNullException>();
    }

    /// <summary>Verifies that explicitly named navigation fails when that host is not registered.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NavigateToView_WithIUseHostedNavigation_ThrowsWhenSpecificHostNotRegistered()
    {
        // Arrange
        var hostName = GetUniqueHostName();
        using var vm = new TestHostedViewModel();

        // Act & Assert
        await Assert
            .That(() =>
                ((IUseHostedNavigation)vm).NavigateToView(
                    new NavigationKeyRequest<TestViewModel> { Options = new NavigationRequestOptions { HostName = hostName }, }))
            .Throws<Exception>();
    }

    /// <summary>Verifies that navigation cannot clear history through an unregistered default host.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NavigateToViewAndClearHistory_WithIUseNavigation_ThrowsWhenSpecificHostNotRegistered()
    {
        // Arrange
        var hostName = GetUniqueHostName();
        using var vm = new TestViewModel(hostName);

        // Act & Assert - Will throw exception when trying to access non-existent host
        await Assert
            .That(() =>
                ((IUseNavigation)vm).NavigateToViewAndClearHistory(new NavigationKeyRequest<TestViewModel>()))
            .Throws<Exception>();
    }

    /// <summary>Verifies that navigating and clearing history through the default host rejects a null view model.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task NavigateToViewAndClearHistory_WithIUseNavigation_ThrowsWhenVmIsNull()
    {
        // Arrange
        TestViewModel? vm = null;

        // Act & Assert
        await Assert
            .That(() =>
                ((IUseNavigation)vm!).NavigateToViewAndClearHistory(new NavigationKeyRequest<TestViewModel>()))
            .Throws<ArgumentNullException>();
    }

    /// <summary>Verifies that navigation cannot clear history through an unregistered explicit host.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NavigateToViewAndClearHistory_WithIUseHostedNavigation_ThrowsWhenSpecificHostNotRegistered()
    {
        // Arrange
        var hostName = GetUniqueHostName();
        using var vm = new TestHostedViewModel();

        // Act & Assert - Will throw exception when trying to access non-existent host
        await Assert
            .That(() =>
                ((IUseHostedNavigation)vm).NavigateToViewAndClearHistory(
                    new NavigationKeyRequest<TestViewModel> { Options = new NavigationRequestOptions { HostName = hostName }, }))
            .Throws<Exception>();
    }
}
