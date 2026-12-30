// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia.Controls.Presenters;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia;
#else
using CrissCross.Avalonia;
#endif

namespace CrissCross.Avalonia.Tests;

/// <summary>Checks the shared host behaviour over generated names and presenters.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
public sealed class NavigationHostingPropertyTests
{
    /// <summary>The inputs drawn for a rule that makes controls.</summary>
    private const int Iterations = 50;

    /// <summary>Checks a frame always carries the name the naming rule chooses.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CreateFrame_AlwaysUsesTheChosenName() =>
        await Assert.That(static () => Gen.Select(Gen.String.Null(), Gen.OneOf<bool?>(null, false, true), Drawn.Of).Sample(
            static (stored, navigateBack) =>
            {
                var owner = new NavigationUserControl();
                var state = new NavigationHostNameState(stored, false);

                using var frame = NavigationHosting.CreateFrame(owner, ref state, "Kind", navigateBack);

                return frame.HostName == state.Name && frame.NavigateBackIsEnabled == navigateBack;
            },
            iter: Iterations,
            threads: 1)).ThrowsNothing();

    /// <summary>Checks registering names the frame for its owner, and keeps a name the frame already has.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Register_NamesTheFrameAfterTheChosenHostName() =>
        await Assert.That(static () => Gen.Select(Gen.String[Gen.Char.AlphaNumeric, 1, 8], Gen.Bool, Drawn.Of).Sample(
            static (stored, isNamed) =>
            {
                var owner = new NavigationUserControl();
                var state = new NavigationHostNameState(stored, false);
                using var frame = new ViewModelRoutedViewHost();
                if (isNamed)
                {
                    frame.Name = "own";
                }

                NavigationHosting.Register(owner, frame, ref state, "Kind");

                return frame.HostName == state.Name && frame.Name == (isNamed ? "own" : state.Name);
            },
            iter: Iterations,
            threads: 1)).ThrowsNothing();

    /// <summary>Checks a changed back navigation setting reaches the frame, and other changes leave it alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ApplyWindowChange_PassesOnBackNavigation() =>
        await Assert.That(static () => Gen.OneOf<bool?>(null, false, true).Array[1, 5].Sample(
            static values =>
            {
                var window = new NavigationWindow();
                var state = new NavigationHostNameState(null, false);
                window.PropertyChanged += (_, change) => NavigationHosting.ApplyWindowChange(window, change, ref state);
                var matches = true;
                foreach (var value in values)
                {
                    window.NavigateBackIsEnabled = value;
                    matches &= window.NavigationFrame?.NavigateBackIsEnabled == value;
                }

                window.Close();

                return matches;
            },
            iter: Iterations,
            threads: 1)).ThrowsNothing();

    /// <summary>Checks a presenter receives the frame exactly when it is named for it and empty.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Present_DependsOnNameAndContent() =>
        await Assert.That(static () => Gen.Select(Gen.Bool, Gen.Bool, Drawn.Of).Sample(
            static (isNamed, isFilled) =>
            {
                using var frame = new ViewModelRoutedViewHost();
                var presenter = new ContentPresenter { Name = isNamed ? "PART_ContentPresenter" : "Other", Content = isFilled ? "kept" : null };

                NavigationHosting.Present(presenter, frame);

                return ReferenceEquals(presenter.Content, frame) == (isNamed && !isFilled);
            },
            iter: Iterations,
            threads: 1)).ThrowsNothing();
}
