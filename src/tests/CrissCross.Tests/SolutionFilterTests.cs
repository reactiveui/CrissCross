// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Text.Json;
using System.Xml;
using static CrissCross.Tests.GallerySource;

namespace CrissCross.Tests;

/// <summary>Checks that the two solution filters CI builds cover the solution between them.</summary>
public sealed class SolutionFilterTests
{
    /// <summary>The filter holding every project except the examples.</summary>
    private const string WithoutExamplesFilter = "CrissCross.WithoutExamples.slnf";

    /// <summary>The filter holding the example projects.</summary>
    private const string ExamplesFilter = "CrissCross.Examples.slnf";

    /// <summary>The folder of the example projects.</summary>
    private const string ExamplesFolder = "examples/";

    /// <summary>The solution's attribute holding a project's path.</summary>
    private const string PathAttribute = "Path";

    /// <summary>A filter's property holding its projects.</summary>
    private const string ProjectsProperty = "projects";

    /// <summary>Verifies that a project added to the solution cannot be left out of CI, or built twice.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task SolutionFilters_HoldEverySolutionProjectExactlyOnce()
    {
        List<string> filtered = [.. ReadFilter(WithoutExamplesFilter), .. ReadFilter(ExamplesFilter)];
        filtered.Sort(StringComparer.Ordinal);
        var solution = ReadSolution();
        solution.Sort(StringComparer.Ordinal);

        await Assert.That(string.Join('\n', filtered)).IsEqualTo(string.Join('\n', solution));
    }

    /// <summary>Verifies that the example projects, and only those, are in the examples filter.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task SolutionFilters_KeepTheExamplesApart()
    {
        var examples = ReadFilter(ExamplesFilter);
        var others = ReadFilter(WithoutExamplesFilter);

        using (Assert.Multiple())
        {
            await Assert.That(examples.TrueForAll(static path => path.StartsWith(ExamplesFolder, StringComparison.Ordinal))).IsTrue();
            await Assert.That(others.Exists(static path => path.StartsWith(ExamplesFolder, StringComparison.Ordinal))).IsFalse();
        }
    }

    /// <summary>Reads the project paths of the solution.</summary>
    /// <returns>The paths, with forward slashes.</returns>
    private static List<string> ReadSolution()
    {
        List<string> projects = [];
        using var text = new StringReader(ReadSource("CrissCross.slnx"));
        using var reader = XmlReader.Create(text);
        while (reader.Read())
        {
            if (reader is { NodeType: XmlNodeType.Element, LocalName: "Project" } && reader.GetAttribute(PathAttribute) is { } path)
            {
                projects.Add(path.Replace('\\', '/'));
            }
        }

        return projects;
    }

    /// <summary>Reads the project paths of a solution filter.</summary>
    /// <param name="filter">The filter's file name.</param>
    /// <returns>The paths, with forward slashes.</returns>
    private static List<string> ReadFilter(string filter)
    {
        using var document = JsonDocument.Parse(ReadSource(filter));
        List<string> projects = [];
        foreach (var project in document.RootElement.GetProperty("solution").GetProperty(ProjectsProperty).EnumerateArray())
        {
            projects.Add(project.GetString()!.Replace('\\', '/'));
        }

        return projects;
    }
}
