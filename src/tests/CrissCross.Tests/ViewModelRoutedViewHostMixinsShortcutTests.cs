// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Tests;

/// <summary>Checks host navigation through its shortcuts and runtime keys.</summary>
public partial class ViewModelRoutedViewHostMixinsTests
{
    /// <summary>Provides the primary contract used by navigation scenarios.</summary>
    private const string PrimaryContract = "primary";

    /// <summary>Provides a second contract for distinct-contract scenarios.</summary>
    private const string SecondaryContract = "secondary";

    /// <summary>Verifies host convenience navigation delegates preserve contracts and reset behavior.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task HostNavigationConvenienceMethods_DelegateToHostWithDefaultParameters()
    {
        var host = new TestViewModelRoutedViewHost("convenience");
        var viewModel = new TestViewModel("convenience");

        host.Navigate(viewModel);
        host.Navigate(viewModel, PrimaryContract);
        host.NavigateAndReset(viewModel);
        host.NavigateAndReset(viewModel, SecondaryContract);
        _ = host.NavigateBack();

        await Assert.That(host.LastContract).IsEqualTo(SecondaryContract);
        await Assert.That(host.NavigationStack.Count).IsEqualTo(1);
    }
}
