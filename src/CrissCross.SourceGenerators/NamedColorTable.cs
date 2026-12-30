// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.SourceGenerators;

/// <summary>Describes a color table. Name lists are joined into one string so that equal tables compare equal.</summary>
/// <param name="Namespace">The namespace of the class, or an empty string for the global namespace.</param>
/// <param name="ContainingTypes">The declarations of the enclosing types, outermost first, one to a line.</param>
/// <param name="Declaration">The declaration that reopens the class.</param>
/// <param name="TypeName">The fully qualified name of the class.</param>
/// <param name="HintName">The generated file's unique name.</param>
/// <param name="ListsColors">Whether the class implements the lookup of every color.</param>
/// <param name="Overridable">Whether users can derive from the class, so the lookup is virtual.</param>
/// <param name="SourceTypeName">The fully qualified class whose colors are forwarded, or an empty string.</param>
/// <param name="Colors">The color property names, one to a line.</param>
internal readonly record struct NamedColorTable(
    string Namespace,
    string ContainingTypes,
    string Declaration,
    string TypeName,
    string HintName,
    bool ListsColors,
    bool Overridable,
    string SourceTypeName,
    string Colors);
