// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Text;

namespace CrissCross.WPF.UI.SymbolGenerator.Tests;

/// <summary>Provides an in-memory Roslyn additional file.</summary>
/// <param name="path">The virtual file path.</param>
/// <param name="content">The optional source content.</param>
internal sealed class InMemoryAdditionalText(string path, string? content) : AdditionalText
{
    /// <inheritdoc/>
    public override string Path { get; } = path;

    /// <inheritdoc/>
    public override SourceText? GetText(CancellationToken cancellationToken = default) =>
        content is null ? null : SourceText.From(content);
}
