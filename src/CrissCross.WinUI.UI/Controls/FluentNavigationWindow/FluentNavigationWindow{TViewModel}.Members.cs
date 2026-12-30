// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Media.Animation;
using ReactiveUI;
using Splat;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <content>The members this type repeats from its sibling types, which it does not inherit from.</content>
public partial class FluentNavigationWindow<TViewModel>
{
    /// <summary>Gets the host that shows the current view.</summary>
    /// <remarks>It is registered under <see cref="Window.Name"/> when the window is first activated.</remarks>
    public ViewModelRoutedViewHost NavigationFrame { get; }

    /// <summary>Gets the stream that tells whether the frame can navigate back.</summary>
    public IObservable<bool?> CanNavigateBack => NavigationFrame.CanNavigateBackObservable;

    /// <summary>Gets or sets a value indicating whether the frame may navigate back. It may by default.</summary>
    public bool? NavigateBackIsEnabled
    {
        get => NavigationFrame.NavigateBackIsEnabled;
        set => NavigationFrame.NavigateBackIsEnabled = value;
    }

    /// <summary>Gets the animations that run when the frame shows another view. The default is an entrance.</summary>
    public TransitionCollection? NavigationTransitions => NavigationFrame.NavigationTransitions;

    /// <summary>Gets or sets the icon shown in the title bar.</summary>
    public ImageSource? TitleIcon
    {
        get => Root.TitleIcon;
        set => Root.TitleIcon = value;
    }

    /// <summary>Gets or sets the content between the icon and the title.</summary>
    public object? TitleContent
    {
        get => Root.TitleContent;
        set => Root.TitleContent = value;
    }

    /// <summary>Gets or sets the content next to the window buttons.</summary>
    public object? TitleHeader
    {
        get => Root.TitleHeader;
        set => Root.TitleHeader = value;
    }

    /// <summary>Gets or sets the content above the navigation frame.</summary>
    public object? TopContent
    {
        get => Root.TopContent;
        set => Root.TopContent = value;
    }

    /// <summary>Gets or sets the content to the left of the navigation frame.</summary>
    public object? LeftContent
    {
        get => Root.LeftContent;
        set => Root.LeftContent = value;
    }

    /// <summary>Gets or sets the content to the right of the navigation frame.</summary>
    public object? RightContent
    {
        get => Root.RightContent;
        set => Root.RightContent = value;
    }

    /// <summary>Gets or sets the content below the navigation frame.</summary>
    public object? BottomContent
    {
        get => Root.BottomContent;
        set => Root.BottomContent = value;
    }

    /// <summary>Gets or sets a value indicating whether the title bar shows the maximize button. It does by default.</summary>
    public bool ShowMaximize
    {
        get => Root.ShowMaximize;
        set => Root.ShowMaximize = value;
    }

    /// <summary>Gets or sets a value indicating whether the title bar shows the minimize button. It does by default.</summary>
    public bool ShowMinimize
    {
        get => Root.ShowMinimize;
        set => Root.ShowMinimize = value;
    }

    /// <summary>Gets or sets a value indicating whether the title bar shows the help button. It does not by default.</summary>
    public bool ShowHelp
    {
        get => Root.ShowHelp;
        set => Root.ShowHelp = value;
    }

    /// <summary>Gets or sets a value indicating whether the title bar shows the close button. It does by default.</summary>
    public bool ShowClose
    {
        get => Root.ShowClose;
        set => Root.ShowClose = value;
    }

    /// <summary>Gets the control at the root of the window.</summary>
    public IWindowChrome Chrome => Root;

    /// <summary>Gets or sets the shape of the window corners. The default is round.</summary>
    public WindowCornerPreference WindowCornerPreference
    {
        get;
        set
        {
            var oldValue = field;
            if (oldValue == value)
            {
                return;
            }

            field = value;
            OnCornerPreferenceChanged(oldValue, value);
        }
    } = WindowCornerPreference.Round;

