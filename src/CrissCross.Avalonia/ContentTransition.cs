// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia.Controls.Presenters;

#if REACTIVE_SHIM
using UiScheduler = ReactiveUI.Primitives.Reactive.Concurrency.AvaloniaScheduler;
#else
using UiScheduler = ReactiveUI.Primitives.Concurrency.AvaloniaScheduler;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia;
#else
namespace CrissCross.Avalonia;
#endif

/// <summary>Fades new content in over the previous content, using two presenters.</summary>
public static class ContentTransition
{
    /// <summary>The animation timer interval in milliseconds.</summary>
    private const double AnimationIntervalMilliseconds = 10D;

    /// <summary>The number of opacity updates in one transition.</summary>
    private const int AnimationStepCount = 13;

    /// <summary>The template name of the second presenter.</summary>
    private const string SecondaryName = "PART_ContentPresenter2";

    /// <summary>Gets the opacity of incoming content at one step of a transition.</summary>
    /// <param name="tick">The zero-based animation tick.</param>
    /// <returns>The opacity, which rises to 1 at the last step.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public static double GetOpacity(long tick) => Math.Min((tick + 1D) / AnimationStepCount, 1D);

    /// <summary>Records a presenter the control registers.</summary>
    /// <param name="state">The control's presenters.</param>
    /// <param name="presenter">The presenter.</param>
    /// <param name="isContentPresenter">Whether the control took it as its own content presenter.</param>
    /// <returns>Whether the control should keep the presenter.</returns>
    public static bool Register(ref PresenterState state, ContentPresenter presenter, bool isContentPresenter)
    {
        ArgumentExceptionHelper.ThrowIfNull(presenter);
        if (isContentPresenter)
        {
            state = state with { Primary = presenter };
            return true;
        }

        if (presenter.Name != SecondaryName)
        {
            return false;
        }

        state = state with { Secondary = presenter };
        return true;
    }

    /// <summary>Moves the content to the hidden presenter and shows it, fading it in if asked.</summary>
    /// <param name="state">The control's presenters.</param>
    /// <param name="animation">Holds the fade, which newer content cancels. Nothing happens once it is disposed.</param>
    /// <param name="content">The content to show.</param>
    /// <param name="isAttached">Whether the control is in a visual tree.</param>
    /// <param name="withTransition">Whether the content should fade in.</param>
    public static void Show(ref PresenterState state, SerialDisposable animation, object? content, bool isAttached, bool withTransition)
    {
        ArgumentExceptionHelper.ThrowIfNull(animation);
        var (primary, secondary, isPrimaryVisible) = state;
        if (animation.IsDisposed || !isAttached || primary is null || secondary is null)
        {
            return;
        }

        animation.Disposable = null;
        var from = isPrimaryVisible ? primary : secondary;
        var to = isPrimaryVisible ? secondary : primary;
        from.Content = null;
        from.IsVisible = false;
        to.Content = null;
        to.Content = content;
        to.Opacity = 1D;
        to.IsVisible = true;
        state = state with { IsPrimaryVisible = !isPrimaryVisible };

        if (!withTransition || content is null)
        {
            return;
        }

        to.Opacity = 0D;
        var opacity = new AnimationOpacityState(to);
        animation.Disposable = Observable
            .Interval(TimeSpan.FromMilliseconds(AnimationIntervalMilliseconds))
            .Take(AnimationStepCount)
            .ObserveOn(UiScheduler.Instance)
            .Subscribe(opacity.OnNext);
    }

    /// <summary>Updates the opacity of one incoming content presenter.</summary>
    /// <param name="presenter">The presenter owned by this transition.</param>
    private sealed class AnimationOpacityState(ContentPresenter presenter)
    {
        /// <summary>Advances opacity until the incoming content is fully visible.</summary>
        /// <param name="tick">The zero-based animation tick.</param>
        public void OnNext(long tick) => presenter.Opacity = GetOpacity(tick);
    }
}
