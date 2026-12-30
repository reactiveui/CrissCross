// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.SourceGenerators.Tests;

/// <summary>A type expression in source text, and whether generated code can write it.</summary>
/// <param name="Type">The type expression.</param>
/// <param name="Nameable">Whether generated code can write it.</param>
internal readonly record struct TypeExpression(string Type, bool Nameable);
