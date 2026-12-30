// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
using CsCheck;
#if REACTIVELIST_REACTIVE
using Image = CrissCross.Reactive.WPF.UI.Controls.Image;
#else
using Image = CrissCross.WPF.UI.Controls.Image;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests.WpfOnly;
#else
namespace CrissCross.WPF.UI.Tests.WpfOnly;
#endif

/// <summary>Corner members of <c>Image</c>.</summary>
public sealed partial class ImagePropertyTests
{
    /// <summary>The read-only key writes the inner corner the property reports.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task InnerCornerKey_WritesTheProperty()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.Int[0, 1000].Sample(
                static size =>
                {
                    Image image = new();
                    CornerRadius corner = new(size);
                    image.SetValue(Image.InnerCornerRadiusPropertyKey, corner);
                    return (CornerRadius)image.GetValue(Image.InnerCornerRadiusProperty) == corner;
                },
                threads: 1,
                iter: 20);
            return true;
        }
    }
}
