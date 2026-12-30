// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot.Interactivity;

/// <summary>A response to a press of one key.</summary>
public interface IKeyPressResponse : IUserActionResponse
{
    /// <summary>Gets the key that is pressed.</summary>
    Key Key { get; }

    /// <summary>Gets what runs when the response fires, with the plot control and the pointer position.</summary>
    Action<IPlotControl, Pixel> ResponseAction { get; }
}
