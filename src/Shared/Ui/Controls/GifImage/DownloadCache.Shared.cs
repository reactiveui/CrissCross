// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Net.Http;
using System.Security.Cryptography;
using System.Threading;

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#elif CRISSCROSS_WINUI
namespace CrissCross.WinUI.UI.Controls;
#elif REACTIVELIST_REACTIVE
using System.Runtime.CompilerServices;

namespace CrissCross.Reactive.WPF.UI.Controls;
#else
using System.Runtime.CompilerServices;

namespace CrissCross.WPF.UI.Controls;
#endif

/// <content>The members that the WPF and WinUI libraries share.</content>
internal static partial class DownloadCache
{
    /// <summary>The length of a cache file name, the hex digits of a SHA256 hash.</summary>
    internal const int FileNameLength = 64;

    /// <summary>The percentage of a finished download.</summary>
    private const int Complete = 100;

    /// <summary>The bytes read at a time.</summary>
    private const int ChunkSize = 81_920;

    /// <summary>
    /// Deletes the oldest cached downloads until the rest fit the limit. Other files are left alone, because the folder
    /// is usually the shared temporary folder.
    /// </summary>
    /// <param name="folder">The cache folder.</param>
    /// <param name="maxBytes">The most bytes the cached downloads may hold together.</param>
    /// <param name="keep">The file name of the download just made, which is never deleted.</param>
    internal static void Trim(string folder, long maxBytes, string keep)
    {
        List<FileInfo> cached = [];
        var total = 0L;
        foreach (var file in new DirectoryInfo(folder).EnumerateFiles())
        {
            if (!IsCacheFileName(file.Name))
            {
                continue;
            }

            cached.Add(file);
            total += file.Length;
        }

        if (total <= maxBytes)
        {
            return;
        }

        cached.Sort(static (first, second) => first.LastWriteTimeUtc.CompareTo(second.LastWriteTimeUtc));
        foreach (var file in cached)
        {
            if (total <= maxBytes)
            {
                return;
            }

            if (!string.Equals(file.Name, keep, StringComparison.Ordinal))
            {
                total -= TryDelete(file);
            }
        }
    }

    /// <summary>Gets the name that a download of an address is cached under.</summary>
    /// <param name="uri">The absolute address.</param>
    /// <returns>The SHA-256 hash of the address as upper case hex digits, without a file extension.</returns>
    internal static string GetFileName(Uri uri)
    {
        var bytes = Encoding.UTF8.GetBytes(uri.AbsoluteUri);
        return Convert.ToHexString(SHA256.HashData(bytes));
    }

    /// <summary>Gives a finished download its cache name, unless another download of the same address was faster.</summary>
    /// <param name="source">The path of the finished download.</param>
    /// <param name="target">The path the download is cached under.</param>
    /// <param name="maxBytes">The largest file the caller accepts.</param>
    internal static void Publish(string source, string target, long maxBytes)
    {
        try
        {
            File.Move(source, target, true);
        }
        catch (Exception exception) when (IsFileAccessFailure(exception))
        {
            // Another load saved this address first and is reading it; its copy serves, if it is within this limit.
            if (!File.Exists(target) || new FileInfo(target).Length > maxBytes)
            {
                throw;
            }
        }
    }

    /// <summary>Gets whether a file name is one this cache writes.</summary>
    /// <param name="name">The file name.</param>
    /// <returns>True for 64 upper case hex digits.</returns>
    internal static bool IsCacheFileName(string name)
    {
        if (name.Length != FileNameLength)
        {
            return false;
        }

        foreach (var character in name)
        {
            if (character is not ((>= '0' and <= '9') or (>= 'A' and <= 'F')))
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>Describes a refused download.</summary>
    /// <param name="maxBytes">The limit.</param>
    /// <returns>The exception.</returns>
    private static InvalidDataException TooLarge(long maxBytes) =>
        new($"The download is larger than the limit of {maxBytes} bytes.");
}
