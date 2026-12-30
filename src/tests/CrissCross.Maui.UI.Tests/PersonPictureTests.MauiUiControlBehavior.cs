// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.Maui.Controls;

namespace CrissCross.Maui.UI.Tests;

/// <summary>Tests for <c>PersonPicture</c>.</summary>
public sealed partial class PersonPictureTests
{
    /// <summary>Verifies that a person picture derives a stable initials fallback without an image.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task PersonPicture_DisplayName_ProjectsAccessibleInitialsFallback()
    {
        var picture = new PersonPicture { DisplayName = "Ada Lovelace" };

        await Assert.That(SemanticProperties.GetDescription(picture)).IsEqualTo("Ada Lovelace");
        await Assert.That(picture.Content).IsNotNull();
    }
}
