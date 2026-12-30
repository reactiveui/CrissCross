// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections;
using Avalonia;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Threading;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI;
using CrissCross.Reactive.Avalonia.UI.Appearance;
using CrissCross.Reactive.Avalonia.UI.Controls;
using CrissCross.Reactive.Avalonia.UI.Controls.BBCode;
using CrissCross.Reactive.Avalonia.UI.Storage;
using BarControl = CrissCross.Reactive.Avalonia.UI.Controls.AppBar;
#else
using CrissCross.Avalonia.UI;
using CrissCross.Avalonia.UI.Appearance;
using CrissCross.Avalonia.UI.Controls;
using CrissCross.Avalonia.UI.Controls.BBCode;
using CrissCross.Avalonia.UI.Storage;
using BarControl = CrissCross.Avalonia.UI.Controls.AppBar;
#endif
using static CrissCross.Avalonia.UI.Tests.AbsentPartPropertyFixtures;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>SnackbarService</c>.</summary>
public sealed partial class SnackbarServicePropertyTests
{
    /// <summary>Checks a snackbar is kept while its presenter is, and dropped with another.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task SnackbarService_KeepsThePresenterItWasLastGiven()
    {
        SnackbarPresenter[] presenters = [new(), new()];
        var service = new SnackbarService();

        Gen.Int[0, 1].Array[1, AbsentPartPropertyFixtures.Samples].Sample(
            order =>
            {
                foreach (var index in order)
                {
                    service.SetSnackbarPresenter(presenters[index]);
                }

                return ReferenceEquals(service.GetSnackbarPresenter(), presenters[order[^1]]);
            },
            iter: AbsentPartPropertyFixtures.Samples,
            threads: 1);

        await Assert.That(static () => new SnackbarService().GetSnackbarPresenter()).Throws<InvalidOperationException>();
    }
}
