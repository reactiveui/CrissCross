// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using static CrissCross.Tests.GallerySource;

namespace CrissCross.Tests;

/// <summary>Checks the gallery documentation.</summary>
public sealed class GalleryDocumentationTests
{
    /// <summary>Verifies that the contributor guide has the command that runs each gallery.</summary>
    /// <param name="gallery">The gallery's project name.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    [Arguments(WpfGalleryProject)]
    [Arguments(AvaloniaGalleryProject)]
    [Arguments("CrissCross.Maui.UI.Gallery")]
    public async Task GalleryDocumentation_HasTheCommandForEachGallery(string gallery)
    {
        var documentation = ReadSource("..", "docs", "contributing", "building-and-testing.md");

        await Assert.That(documentation).Contains($"dotnet run --project examples/{gallery} ");
    }
}
