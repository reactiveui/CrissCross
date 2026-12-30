// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.IO;
using System.Runtime.CompilerServices;
using CsCheck;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI;
using CrissCross.Reactive.WinUI.UI.Controls;
using Microsoft.UI.Xaml;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI;
using CrissCross.WinUI.UI.Controls;
using Microsoft.UI.Xaml;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#elif REACTIVE_SHIM
using System.Windows;
using CrissCross.Reactive.WPF.UI;
using CrissCross.Reactive.WPF.UI.Controls;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using System.Windows;
using CrissCross.WPF.UI;
using CrissCross.WPF.UI.Controls;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>What the parallel and the serial checks of the class both use.</summary>
public sealed partial class UriLoaderPropertyTests
{
    /// <summary>Opens an address under the default limits.</summary>
    /// <param name="uri">The address.</param>
    /// <returns>A task giving the stream.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static Task<Stream> Open(Uri uri) => UriLoader.GetStreamFromUriAsync(uri, null, new());

    /// <summary>Gets whether a stream holds exactly some bytes, and closes it.</summary>
    /// <param name="stream">The stream.</param>
    /// <param name="content">The bytes.</param>
    /// <returns>True when it does.</returns>
    internal static bool Holds(Stream stream, byte[] content)
    {
        using (stream)
        {
            using var read = new MemoryStream();
            stream.CopyTo(read);
            return read.ToArray().AsSpan().SequenceEqual(content);
        }
    }
}
