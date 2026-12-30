// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Threading;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
using ReactiveUI.Binding.Reactive;
using Host = CrissCross.Reactive.Avalonia.ViewModelRoutedViewHost;
using HostControl = CrissCross.Reactive.Avalonia.UI.Controls.NavigationUserControl;
#else
using CrissCross.Avalonia.UI.Controls;
using ReactiveUI.Binding;
using Host = CrissCross.Avalonia.ViewModelRoutedViewHost;
using HostControl = CrissCross.Avalonia.UI.Controls.NavigationUserControl;
#endif
using static CrissCross.Avalonia.UI.Tests.NavigationHostPropertyFixtures;
using Border = Avalonia.Controls.Border;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>AppBar</c>.</summary>
public sealed partial class AppBarPropertyTests
{
    /// <summary>Checks showing, hiding and pressing on and off the app bar.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task AppBar_FollowsAModel()
    {
        Gen.Select(Gen.Int[0, BarSteps - 1], Gen.Bool, Drawn.Of).Array[0, Steps].Sample(Opens, iter: NavigationHostPropertyFixtures.Samples, threads: 1);

        await Assert.That(Opens([])).IsTrue();
    }
}
