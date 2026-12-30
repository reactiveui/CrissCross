// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Net.Http;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls.BBCode;
#else
namespace CrissCross.WinUI.UI.Controls.BBCode;
#endif

/// <summary>Downloads the picture of an image tag within the byte and pixel limits.</summary>
internal static class BbRemoteImage
{
    /// <summary>The HTTP client shared by image tag downloads.</summary>
    private static readonly HttpClient Client = new();

    /// <summary>Downloads a picture and shows it.</summary>
    /// <param name="image">The image that shows the picture. Call this on its thread.</param>
    /// <param name="uri">The HTTP or HTTPS address.</param>
    /// <param name="maximumBytes">The most bytes to download.</param>
    /// <param name="maximumPixels">The most pixels to decode.</param>
    /// <param name="cancellationToken">Stops the download.</param>
    /// <returns>A task that completes when the picture is shown or has failed. It never fails.</returns>
    internal static async Task LoadAsync(Microsoft.UI.Xaml.Controls.Image image, Uri uri, long maximumBytes, long maximumPixels, CancellationToken cancellationToken)
    {
        try
        {
            await using var downloaded = new MemoryStream();
            await DownloadCache.DownloadAsync(Client, uri, downloaded, maximumBytes, null, cancellationToken);
            image.Source = await StillImage.DecodeAsync(downloaded, maximumPixels);
        }
        catch (Exception exception)
        {
            // A picture that cannot be shown keeps its tooltip; it must never take the app down.
            Debug.WriteLine(exception);
        }
    }
}
