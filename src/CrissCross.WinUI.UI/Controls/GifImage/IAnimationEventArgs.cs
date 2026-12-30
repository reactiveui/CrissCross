// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Describes an animation event that travels from an image up to the elements that hold it.</summary>
public interface IAnimationEventArgs
{
    /// <summary>Gets the image or brush that the event is about.</summary>
    object Source { get; }

    /// <summary>Gets or sets a value indicating whether the event is dealt with.</summary>
    /// <value>True to keep the event from the elements further up. The default is false.</value>
    bool Handled { get; set; }
}
