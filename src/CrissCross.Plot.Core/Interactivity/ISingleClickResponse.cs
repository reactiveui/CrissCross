// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot.Interactivity;

/// <summary>A response to a click of one mouse button.</summary>
public interface ISingleClickResponse : IUserActionResponse
{
    /// <summary>Gets the button that is clicked.</summary>
    MouseButton MouseButton { get; }

    /// <summary>Gets what runs when the response fires, with the plot control and the pointer position.</summary>
    Action<IPlotControl, Pixel> ResponseAction { get; }
}
