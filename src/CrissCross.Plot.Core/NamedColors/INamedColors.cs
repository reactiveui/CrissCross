// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot.NamedColors;

/// <summary>A table of named colors.</summary>
public interface INamedColors
{
    /// <summary>Gets every color of the table.</summary>
    /// <returns>An array of the colors.</returns>
    Color[] GetAllColors();
}
