// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks <c>NavigationViewContentPresenter</c>.</summary>
public sealed partial class NavigationViewContentPresenterPropertyTests
{
    /// <summary>The step that applies the template.</summary>
    private const int ApplyStep = 0;

    /// <summary>The step that reports leaving.</summary>
    private const int LeaveStep = 1;

    /// <summary>The step that reports arriving.</summary>
    private const int ArriveStep = 2;

    /// <summary>Applying the template and each navigation notice can be repeated, and each notice raises its event.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnApplyTemplateAndOnNavigatingAndOnNavigated_RaiseTheirEvents() =>
        await Assert.That(await UiProperty.Sample(
            static () => new NoticeProbe(),
            Gen.Int[ApplyStep, ArriveStep].Array[1, 8],
            static (presenter, steps) =>
            {
                var navigating = 0;
                var navigated = 0;
                presenter.PageNavigating += Leaving;
                presenter.PageNavigated += Arrived;
                foreach (var step in steps)
                {
                    presenter.Run(step);
                }

                presenter.PageNavigating -= Leaving;
                presenter.PageNavigated -= Arrived;
                return navigating == Array.FindAll(steps, static step => step == LeaveStep).Length
                    && navigated == Array.FindAll(steps, static step => step == ArriveStep).Length;

                void Leaving(object? sender, NavigatingCancelEventArgs e) => navigating += ReferenceEquals(sender, presenter) && e.Page is not null ? 1 : 0;

                void Arrived(object? sender, NavigatedEventArgs e) => navigated += ReferenceEquals(sender, presenter) && e.Page is not null ? 1 : 0;
            })).IsTrue();

    /// <summary>Calls the notices of a presenter.</summary>
    private sealed class NoticeProbe : NavigationViewContentPresenter
    {
        /// <summary>Runs one step.</summary>
        /// <param name="step">The step to run.</param>
        internal void Run(int step)
        {
            switch (step)
            {
                case ApplyStep:
                {
                    OnApplyTemplate();
                    break;
                }

                case LeaveStep:
                {
                    OnNavigating(new() { Page = nameof(LeaveStep) });
                    break;
                }

                default:
                {
                    OnNavigated(new() { Page = nameof(ArriveStep) });
                    break;
                }
            }
        }
    }
}
