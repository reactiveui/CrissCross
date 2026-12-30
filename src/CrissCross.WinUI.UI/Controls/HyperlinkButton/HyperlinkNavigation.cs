// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Windows.System;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Opens the address of a link button.</summary>
internal static class HyperlinkNavigation
{
    /// <summary>Opens an absolute address. Other text is ignored.</summary>
    /// <param name="address">The address.</param>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    internal static void Open(string address) => Open(address, Launch);

    /// <summary>Hands an absolute address to what opens it.</summary>
    /// <param name="address">The address. Text that is not an absolute address is ignored.</param>
    /// <param name="launch">Opens the address.</param>
    internal static void Open(string address, Action<Uri> launch)
    {
        if (!Uri.TryCreate(address, UriKind.Absolute, out var uri))
        {
            return;
        }

        launch(uri);
    }

    /// <summary>Asks Windows to open an address.</summary>
    /// <param name="uri">The address.</param>
    [ExcludeFromCodeCoverage]
    private static void Launch(Uri uri) => _ = LinkLaunching.OpenAsync(uri, static link => Launcher.LaunchUriAsync(link).AsTask());
}
