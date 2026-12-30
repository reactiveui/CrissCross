// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics;
using System.Runtime.InteropServices;
using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks that only web addresses reach the programs that open them.</summary>
public sealed class PlatformPropertyTests
{
    /// <summary>The most pieces in a hostile text.</summary>
    private const int MaximumPieces = 8;

    /// <summary>Makes text out of the pieces that break command lines, mixed with the pieces of addresses.</summary>
    private static readonly Gen<string> _hostile =
        Gen.OneOf(
            [
                "\"", "'", "&", "|", "^", "%", " ", "\t", "\r", "\n", "-", "--", ";", "<", ">", "$", "`", "\\", "/", ":", "?", "#", "=", "@",
                "http", "https", "HTTP", "file", "ftp", "javascript", "data", "ms-settings", "cmd", "calc.exe", "//", "://", "host.invalid", "a", "1", "\u00E9", // e acute
            ])
        .Array[0, MaximumPieces]
        .Select(string.Concat);

    /// <summary>Makes text that is often nearly a web address.</summary>
    private static readonly Gen<string> _addresses =
        Gen.Select(Gen.OneOf([string.Empty, "http://", "https://", "HTTPS://", "http://host.invalid/", "https://host.invalid/?q=", "-", " https://"]), _hostile, Drawn.Of)
            .Select(static parts => string.Concat(parts.First, parts.Second));

    /// <summary>Checks whatever the text, either it is refused or a well formed web address is all that is started.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Browser_OnlyEverGetsAWebAddress()
    {
        var checks = PropertyCheck.Holds(_addresses, static text => OnlyWebAddresses(text, Platform.OS.Windows)
            && OnlyWebAddresses(text, Platform.OS.Linux) && OnlyWebAddresses(text, Platform.OS.MacOS));

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a well formed web address is accepted and passed on whole, whatever its query holds.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Browser_AcceptsWebAddresses()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.OneOf(["http", "https"]), _hostile, Drawn.Of), static input =>
        {
            var url = $"{input.First}://host.invalid/path?q={Uri.EscapeDataString(input.Second)}";
            var expected = new Uri(url).AbsoluteUri;
            var linux = Platform.CreateBrowserStartInfo(Platform.OS.Linux, url);
            var windows = Platform.CreateBrowserStartInfo(Platform.OS.Windows, url);
            return windows.FileName == expected && linux.FileName == "xdg-open" && linux.ArgumentList.Count == 1 && linux.ArgumentList[0] == expected;
        });

        await Assert.That(checks).IsGreaterThan(0);
        await Assert.That(static () => Platform.CreateBrowserStartInfo(Platform.OS.Linux, null!)).Throws<ArgumentException>();
        await Assert.That(static () => Platform.CreateBrowserStartInfo(Platform.OS.Other, "https://host.invalid/")).Throws<InvalidOperationException>();
    }

    /// <summary>Checks the operating system is the first of those the platform test accepts.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Platform_RecognisesEachSystem()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Bool, Gen.Bool, Gen.Bool, Drawn.Of), static input =>
        {
            var (windows, linux, mac) = input;
            var found = Platform.GetOS(platform => (platform == OSPlatform.Windows && windows) || (platform == OSPlatform.Linux && linux) || (platform == OSPlatform.OSX && mac));
            var expected = Platform.OS.Other;
            if (windows)
            {
                expected = Platform.OS.Windows;
            }
            else if (linux)
            {
                expected = Platform.OS.Linux;
            }
            else if (mac)
            {
                expected = Platform.OS.MacOS;
            }

            return found == expected;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks one text on one system.</summary>
    /// <param name="text">The text.</param>
    /// <param name="os">The system.</param>
    /// <returns>Whether it was refused, or only a web address was started.</returns>
    private static bool OnlyWebAddresses(string text, Platform.OS os)
    {
        ProcessStartInfo info;
        try
        {
            info = Platform.CreateBrowserStartInfo(os, text);
        }
        catch (ArgumentException)
        {
            return true;
        }

        var address = os == Platform.OS.Windows ? info.FileName : Argument(info);
        return address is not null
            && Uri.TryCreate(address, UriKind.Absolute, out var uri)
            && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps)
            && (address.StartsWith("http://", StringComparison.Ordinal) || address.StartsWith("https://", StringComparison.Ordinal))
            && address.AsSpan().IndexOfAny(" \t\r\n\"") < 0
            && Starts(info, os);
    }

    /// <summary>Gets the only argument given to a program.</summary>
    /// <param name="info">The program to start.</param>
    /// <returns>The argument, or null when there is not exactly one.</returns>
    private static string? Argument(ProcessStartInfo info) => info.ArgumentList.Count == 1 && info.Arguments.Length == 0 ? info.ArgumentList[0] : null;

    /// <summary>Checks no command shell is involved.</summary>
    /// <param name="info">The program to start.</param>
    /// <param name="os">The system.</param>
    /// <returns>Whether the program is the expected one.</returns>
    private static bool Starts(ProcessStartInfo info, Platform.OS os) => os switch
    {
        Platform.OS.Windows => info.UseShellExecute && info.Arguments.Length == 0 && info.ArgumentList.Count == 0,
        Platform.OS.Linux => !info.UseShellExecute && info.FileName == "xdg-open",
        _ => !info.UseShellExecute && info.FileName == "open",
    };
}
