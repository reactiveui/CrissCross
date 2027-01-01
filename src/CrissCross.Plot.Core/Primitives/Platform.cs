// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot;

/// <summary>Provides platform-specific helpers for launching files and web browsers.</summary>
public static partial class Platform
{
    /// <summary>Identifies the operating systems supported by this helper.</summary>
    internal enum OS
    {
        /// <summary>Microsoft Windows operating system.</summary>
        Windows = 0,

        /// <summary>Linux operating system.</summary>
        Linux = 1,

        /// <summary>Apple macOS operating system.</summary>
        MacOS = 2,

        /// <summary>An operating system not explicitly supported by this helper.</summary>
        Other = 3,
    }

    /// <summary>Opens a web address in the web browser.</summary>
    /// <param name="url">An absolute http or https address.</param>
    /// <exception cref="ArgumentException">The text is not an absolute http or https address.</exception>
    /// <exception cref="InvalidOperationException">The operating system has no known way to open a web address.</exception>
    [ExcludeFromCodeCoverage]
    public static void LaunchWebBrowser(string url) => _ = Process.Start(CreateBrowserStartInfo(CurrentOS, url));

    /// <summary>Launches the specified file using the operating system's default application.</summary>
    /// <param name="filePath">The path to the file to launch.</param>
    [ExcludeFromCodeCoverage]
    public static void LaunchFile(string filePath) => _ = Process.Start(CreateFileStartInfo(filePath));

    /// <summary>Describes the process that opens a file in its default application.</summary>
    /// <param name="filePath">The path to the file.</param>
    /// <returns>The process to start, with the full path of the file.</returns>
    internal static ProcessStartInfo CreateFileStartInfo(string filePath) => new(Path.GetFullPath(filePath)) { UseShellExecute = true };

    /// <summary>Describes the process that opens a web address in the web browser.</summary>
    /// <param name="os">The operating system.</param>
    /// <param name="url">An absolute http or https address.</param>
    /// <returns>The process to start. No command shell reads the address.</returns>
    /// <exception cref="ArgumentException">The text is not an absolute http or https address.</exception>
    /// <exception cref="InvalidOperationException">The operating system has no known way to open a web address.</exception>
    internal static ProcessStartInfo CreateBrowserStartInfo(OS os, string url)
    {
        // Anything else could name a program, a file or another application's own scheme, which the system would run.
        if (!Uri.TryCreate(url, UriKind.Absolute, out var address) || (address.Scheme != Uri.UriSchemeHttp && address.Scheme != Uri.UriSchemeHttps))
        {
            throw new ArgumentException("Only an absolute http or https address can be opened.", nameof(url));
        }

        return os switch
        {
            // The shell picks the program by the scheme, which the check above limits to web addresses.
            OS.Windows => new(address.AbsoluteUri) { UseShellExecute = true },
            OS.Linux => Opener("xdg-open", address),
            OS.MacOS => Opener("open", address),
            _ => throw new InvalidOperationException("Cannot launch a web browser on this OS"),
        };
    }
}
