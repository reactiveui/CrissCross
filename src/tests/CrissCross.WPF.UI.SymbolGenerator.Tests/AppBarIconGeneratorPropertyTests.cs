// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Xml.Linq;
using CsCheck;

namespace CrissCross.WPF.UI.SymbolGenerator.Tests;

/// <summary>Checks the rules of <c>AppBarIconGenerator</c>.</summary>
public sealed class AppBarIconGeneratorPropertyTests
{
    /// <summary>The most paths in a generated drawing.</summary>
    private const int MaximumPaths = 5;

    /// <summary>The path data of a drawing is its paths in order, after one fill rule.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ReadPathData_JoinsThePaths() =>
        await Assert.That(static () => Gen.Select(Gen.Int[0, 99], Gen.Bool, Drawn.Of).Array[1, MaximumPaths].Sample(static paths =>
        {
            var root = new XElement("svg");
            List<string> expected = [];
            foreach (var (number, hasRule) in paths)
            {
                var data = $"M {number},0 Z";
                root.Add(new XElement("path", new XAttribute("d", hasRule ? $"F1 {data}" : data)));
                expected.Add(data);
            }

            return string.Equals(AppBarIconGenerator.ReadPathData(new(root)), $"F1 {string.Join(' ', expected)}", StringComparison.Ordinal);
        })).ThrowsNothing();
}