    /// <summary>Gets or sets the material behind the content. The default is none.</summary>
    /// <remarks>A material needs <see cref="ExtendsContentIntoTitleBar"/>. High contrast shows no material.</remarks>
    public WindowBackdropType WindowBackdropType
    {
        get;
        set
        {
            var oldValue = field;
            if (oldValue == value)
            {
                return;
            }

            field = value;
            OnBackdropTypeChanged(oldValue, value);
        }
    } = WindowBackdropType.None;

    /// <summary>Gets or sets a value indicating whether a material may extend into the title bar.</summary>
    /// <remarks>The window never shows the title bar of Windows, whatever the value is.</remarks>
    public new bool ExtendsContentIntoTitleBar
    {
        get;
        set
        {
            var oldValue = field;
            if (oldValue == value)
            {
                return;
            }

            field = value;
            OnExtendsContentIntoTitleBarChanged(oldValue, value);
        }
    }

    /// <summary>Gets or sets the background of the window.</summary>
    public Brush? Background
    {
        get => Root.Background;
        set => Root.Background = value;
    }

    /// <summary>Gets or sets the content of the window.</summary>
    public new UIElement? Content
    {
        get => Root.Content as UIElement;
        set => Root.Content = value;
    }

    /// <summary>Gets or sets the title of the window.</summary>
    public new string Title
    {
        get => base.Title;
        set
        {
            base.Title = value;
            Root.Title = value ?? string.Empty;
        }
    }

    /// <summary>Gets or sets the name of the window. Message requests and navigation use it to find the window.</summary>
    public string Name
    {
        get => Frame.Name;
        set => Frame.Name = value;
    }

    /// <summary>Gets or sets the width of the window in effective pixels.</summary>
    public double Width
    {
        get => Frame.Width;
        set => Frame.Width = value;
    }

    /// <summary>Gets or sets the height of the window in effective pixels.</summary>
    public double Height
    {
        get => Frame.Height;
        set => Frame.Height = value;
    }

    /// <summary>Gets or sets the smallest width in effective pixels.</summary>
    public double MinWidth
    {
        get => Frame.MinWidth;
        set => Frame.MinWidth = value;
    }

    /// <summary>Gets or sets the smallest height in effective pixels.</summary>
    public double MinHeight
    {
        get => Frame.MinHeight;
        set => Frame.MinHeight = value;
    }

    /// <summary>Gets the name and the size of the window.</summary>
    internal WindowFrame Frame => field ??= new(this, Root);

    /// <summary>Extends the content into the title bar.</summary>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    protected void HideTitleBar() => Frame.HideTitleBar();

    /// <summary>Applies new corners to the window.</summary>
    /// <param name="oldValue">The previous corners.</param>
    /// <param name="newValue">The new corners.</param>
    protected virtual void OnCornerPreferenceChanged(WindowCornerPreference oldValue, WindowCornerPreference newValue) =>
        FluentWindows.ApplyCorners(this, _fluent.IsLoaded, newValue);

    /// <summary>Applies a new backdrop material to the window.</summary>
    /// <param name="oldValue">The previous material.</param>
    /// <param name="newValue">The new material.</param>
    protected virtual void OnBackdropTypeChanged(WindowBackdropType oldValue, WindowBackdropType newValue) =>
        FluentWindows.ApplyBackdrop(this, Root, _fluent.IsLoaded, ExtendsContentIntoTitleBar, newValue);

    /// <summary>Moves the title bar when the content starts or stops reaching into it.</summary>
    /// <param name="oldValue">The previous value.</param>
    /// <param name="newValue">The new value.</param>
    protected virtual void OnExtendsContentIntoTitleBarChanged(bool oldValue, bool newValue) => HideTitleBar();

    /// <summary>Applies the settings once the content is shown.</summary>
    /// <param name="sender">The content.</param>
    /// <param name="e">The event data.</param>
    private void OnChromeLoaded(object sender, RoutedEventArgs e)
    {
        Root.Loaded -= OnChromeLoaded;
        _fluent = _fluent with { IsLoaded = true };
        OnCornerPreferenceChanged(default, WindowCornerPreference);
        OnExtendsContentIntoTitleBarChanged(default, ExtendsContentIntoTitleBar);
        OnBackdropTypeChanged(default, WindowBackdropType);
    }
}
