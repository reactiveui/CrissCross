// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Net;
using System.Net.Http;
using System.Net.Sockets;
#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#endif

/// <summary>Checks which source <see cref="UriLoader"/> reads for each scheme.</summary>
public sealed partial class UriLoaderPropertyTests
{
    /// <summary>A scheme that only looks like a known one is refused.</summary>
    /// <param name="address">The address.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("httpx://example.com/a.gif")]
    [Arguments("httq://example.com/a.gif")]
    [Arguments("fild:///a.gif")]
    [Arguments("ms-appy:///a.gif")]
    [Arguments("ms-resourcf:///a.gif")]
    [Arguments("ms-appdatb:///a.gif")]
    public async Task GetStreamFromUriAsync_OfASimilarScheme_IsRefused(string address) =>
        await Assert.That(async () => await UriLoader.GetStreamFromUriAsync(new(address), null))
            .Throws<NotSupportedException>();

    /// <summary>An https address is downloaded, so a server that does not answer is reported as such.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetStreamFromUriAsync_OfAnHttpsAddressWithoutAServer_FailsToDownload()
    {
        var listener = new TcpListener(IPAddress.Loopback, 0);
        listener.Start();
        var port = ((IPEndPoint)listener.LocalEndpoint).Port;
        listener.Dispose();
        var address = new Uri($"https://127.0.0.1:{port}/{Guid.NewGuid():N}.gif");

        await Assert.That(async () => await UriLoader.GetStreamFromUriAsync(address, null))
            .Throws<HttpRequestException>();
    }

    /// <summary>Application data needs a package, so a process without one reports a failure.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetStreamFromUriAsync_OfApplicationData_WithoutAPackage_Fails() =>
        await Assert.That(static async () => await UriLoader.GetStreamFromUriAsync(new("ms-appdata:///local/missing.gif"), null))
            .ThrowsException();

    /// <summary>A file that the package holds is opened through it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OpenPackagedFileAsync_OfAPackagedFile_GivesItsStream()
    {
        await using var content = new MemoryStream();

        var opened = await UriLoader.OpenPackagedFileAsync(new("ms-appx:///a.gif"), "a.gif", _ => Task.FromResult<Stream>(content));

        await Assert.That(opened).IsSameReferenceAs(content);
    }

    /// <summary>A file that the package lacks is reported as not found, with the reason kept.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OpenPackagedFileAsync_OfAMissingFile_ReportsThePath()
    {
        var reason = new UnauthorizedAccessException("refused");

        var failure = await Assert.That(async () => await UriLoader.OpenPackagedFileAsync(
                new("ms-appx:///a.gif"),
                "folder/a.gif",
                _ => Task.FromException<Stream>(reason)))
            .Throws<FileNotFoundException>();

        await Assert.That(failure!.FileName).IsEqualTo("folder/a.gif");
        await Assert.That(failure.InnerException).IsSameReferenceAs(reason);
    }
}
