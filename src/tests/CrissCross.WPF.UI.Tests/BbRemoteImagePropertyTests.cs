// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Threading;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Controls.BBCode;
using Image = CrissCross.Reactive.WPF.UI.Controls.Image;
#else
using CrissCross.WPF.UI.Controls.BBCode;
using Image = CrissCross.WPF.UI.Controls.Image;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks the limits of <c>BbRemoteImage</c>.</summary>
[TUnit.Core.Executors.TestExecutor<WpfUiTestExecutor>]
public sealed class BbRemoteImagePropertyTests
{
    /// <summary>A picture is shown exactly when it is within both limits.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task LoadAsync_ShowsOnlyWhatIsWithinTheLimits()
    {
        await Assert.That(await HoldsAsync()).IsTrue();

        static async Task<bool> HoldsAsync()
        {
            const int Side = 4;
            const int Pixels = Side * Side;
            const int Near = 2;
            const int Samples = 12;
            var content = BbRemoteImageTests.Picture(Side);
            using var server = new LoopbackServer(content, content.Length);
            var near = Gen.Int[-Near, Near];
            var limits = Gen.Select(near, near, static (bytes, pixels) => new PictureLimits(bytes, pixels)).Array[Samples].Single();
            foreach (var (overBytes, overPixels) in limits)
            {
                var bytes = content.Length + overBytes;
                var pixels = Pixels + overPixels;
                var image = new Image();
                await BbRemoteImage.LoadAsync(image, server.Address, bytes, pixels, CancellationToken.None);
                if (image.Source is not null != (bytes >= content.Length && pixels >= Pixels))
                {
                    return false;
                }
            }

            return true;
        }
    }

    /// <summary>How far the limits of one download are from the size of the picture.</summary>
    /// <param name="Bytes">The bytes allowed beyond the file.</param>
    /// <param name="Pixels">The pixels allowed beyond the picture.</param>
    private readonly record struct PictureLimits(int Bytes, int Pixels);
}
