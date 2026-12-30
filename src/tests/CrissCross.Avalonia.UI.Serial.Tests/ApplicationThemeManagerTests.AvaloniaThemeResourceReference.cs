// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using static CrissCross.Avalonia.UI.Tests.AvaloniaThemeResourceReferenceFixtures;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>ApplicationThemeManager</c>.</summary>
public sealed partial class ApplicationThemeManagerTests
{
    /// <summary>Verifies all Avalonia UI and gallery resource references use defined resource keys.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task AvaloniaMarkupResourceReferences_ResolveToProjectOrVerifiedFluentResources()
    {
        var markupFiles = GetMarkupFiles();
        var definedKeys = ReadDefinedResourceKeys(markupFiles);
        var unresolvedReferences = GetUnresolvedResourceReferences(markupFiles, definedKeys);

        await Assert.That(unresolvedReferences).IsEmpty();
    }
}
