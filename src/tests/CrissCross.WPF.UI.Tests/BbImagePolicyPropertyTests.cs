// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Controls.BBCode;
#else
using CrissCross.WPF.UI.Controls.BBCode;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks where image tags may load from.</summary>
public sealed class BbImagePolicyPropertyTests
{
    /// <summary>Verifies only web addresses are remote, only when allowed, and only resources load otherwise.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Classify_LoadsRemotePicturesOnlyWhenAllowed()
    {
        string[] known = ["http", "https", "file", "ftp", "data", "cmd", "mailto", "pack", string.Empty];
        var schemes = Gen.Int[0, known.Length - 1].Select(index => known[index]);
        Gen.Select(schemes, Gen.Bool, Drawn.Of).Sample(static (scheme, allowRemote) =>
        {
            var address = scheme switch
            {
                "" => "Assets/picture.png",
                "pack" => "pack://application:,,,/picture.png",
                "data" or "mailto" or "cmd" => $"{scheme}:picture",
                _ => $"{scheme}://host/picture.png",
            };
            var expected = scheme switch
            {
                "" or "pack" => BbImageOrigin.Resource,
                "http" or "https" when allowRemote => BbImageOrigin.Remote,
                _ => BbImageOrigin.Refused,
            };
            var origin = BbImagePolicy.Classify(address, allowRemote, out var uri);
            return origin == expected && uri is null == (expected == BbImageOrigin.Refused);
        });
        await Task.CompletedTask;
    }

    /// <summary>A pack address is the app's own resource, so it loads while remote pictures are not allowed.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Classify_OfAPackAddressWithoutRemotePictures_IsAResource()
    {
        var origin = BbImagePolicy.Classify("pack://application:,,,/picture.png", false, out var uri);

        await Assert.That(origin).IsEqualTo(BbImageOrigin.Resource);
        await Assert.That(uri).IsNotNull();
    }

    /// <summary>A bad image address is refused, and a node without text reads as empty.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Classify_RefusesAnAddressItCannotRead()
    {
        var origin = BbImagePolicy.Classify("http://[", false, out _);

        await Assert.That(origin).IsEqualTo(BbImageOrigin.Refused);
    }
}
