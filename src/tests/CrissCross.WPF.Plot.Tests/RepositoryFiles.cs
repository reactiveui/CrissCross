// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.IO;

namespace CrissCross.WPF.Plot.Tests;

/// <summary>Reads files of the repository that the tests run from.</summary>
internal static class RepositoryFiles
{
    /// <summary>Stores the source root.</summary>
    private static readonly string SourceRoot = LocateSourceRoot();

    /// <summary>Reads a repository file.</summary>
    /// <param name="relativeSegments">The path segments below the repository root.</param>
    /// <returns>The file content.</returns>
    /// <exception cref="FileNotFoundException">The file does not exist.</exception>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    internal static string ReadRepositoryFile(params string[] relativeSegments) =>
        Read(Path.GetFullPath(Path.Combine([SourceRoot, "..", .. relativeSegments])));

    /// <summary>Reads a source file.</summary>
    /// <param name="relativeSegments">The path segments below the source root.</param>
    /// <returns>The file content.</returns>
    /// <exception cref="FileNotFoundException">The file does not exist.</exception>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    internal static string ReadSource(params string[] relativeSegments) => Read(Path.Combine([SourceRoot, .. relativeSegments]));

    /// <summary>Reads a file that must exist.</summary>
    /// <param name="path">The file path.</param>
    /// <returns>The file content.</returns>
    /// <exception cref="FileNotFoundException">The file does not exist.</exception>
    private static string Read(string path)
    {
        if (!File.Exists(path))
        {
            throw new FileNotFoundException($"Expected file was not found: {path}", path);
        }

        return File.ReadAllText(path);
    }

    /// <summary>Locates the source root.</summary>
    /// <returns>The source root path.</returns>
    /// <exception cref="DirectoryNotFoundException">The test cannot find its source root above its output directory.</exception>
    private static string LocateSourceRoot()
    {
        var current = new DirectoryInfo(AppContext.BaseDirectory);
        while (current is not null)
        {
            var candidate = Path.Combine(current.FullName, "CrissCross.slnx");
            if (File.Exists(candidate))
            {
                return current.FullName;
            }

            current = current.Parent;
        }

        throw new DirectoryNotFoundException(
            "Unable to locate CrissCross.slnx above the test output directory.");
    }
}
