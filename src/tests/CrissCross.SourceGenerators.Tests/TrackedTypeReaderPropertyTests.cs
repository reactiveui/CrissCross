// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;

namespace CrissCross.SourceGenerators.Tests;

/// <summary>Checks the names the settings generator writes, over generated type expressions and names.</summary>
public sealed class TrackedTypeReaderPropertyTests
{
    /// <summary>The type expressions to compile.</summary>
    private const int Expressions = 300;

    /// <summary>The deepest type expression.</summary>
    private const int MaximumDepth = 3;

    /// <summary>A type expression, and whether generated code can write it.</summary>
    private static readonly Gen<TypeExpression> Expression = Gen.Recursive<TypeExpression>(static (depth, self) =>
    {
        var leaf = Gen.OneOf(
            Gen.Const(new TypeExpression("int", true)),
            Gen.Const(new TypeExpression("string", true)),
            Gen.Const(new TypeExpression("Fine.Inner", true)),
            Gen.Const(new TypeExpression("dynamic", false)),
            Gen.Const(new TypeExpression("Gone", false)),
            Gen.Const(new TypeExpression("Gone.Inner", false)),
            Gen.Const(new TypeExpression("int*[]", false)),
            Gen.Const(new TypeExpression("delegate*<void>[]", false)));
        return depth == MaximumDepth
            ? leaf
            : Gen.OneOf(
                leaf,
                self.Select(static item => new TypeExpression($"{item.Type}[]", item.Nameable)),
                self.Select(static item => new TypeExpression($"System.Collections.Generic.List<{item.Type}>", item.Nameable)),
                Gen.Select(self, self, static (first, second) => new TypeExpression($"({first.Type}, {second.Type})", first.Nameable && second.Nameable)));
    });

    /// <summary>Checks a type is nameable only when no part of it is <c>dynamic</c>, a pointer or obsolete.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsNameable_HoldsOnlyWhenEveryPartCanBeWritten()
    {
        var checkedInputs = 0;
        Expression.Sample(
            expression =>
            {
                _ = Interlocked.Increment(ref checkedInputs);
                return TrackedTypeReader.IsNameable(GeneratorHarness.FieldType(expression.Type)) == expression.Nameable;
            },
            iter: Expressions,
            threads: 1);

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }

    /// <summary>Checks two different type names never produce the same generated class name.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ToIdentifier_IsDifferentForDifferentNames()
    {
        var name = Gen.String[Gen.Char["._ud"], 0, 6];

        var checkedInputs = PropertyCheck.Holds(Gen.Select(name, name, Drawn.Of), static pair =>
        {
            var first = TrackedTypeReader.ToIdentifier(pair.First);
            var second = TrackedTypeReader.ToIdentifier(pair.Second);
            return !first.Contains('.') && (first == second) == (pair.First == pair.Second);
        });

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }
}
