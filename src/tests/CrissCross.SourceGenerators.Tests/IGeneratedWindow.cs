// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.SourceGenerators.Tests;

/// <summary>A compiled window with settings in a base class and a nested namespace.</summary>
public interface IGeneratedWindow
{
    /// <summary>Gets the compiled type.</summary>
    Type WindowType { get; }

    /// <summary>Gets an instance of the type.</summary>
    object Target { get; }

    /// <summary>Gets the value of the compiled enum that the level setting declares as its default.</summary>
    /// <param name="value">The number of the enum value.</param>
    /// <returns>The boxed enum value.</returns>
    object Kind(int value);

    /// <summary>Sets the identifier property.</summary>
    /// <param name="key">The identifier.</param>
    void SetKey(object key);

    /// <summary>Raises the event that saves the settings.</summary>
    void Move();

    /// <summary>Raises the event that stops tracking.</summary>
    void Close();
}
