// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Windowing;
using ReactiveUI;
using WinRT.Interop;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <content>The members this type repeats from its sibling types, which it does not inherit from.</content>
public partial class MessageBox
{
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
    internal WindowFrame Frame => field ??= new(this, _chrome);
}
