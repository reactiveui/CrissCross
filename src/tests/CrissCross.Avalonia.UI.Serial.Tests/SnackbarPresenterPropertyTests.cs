// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;
using Avalonia.Interactivity;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI;
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI;
using CrissCross.Avalonia.UI.Controls;
#endif
using static CrissCross.Avalonia.UI.Tests.SnackbarLifecyclePropertyFixtures;
using Button = Avalonia.Controls.Button;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>SnackbarPresenter</c>.</summary>
public sealed partial class SnackbarPresenterPropertyTests
{
    /// <summary>Checks the presenter shows one at a time, keeping a bounded queue.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task Presenter_FollowsAModelOfItsQueue()
    {
        Gen.Int[0, Kinds - 1].Array[0, Steps].Sample(Follows, iter: Samples, threads: 1);

        // Four are queued, one more than fits, then the shown one is hidden.
        await Assert.That(Follows([default, default, default, default, (int)Operation.Hide])).IsTrue();
    }

    /// <summary>Checks the close button, a snackbar without a presenter, unloading and disposal.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task Presenter_LetsGoOfWhatItShows()
    {
        Gen.Bool.Sample(LetsGo, iter: Samples, threads: 1);

        await Assert.That(static () => new Snackbar().Show()).Throws<InvalidOperationException>();
    }
}
