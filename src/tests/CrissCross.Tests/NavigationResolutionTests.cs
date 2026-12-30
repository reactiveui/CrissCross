// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Tests;

/// <summary>Tests <c>NavigationResolution</c>.</summary>
public sealed partial class NavigationResolutionTests
{
    /// <summary>Provides a whitespace-padded navigation contract.</summary>
    private const string DetailContract = " detail ";

    /// <summary>Provides a common object value for token scenarios.</summary>
    private const string ValueText = "value";

    /// <summary>Checks typed and untyped results keep their contract and parameter.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Results_KeepTheirContractAndParameter()
    {
        var viewModel = new TestNavigationViewModel();
        var view = new TestNavigationView { ViewModel = viewModel };
        var resolution = new NavigationResolution(viewModel, view, DetailContract, ValueText, NavigationType.Refresh);
        var typedResolution = new NavigationResolution<TestNavigationViewModel, TestNavigationView>(
            viewModel,
            view,
            "   ",
            null,
            NavigationType.New);
        await Assert.That(resolution.Contract).IsEqualTo(DetailContract);
        await Assert.That(resolution.Parameter).IsEqualTo(ValueText);
        await Assert.That(typedResolution.Contract).IsNull();
        await Assert.That(typedResolution.Parameter).IsNull();
    }
}
