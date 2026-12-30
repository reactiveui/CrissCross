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

/// <summary>Checks where <c>UriLoader</c> reads each kind of address from.</summary>
public sealed partial class UriLoaderPropertyTests
{
    /// <summary>The number of generated cases, each using the disk.</summary>
    private const int Cases = 20;

    /// <summary>The longest generated file.</summary>
    private const int LongestFile = 5000;

    /// <summary>Verifies a file address gives the file's bytes.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task GetStreamFromUriAsync_OfAFile_GivesItsBytes() =>
        Gen.Byte.Array[0, LongestFile].SampleAsync(
            static async content =>
            {
                var path = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
                await Write(path, content);
                try
                {
                    return Holds(await Open(new(path)), content);
                }
                finally
                {
                    File.Delete(path);
                }
            },
            iter: Cases,
            threads: 1);

    /// <summary>Verifies a missing file is reported as missing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetStreamFromUriAsync_OfAMissingFile_Throws() =>
        await Assert.That(static () => Open(new(Path.Combine(Path.GetTempPath(), Path.GetRandomFileName()))))
            .Throws<FileNotFoundException>();

    /// <summary>Verifies every other scheme is refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetStreamFromUriAsync_OfAnotherScheme_IsRefused()
    {
        var addresses = Gen.OneOf(
            Gen.Const("ftp://host/a.gif"),
            Gen.Const("mailto:a@example.com"),
            Gen.Const("data:image/gif;base64,R0lG"),
            Gen.Const("ws://host/a.gif"));
        addresses.Sample(static address =>
        {
            try
            {
                _ = Open(new(address)).IsCompleted;
                return false;
            }
            catch (NotSupportedException)
            {
                return true;
            }
        });
        await Task.CompletedTask;
    }

    /// <summary>Verifies two loads of one address at the same time both get the file.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetStreamFromUriAsync_TwiceAtOnce_GivesBothTheBytes()
    {
        byte[] content = [1, 2, 3, 4];
        using var server = new LoopbackServer(content, content.Length);
        var address = new Uri($"{server.Address}?{Guid.NewGuid():N}");
        var first = Open(address);
        var second = Open(address);

        await Assert.That(Holds(await first, content)).IsTrue();
        await Assert.That(Holds(await second, content)).IsTrue();
    }

    /// <summary>Writes a file.</summary>
    /// <param name="path">The path.</param>
    /// <param name="content">The bytes.</param>
    /// <returns>A task that completes when written.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static Task Write(string path, byte[] content) => File.WriteAllBytesAsync(path, content);

    /// <summary>Gets whether opening an address fails as missing.</summary>
    /// <param name="uri">The address.</param>
    /// <returns>True when it does.</returns>
    private static async Task<bool> Fails(Uri uri)
    {
        try
        {
            await using var stream = await Open(uri);
            return false;
        }
        catch (IOException)
        {
            return true;
        }
    }
}
