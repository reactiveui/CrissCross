// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#else
namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#endif

/// <summary>The checks of <c>UriLoader</c> that need WinUI.</summary>
public sealed partial class UriLoaderPropertyTests
{
    /// <summary>Verifies application and resource addresses read beside the application, and a missing file is refused.</summary>
    /// <param name="root">The start of the address.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("ms-appx:///")]
    [Arguments("ms-resource:///Files/")]
    public async Task GetStreamFromUriAsync_OfTheApplication_ReadsBesideIt(string root)
    {
        var name = $"{Path.GetRandomFileName()}.bin";
        var path = Path.Combine(AppContext.BaseDirectory, name);
        byte[] content = [1, 2, 3];
        await Write(path, content);
        try
        {
            await Assert.That(Holds(await Open(new($"{root}{name}")), content)).IsTrue();
            await Assert.That(await Fails(new($"{root}{Path.GetRandomFileName()}.bin"))).IsTrue();
        }
        finally
        {
            File.Delete(path);
        }
    }
}
