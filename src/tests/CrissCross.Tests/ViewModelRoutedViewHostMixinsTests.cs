// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Tests;

/// <summary>Tests how routed view hosts register and receive navigation requests.</summary>
public partial class ViewModelRoutedViewHostMixinsTests
{
    /// <summary>Verifies that the host generic navigation shim rejects a null host.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task Navigate_GenericHostShimWithNullHost_ThrowsArgumentNullException()
    {
        IViewModelRoutedViewHost? viewHost = null;

        await Assert
            .That(() => viewHost!.Navigate(new NavigationKeyRequest<TestViewModel>()))
            .Throws<ArgumentNullException>();
    }

    /// <summary>Verifies that the host generic reset shim rejects a null host.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task NavigateAndReset_GenericHostShimWithNullHost_ThrowsArgumentNullException()
    {
        IViewModelRoutedViewHost? viewHost = null;

        await Assert
            .That(() => viewHost!.NavigateAndReset(new NavigationKeyRequest<TestViewModel>()))
            .Throws<ArgumentNullException>();
    }

    /// <summary>Verifies that clearing history fails when the view model names an unregistered host.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task ClearHistory_WithIUseNavigation_ThrowsWhenSpecificHostNotRegistered()
    {
        // Arrange
        var hostName = GetUniqueHostName();
        var vm = new TestViewModel(hostName);

        // Act & Assert
        await Assert.That(() => vm.ClearHistory()).Throws<Exception>();
    }

    /// <summary>Verifies that clearing history throws an argument exception when the view model is null.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task ClearHistory_WithIUseNavigation_ThrowsWhenVmIsNull()
    {
        // Arrange
        TestViewModel? vm = null;

        // Act & Assert
        await Assert.That(() => vm!.ClearHistory()).Throws<ArgumentNullException>();
    }

    /// <summary>Verifies that clearing history fails when the explicit host name has no registration.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task ClearHistory_WithIUseHostedNavigation_ThrowsWhenSpecificHostNotRegistered()
    {
        // Arrange
        var hostName = GetUniqueHostName();
        var vm = new TestHostedViewModel();

        // Act & Assert
        await Assert.That(() => vm.ClearHistory(hostName)).Throws<Exception>();
    }

    /// <summary>Verifies that backward navigation fails when the view model names an unregistered host.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task NavigateBack_WithIUseNavigation_ThrowsWhenSpecificHostNotRegistered()
    {
        // Arrange
        var hostName = GetUniqueHostName();
        var vm = new TestViewModel(hostName);

        // Act & Assert
        await Assert.That(() => ((IUseNavigation)vm).NavigateBack()).Throws<Exception>();
    }

    /// <summary>Verifies that backward navigation throws an argument exception when the view model is null.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task NavigateBack_WithIUseNavigation_ThrowsWhenVmIsNull()
    {
        // Arrange
        TestViewModel? vm = null;

        // Act & Assert
        await Assert.That(() => ((IUseNavigation)vm!).NavigateBack()).Throws<ArgumentNullException>();
    }

    /// <summary>Verifies that backward navigation fails when the explicit host name has no registration.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task NavigateBack_WithIUseHostedNavigation_ThrowsWhenSpecificHostNotRegistered()
    {
        // Arrange
        var hostName = GetUniqueHostName();
        var vm = new TestHostedViewModel();

        // Act & Assert
        await Assert.That(() => vm.NavigateBack(hostName)).Throws<Exception>();
    }
}
