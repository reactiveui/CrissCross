// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if NETFRAMEWORK
namespace CrissCross.Plot;

/// <content>The .NET Framework runs on Windows only.</content>
[ExcludeFromCodeCoverage]
public static partial class Platform
{
    /// <summary>Gets the operating system the code runs on.</summary>
    internal static OS CurrentOS => OS.Windows;

    /// <summary>Describes a program given the address as its one argument.</summary>
    /// <param name="program">The program that opens addresses.</param>
    /// <param name="address">The address.</param>
    /// <returns>The process to start.</returns>
    private static ProcessStartInfo Opener(string program, Uri address)
    {
        // An absolute web address holds no spaces or quotes, so it stays one argument.
        ProcessStartInfo startInfo = new(program, address.AbsoluteUri);
        return startInfo;
    }
}
#endif
