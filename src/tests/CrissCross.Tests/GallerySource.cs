// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using System.Text;

namespace CrissCross.Tests;

/// <summary>Reads the source of the gallery and example projects, which double as manual QA documentation.</summary>
internal static class GallerySource
{
    /// <summary>The WPF gallery project name.</summary>
    internal const string WpfGalleryProject = "CrissCross.WPF.UI.Gallery";

    /// <summary>The Avalonia gallery project name.</summary>
    internal const string AvaloniaGalleryProject = "CrissCross.Avalonia.UI.Gallery";

    /// <summary>The Maui example project name.</summary>
    internal const string MauiExampleProject = "CrissCross.Maui.Test";

    /// <summary>The expected missing gallery source file format.</summary>
    private static readonly CompositeFormat MissingGallerySourceFileFormat = CompositeFormat.Parse("Expected gallery source file was not found: {0}");

    /// <summary>The source directory containing the solution file.</summary>
    private static readonly string SourceRoot = LocateSourceRoot();

    /// <summary>Reads a source file, routing known gallery projects through the examples directory.</summary>
    /// <param name="relativeSegments">The path components, starting with the project or file name.</param>
    /// <returns>The full text of the requested source file.</returns>
    /// <exception cref="FileNotFoundException">The source file does not exist at the resolved path.</exception>
    internal static string ReadSource(params string[] relativeSegments)
    {
        var pathSegments = new string[relativeSegments.Length + 1];
        pathSegments[0] = relativeSegments[0] switch
        {
            WpfGalleryProject or AvaloniaGalleryProject or MauiExampleProject => Path.Combine(SourceRoot, "examples"),
            _ => SourceRoot,
        };
        Array.Copy(relativeSegments, 0, pathSegments, 1, relativeSegments.Length);
        var path = Path.Combine(pathSegments);
        if (!File.Exists(path))
        {
            throw new FileNotFoundException(
                string.Format(CultureInfo.InvariantCulture, MissingGallerySourceFileFormat, path),
                path);
        }

        return File.ReadAllText(path);
    }

    /// <summary>Walks up from the test output directory to find the CrissCross solution.</summary>
    /// <returns>The full path of the directory containing the solution.</returns>
    /// <exception cref="DirectoryNotFoundException">No parent directory contains the CrissCross solution file.</exception>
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
