// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot.Interactivity;

/// <summary>A response to a double click of one mouse button.</summary>
public interface IDoubleClickResponse : IUserActionResponse
{
    /// <summary>Gets the button that is double clicked.</summary>
    MouseButton MouseButton { get; }

    /// <summary>Gets what runs when the response fires, with the plot control and the pointer position.</summary>
    Action<IPlotControl, Pixel> ResponseAction { get; }

    /// <summary>Gets or sets the longest time between the clicks.</summary>
    TimeSpan MaximumTimeBetweenClicks { get; set; }
}
