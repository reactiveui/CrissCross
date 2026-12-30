// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Net.Http;
using System.Threading;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls.BBCode;
#else
namespace CrissCross.WPF.UI.Controls.BBCode;
#endif

/// <summary>Loads a web picture within limits on its bytes and pixels.</summary>
internal static class BbRemoteImage
{
    /// <summary>The HTTP client shared by image tags.</summary>
    private static readonly HttpClient Client = new();

    /// <summary>Downloads a picture and shows it, leaving the image empty when it is refused or unavailable.</summary>
    /// <param name="image">The image to fill. It must be used on the calling thread.</param>
    /// <param name="uri">The HTTP or HTTPS address.</param>
    /// <param name="maxBytes">The most bytes to download.</param>
    /// <param name="maxPixels">The most pixels to decode.</param>
    /// <param name="cancellationToken">Stops the download.</param>
    /// <returns>A task that completes once the picture is shown or given up on.</returns>
    internal static async Task LoadAsync(Image image, Uri uri, long maxBytes, long maxPixels, CancellationToken cancellationToken)
    {
        try
        {
            var downloaded = new MemoryStream();
            try
            {
                await DownloadCache.DownloadAsync(Client, uri, downloaded, maxBytes, null, cancellationToken);
                image.Source = StillImage.Decode(downloaded, maxPixels);
            }
            finally
            {
                await downloaded.DisposeAsync();
            }
        }
        catch (Exception exception)
        {
            // A picture that cannot be shown keeps its tooltip; it must never take the app down.
            Debug.WriteLine(exception);
        }
    }
}
