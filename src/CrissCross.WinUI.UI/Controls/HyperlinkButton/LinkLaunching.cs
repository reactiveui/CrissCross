// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.InteropServices;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Opens a link and reports a failure instead of letting it escape.</summary>
internal static class LinkLaunching
{
    /// <summary>Opens a link with the given launcher.</summary>
    /// <param name="uri">The link.</param>
    /// <param name="launch">Opens the link and tells whether it did.</param>
    /// <returns>True when the link was opened.</returns>
    internal static async Task<bool> OpenAsync(Uri uri, Func<Uri, Task<bool>> launch)
    {
        try
        {
            if (await launch(uri).ConfigureAwait(true))
            {
                return true;
            }

            Trace.TraceError("The link could not be opened.");
        }
        catch (Exception exception) when (exception is COMException or UnauthorizedAccessException or ArgumentException)
        {
            Trace.TraceError(exception.ToString());
        }

        return false;
    }
}
