// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.CodeAnalysis;

namespace CrissCross.SourceGenerators.Tests;

/// <summary>What one run of a generator made.</summary>
/// <param name="Result">The result of the generator.</param>
/// <param name="Output">The compilation with the generated files added.</param>
internal readonly record struct GeneratorRun(GeneratorRunResult Result, Compilation Output);
