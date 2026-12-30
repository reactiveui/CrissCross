// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.SourceGenerators.Tests;

/// <summary>A compiled color table.</summary>
public interface IGeneratedColorTables
{
    /// <summary>Lists the identifiers of the colors the table lists.</summary>
    /// <returns>The identifiers in order.</returns>
    IReadOnlyList<string> Identifiers();

    /// <summary>Lists the identifiers of the colors a class derived from the table lists.</summary>
    /// <returns>The identifiers, or an empty list when the table is sealed.</returns>
    IReadOnlyList<string> DerivedIdentifiers();

    /// <summary>Lists the names that the table gives its colors.</summary>
    /// <returns>The names in order.</returns>
    IReadOnlyList<string> Names();
}
