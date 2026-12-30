// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia;
#else
namespace CrissCross.Avalonia;
#endif

/// <summary>Displays <see cref="ContentControl.Content" /> according to an <see cref="IDataTemplate" />.</summary>
[System.Diagnostics.DebuggerDisplay("ReactiveTransitioningContentControl: {IsDisposed}")]
public class ReactiveTransitioningContentControl : ContentControl, IDisposable
{
    /// <summary>Owns the current transition and cancels it when newer content arrives.</summary>
    private readonly SerialDisposable _animationSubscription = new();

    /// <summary>The template presenters and which one is visible.</summary>
    private PresenterState _state;

    /// <summary>Gets a value indicating whether this control has been disposed.</summary>
    public bool IsDisposed => _animationSubscription.IsDisposed;

    /// <summary>Releases resources used by this instance.</summary>
    public void Dispose()
    {
        Dispose(disposing: true);
        GC.SuppressFinalize(this);
    }

    /// <summary>Releases the active transition subscription.</summary>
    /// <param name="disposing">Whether managed resources should be released.</param>
    protected virtual void Dispose(bool disposing)
    {
        if (!disposing)
        {
            return;
        }

        _animationSubscription.Dispose();
    }

    /// <inheritdoc />
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    protected override bool RegisterContentPresenter(ContentPresenter presenter) =>
        ContentTransition.Register(ref _state, presenter, base.RegisterContentPresenter(presenter));

    /// <inheritdoc />
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        ContentTransition.Show(ref _state, _animationSubscription, Content, VisualRoot is not null, withTransition: false);
    }

    /// <inheritdoc />
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        ContentTransition.Show(ref _state, _animationSubscription, Content, VisualRoot is not null, withTransition: false);
    }

    /// <inheritdoc />
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        _animationSubscription.Disposable = null;
        base.OnDetachedFromVisualTree(e);
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property != ContentProperty)
        {
            return;
        }

        ContentTransition.Show(ref _state, _animationSubscription, Content, VisualRoot is not null, withTransition: true);
    }
}
