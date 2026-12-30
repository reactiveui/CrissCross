// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.Maui.Controls;

namespace CrissCross.Maui.UI.Tests;

/// <summary>Checks the person picture description.</summary>
public sealed partial class PersonPictureTests
{
    /// <summary>Verifies a picture with an image is described by the display name.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task PersonPicture_WithImage_IsDescribedByName()
    {
        var imageSource = new FileImageSource { File = "ada.png" };
        var picture = new PersonPicture { DisplayName = "Ada Lovelace", Initials = "AL", Source = imageSource };

        await Assert.That(SemanticProperties.GetDescription(picture)).IsEqualTo("Ada Lovelace");
    }
}
