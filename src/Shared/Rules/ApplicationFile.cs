// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if !NETFRAMEWORK
using System;
using System.IO;
using System.Runtime.CompilerServices;

namespace CrissCross.ControlRules;

/// <summary>The file of the running application, which holds its company and title.</summary>
internal static class ApplicationFile
{
    /// <summary>Gets the file of the running application.</summary>
    /// <returns>The path, or an empty text when the application has no file.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static string Current() =>
        Choose(AppContext.BaseDirectory, AppDomain.CurrentDomain.FriendlyName, Environment.ProcessPath);

    /// <summary>Picks the assembly an application starts in, or the file of its process when no assembly is beside it.</summary>
    /// <param name="folder">The folder of the application.</param>
    /// <param name="name">The name of the assembly the application starts in.</param>
    /// <param name="processPath">The file of the process, or null when it has none.</param>
    /// <returns>The path, or an empty text when there is neither.</returns>
    internal static string Choose(string folder, string name, string? processPath)
    {
        // The host that starts the assembly carries no company or title on Linux and macOS. An application published as
        // one file or compiled ahead of time has no assembly beside it, and is the process file itself.
        var assembly = Path.Combine(folder, $"{name}.dll");
        return File.Exists(assembly) ? assembly : processPath ?? string.Empty;
    }
}
#endif
