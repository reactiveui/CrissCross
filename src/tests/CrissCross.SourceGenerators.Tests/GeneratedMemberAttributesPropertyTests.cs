// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace CrissCross.SourceGenerators.Tests;

/// <summary>Checks that the written attribute reads back as C# with the generator's name and version.</summary>
public sealed class GeneratedMemberAttributesPropertyTests
{
    /// <summary>Types from several assemblies, nested and generic ones included.</summary>
    private static readonly Gen<Type> _types = Gen.OneOf(
        typeof(NamedColorTableGenerator),
        typeof(GeneratedMemberAttributesPropertyTests),
        typeof(string),
        typeof(Environment.SpecialFolder),
        typeof(List<int>),
        typeof(CSharpSyntaxTree));

    /// <summary>The attribute parses, and its two strings are the type's full name and assembly version.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GeneratedCode_ReadsBackAsCSharp() =>
        await Assert.That(PropertyCheck.Holds(_types, static type =>
        {
            var written = $"{GeneratedMemberAttributes.GeneratedCode(type)} class Marked {{ }}";
            var declaration = (ClassDeclarationSyntax)SyntaxFactory.ParseCompilationUnit(written).Members[0];
            var attribute = declaration.AttributeLists[0].Attributes[0];
            var arguments = attribute.ArgumentList!.Arguments;
            return !declaration.ContainsDiagnostics
                && attribute.Name.ToString() == "global::System.CodeDom.Compiler.GeneratedCode"
                && ((LiteralExpressionSyntax)arguments[0].Expression).Token.ValueText == type.FullName
                && ((LiteralExpressionSyntax)arguments[1].Expression).Token.ValueText == type.Assembly.GetName().Version!.ToString();
        })).IsGreaterThan(0);
}
