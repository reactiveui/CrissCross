// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.SourceGenerators.Tests;

/// <summary>A compiled type that hides a saved member of its base class from itself alone.</summary>
public interface IGeneratedHiding
{
    /// <summary>Gets the compiled type.</summary>
    Type DerivedType { get; }

    /// <summary>Gets an instance of the type.</summary>
    object Target { get; }

    /// <summary>Reads the setting the base class declares.</summary>
    /// <returns>Its value.</returns>
    object BaseValue();
}
