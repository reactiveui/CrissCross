// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if !NETFRAMEWORK
namespace CrissCross.Plot;

/// <content>Asks the runtime which system it runs on.</content>
public static partial class Platform
{
    /// <summary>Gets the operating system the code runs on.</summary>
    internal static OS CurrentOS => GetOS(System.Runtime.InteropServices.RuntimeInformation.IsOSPlatform);

    /// <summary>Detects the operating system.</summary>
    /// <param name="isPlatform">Tells whether the code runs on a platform.</param>
    /// <returns>The detected operating system.</returns>
    internal static OS GetOS(Func<System.Runtime.InteropServices.OSPlatform, bool> isPlatform)
    {
        if (isPlatform(System.Runtime.InteropServices.OSPlatform.Windows))
        {
            return OS.Windows;
        }

        if (isPlatform(System.Runtime.InteropServices.OSPlatform.Linux))
        {
            return OS.Linux;
        }

        return isPlatform(System.Runtime.InteropServices.OSPlatform.OSX) ? OS.MacOS : OS.Other;
    }

    /// <summary>Describes a program given the address as its one argument.</summary>
    /// <param name="program">The program that opens addresses.</param>
    /// <param name="address">The address.</param>
    /// <returns>The process to start.</returns>
    private static ProcessStartInfo Opener(string program, Uri address)
    {
        ProcessStartInfo startInfo = new(program);
        startInfo.ArgumentList.Add(address.AbsoluteUri);
        return startInfo;
    }
}
#endif
