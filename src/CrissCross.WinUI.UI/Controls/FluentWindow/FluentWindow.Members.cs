// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Markup;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <content>The members this type repeats from its sibling types, which it does not inherit from.</content>
public partial class FluentWindow
{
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

    /// <summary>Gets or sets the title of the window.</summary>
    public new string Title
    {
        get => base.Title;
        set
        {
            base.Title = value;
            Chrome.Title = value ?? string.Empty;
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
    internal WindowFrame Frame => field ??= new(this, Chrome.Element);
}
