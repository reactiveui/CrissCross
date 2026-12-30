// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;

namespace CrissCross.ControlRules;

/// <summary>The folder an application keeps its files in, named by the company and title of its assembly.</summary>
internal static class ApplicationFolder
{
    /// <summary>Adds the company and title to a folder.</summary>
    /// <param name="root">The folder to start from.</param>
    /// <param name="company">The company, or null or empty to leave it out.</param>
    /// <param name="title">The title, or null or empty to leave it out.</param>
    /// <returns>The path.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static string Combine(string root, string? company, string? title) =>
        Path.Combine(root, company ?? string.Empty, title ?? string.Empty);

    /// <summary>Adds the company and title written into the version information of a file to a folder.</summary>
    /// <param name="root">The folder to start from.</param>
    /// <param name="applicationPath">The application's file. A file that does not exist adds nothing.</param>
    /// <returns>The path.</returns>
    internal static string ForFile(string root, string applicationPath)
    {
        if (!File.Exists(applicationPath))
        {
            return root;
        }

        var information = FileVersionInfo.GetVersionInfo(applicationPath);
        return Combine(root, information.CompanyName, information.FileDescription);
    }

    /// <summary>Adds the company and title of the running application to a folder.</summary>
    /// <param name="root">The folder to start from.</param>
    /// <returns>The path.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static string ForCurrentApplication(string root) => ForFile(root, ApplicationFile.Current());
}
