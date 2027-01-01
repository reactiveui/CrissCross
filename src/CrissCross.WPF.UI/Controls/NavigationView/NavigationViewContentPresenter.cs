// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Navigation;
using CrissCross.ControlRules;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Animations;
#else
using CrissCross.WPF.UI.Animations;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Displays the active page and manages transitions and navigation notifications.</summary>
/// <seealso cref="Frame" />
[DebuggerDisplay("{ToString(),nq}")]
public class NavigationViewContentPresenter : Frame
{
    /// <summary>Property for <see cref="TransitionDuration"/>.</summary>
    public static readonly DependencyProperty TransitionDurationProperty = DependencyProperty.Register(
        nameof(TransitionDuration),
        typeof(int),
        typeof(NavigationViewContentPresenter),
        new FrameworkPropertyMetadata(200));

    /// <summary>Property for <see cref="Transition"/>.</summary>
    public static readonly DependencyProperty TransitionProperty = DependencyProperty.Register(
        nameof(Transition),
        typeof(Transition),
        typeof(NavigationViewContentPresenter),
        new FrameworkPropertyMetadata(Transition.FadeInWithSlide));

    /// <summary>Property for <see cref="IsDynamicScrollViewerEnabled"/>.</summary>
    public static readonly DependencyProperty IsDynamicScrollViewerEnabledProperty = DependencyProperty.Register(
        nameof(IsDynamicScrollViewerEnabled),
        typeof(bool),
        typeof(NavigationViewContentPresenter),
        new FrameworkPropertyMetadata(true, FrameworkPropertyMetadataOptions.AffectsMeasure));

    /// <summary>Initializes static members of the <see cref="NavigationViewContentPresenter"/> class.</summary>
    /// <remarks>Hides the frame's built-in navigation controls, uses the parent's journal and sandboxes external content.</remarks>
    static NavigationViewContentPresenter()
    {
        DefaultStyleKeyProperty.OverrideMetadata(
            typeof(NavigationViewContentPresenter),
            new FrameworkPropertyMetadata(typeof(NavigationViewContentPresenter)));

        NavigationUIVisibilityProperty.OverrideMetadata(
            typeof(NavigationViewContentPresenter),
            new FrameworkPropertyMetadata(NavigationUIVisibility.Hidden));

        SandboxExternalContentProperty.OverrideMetadata(
            typeof(NavigationViewContentPresenter),
            new FrameworkPropertyMetadata(true));

        JournalOwnershipProperty.OverrideMetadata(
            typeof(NavigationViewContentPresenter),
            new FrameworkPropertyMetadata(JournalOwnership.UsesParentJournal));

        ScrollViewer.CanContentScrollProperty.OverrideMetadata(typeof(Page), new FrameworkPropertyMetadata(true));
    }

    /// <summary>Initializes a new instance of the <see cref="NavigationViewContentPresenter"/> class.</summary>
    public NavigationViewContentPresenter()
    {
        Navigating += static (sender, eventArgs) =>
        {
            if (eventArgs.Content is null)
            {
                return;
            }

            ((NavigationViewContentPresenter)sender).OnNavigating(eventArgs);
        };

        Navigated += static (sender, eventArgs) =>
        {
            var self = (NavigationViewContentPresenter)sender;

            if (eventArgs.Content is null)
            {
                return;
            }

            self.OnNavigated(eventArgs);
        };
    }

    /// <summary>Gets or sets the transition duration in milliseconds.</summary>
    /// <value>The duration. The default is 200. Values below 1 skip the transition.</value>
    [Bindable(true)]
    [Category("Appearance")]
    public int TransitionDuration
    {
        get => (int)GetValue(TransitionDurationProperty);
        set => SetValue(TransitionDurationProperty, value);
    }

    /// <summary>Gets or sets the animation applied to the new page. The default fades in and slides.</summary>
    public Transition Transition
    {
        get => (Transition)GetValue(TransitionProperty);
        set => SetValue(TransitionProperty, value);
    }

    /// <summary>Gets a value indicating whether the current page allows content scrolling.</summary>
    public bool IsDynamicScrollViewerEnabled
    {
        get => (bool)GetValue(IsDynamicScrollViewerEnabledProperty);
        protected set => SetValue(IsDynamicScrollViewerEnabledProperty, BooleanBoxes.Of(value));
    }

    /// <summary>Notifies the content, its view model and its data context, each when it listens for navigation.</summary>
    /// <param name="content">The page. Null sends no notification.</param>
    /// <param name="notify">Tells one listener what happened.</param>
    internal static void NotifyContent(object? content, Action<INavigationAware> notify)
    {
        if (content is INavigationAware page)
        {
            notify(page);
        }

        if (content is INavigableView<object> { ViewModel: INavigationAware viewModel })
        {
            notify(viewModel);
        }

        if (content is not FrameworkElement { DataContext: INavigationAware context })
        {
            return;
        }

        notify(context);
    }

    /// <summary>Registers a handler that notifies the current page when the presenter unloads.</summary>
    /// <param name="e">The initialization event data.</param>
    protected override void OnInitialized(EventArgs e)
    {
        base.OnInitialized(e);

        // I didn't understand something, but why is it necessary?
        Unloaded += static (sender, _) => NotifyContentAboutNavigatingFrom(((NavigationViewContentPresenter)sender).Content);
    }

    /// <summary>Marks either side mouse button as handled before calling the frame's mouse handler.</summary>
    /// <param name="e">The mouse event identifying the pressed button.</param>
    protected override void OnMouseDown(MouseButtonEventArgs e)
    {
        if (e?.ChangedButton is MouseButton.XButton1 or MouseButton.XButton2)
        {
            e.Handled = true;
        }

        base.OnMouseDown(e);
    }

    /// <summary>Notifies the incoming page, then the current page, when the frame begins navigating.</summary>
    /// <param name="eventArgs">The new content and the navigator handling the request.</param>
    protected virtual void OnNavigating(System.Windows.Navigation.NavigatingCancelEventArgs eventArgs)
    {
        NotifyContentAboutNavigatingTo(eventArgs?.Content);

        if (eventArgs?.Navigator is not NavigationViewContentPresenter navigator)
        {
            return;
        }

        NotifyContentAboutNavigatingFrom(navigator.Content);
    }

    /// <summary>Applies the page transition and reads the new page's content scrolling setting.</summary>
    /// <param name="eventArgs">The navigation data containing the new page.</param>
    protected virtual void OnNavigated(NavigationEventArgs eventArgs)
    {
        ApplyTransitionEffectToNavigatedPage(eventArgs?.Content);

        if (eventArgs?.Content is not DependencyObject dependencyObject)
        {
            return;
        }

        IsDynamicScrollViewerEnabled = ScrollViewer.GetCanContentScroll(dependencyObject);
    }

    /// <summary>Notifies the page being opened.</summary>
    /// <param name="content">The page being opened.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void NotifyContentAboutNavigatingTo(object? content) =>
        NotifyContent(content, static listener => listener.OnNavigatedTo());

    /// <summary>Notifies the page being left.</summary>
    /// <param name="content">The page being left.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void NotifyContentAboutNavigatingFrom(object content) =>
        NotifyContent(content, static listener => listener.OnNavigatedFrom());

    /// <summary>Starts the configured transition if the new page exists and the duration is at least one millisecond.</summary>
    /// <param name="content">The page to animate, or null to skip the transition.</param>
    private void ApplyTransitionEffectToNavigatedPage(object? content)
    {
        if (content is null || TransitionDuration < 1)
        {
            return;
        }

        _ = TransitionAnimationProvider.ApplyTransition(content, Transition, TransitionDuration);
    }
}
