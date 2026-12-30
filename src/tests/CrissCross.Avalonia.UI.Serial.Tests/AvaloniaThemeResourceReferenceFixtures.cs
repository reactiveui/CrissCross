// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.IO;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Styling;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>The setup the avalonia theme resource reference tests share.</summary>
internal static partial class AvaloniaThemeResourceReferenceFixtures
{
    /// <summary>Provides the Avalonia UI project directory name.</summary>
    internal const string AvaloniaUiProject = "CrissCross.Avalonia.UI";

    /// <summary>Provides the Avalonia UI gallery project directory name.</summary>
    internal const string AvaloniaGalleryProject = "CrissCross.Avalonia.UI.Gallery";

    /// <summary>Provides the markup file search pattern.</summary>
    internal const string MarkupFilePattern = "*.axaml";

    /// <summary>Provides the x namespace used by Avalonia resource dictionaries.</summary>
    internal static readonly XNamespace XamlNamespace = "http://schemas.microsoft.com/winfx/2006/xaml";

    /// <summary>Provides the source root used to locate Avalonia markup files.</summary>
    internal static readonly string SourceRoot = LocateSourceRoot();

    /// <summary>Gets the resource keys that are verified in Avalonia.Themes.Fluent.</summary>
    internal static IReadOnlySet<string> VerifiedFluentResourceKeys => new HashSet<string>(StringComparer.Ordinal) { "SystemAccentColorLight1", "SystemAccentColorLight2" };

    /// <summary>Reads all Avalonia UI and gallery markup files.</summary>
    /// <returns>The discovered markup files.</returns>
    internal static string[] GetMarkupFiles()
    {
        var files = new List<string>();
        foreach (var projectPath in new[] { AvaloniaUiProject, Path.Combine("examples", AvaloniaGalleryProject) })
        {
            files.AddRange(Directory.GetFiles(
                Path.Combine(SourceRoot, projectPath),
                MarkupFilePattern,
                SearchOption.AllDirectories));
        }

        files.Sort(StringComparer.Ordinal);
        return files.ToArray();
    }

    /// <summary>Reads every keyed project resource from the markup files.</summary>
    /// <param name="markupFiles">The markup files to inspect.</param>
    /// <returns>The defined resource keys.</returns>
    internal static HashSet<string> ReadDefinedResourceKeys(IEnumerable<string> markupFiles)
    {
        var keys = new HashSet<string>(StringComparer.Ordinal);
        foreach (var markupFile in markupFiles)
        {
            foreach (var element in XDocument.Load(markupFile).Descendants())
            {
                AddAttributeValue(keys, element.Attribute(XamlNamespace + "Key"));
                AddAttributeValue(keys, element.Attribute("Key"));
            }
        }

        return keys;
    }

    /// <summary>Gets resource references that are not resolved by project or verified Fluent resource keys.</summary>
    /// <param name="markupFiles">The markup files to inspect.</param>
    /// <param name="definedKeys">The project-defined resource keys.</param>
    /// <returns>The unresolved references formatted for assertion output.</returns>
    internal static string[] GetUnresolvedResourceReferences(IEnumerable<string> markupFiles, HashSet<string> definedKeys)
    {
        var unresolvedReferences = new List<string>();
        foreach (var markupFile in markupFiles)
        {
            var text = File.ReadAllText(markupFile);
            var matches = ResourceReferenceExpression().Matches(text);
            for (var matchIndex = 0; matchIndex < matches.Count; matchIndex++)
            {
                var match = matches[matchIndex];
                var key = match.Groups[1].Value;
                if (definedKeys.Contains(key) || VerifiedFluentResourceKeys.Contains(key) || IsNativeControlTheme(key))
                {
                    continue;
                }

                unresolvedReferences.Add($"{Path.GetRelativePath(SourceRoot, markupFile)}:{GetLineNumber(text, match.Index)} uses undefined resource '{key}'.");
            }
        }

        unresolvedReferences.Sort(StringComparer.Ordinal);
        return unresolvedReferences.ToArray();
    }

    /// <summary>Resolves a typed native control-theme key against the running application's resources.</summary>
    /// <param name="key">The complete resource key expression.</param>
    /// <returns>Whether the referenced native theme exists.</returns>
    internal static bool IsNativeControlTheme(string key)
    {
        // The native controls the themes build on. A new one is added here.
        var type = key switch
        {
            "{x:Type AutoCompleteBox}" => typeof(AutoCompleteBox),
            "{x:Type ContextMenu}" => typeof(ContextMenu),
            "{x:Type DatePicker}" => typeof(DatePicker),
            "{x:Type DropDownButton}" => typeof(DropDownButton),
            "{x:Type Expander}" => typeof(Expander),
            "{x:Type ItemsControl}" => typeof(ItemsControl),
            "{x:Type ListBox}" => typeof(ListBox),
            "{x:Type Menu}" => typeof(Menu),
            "{x:Type MenuItem}" => typeof(MenuItem),
            "{x:Type primitives:ScrollBar}" => typeof(global::Avalonia.Controls.Primitives.ScrollBar),
            "{x:Type ScrollViewer}" => typeof(ScrollViewer),
            "{x:Type Separator}" => typeof(Separator),
            "{x:Type SplitButton}" => typeof(SplitButton),
            "{x:Type TabControl}" => typeof(TabControl),
            "{x:Type TreeView}" => typeof(TreeView),
            "{x:Type Window}" => typeof(Window),
            _ => null,
        };
        return type is not null
            && Application.Current!.TryGetResource(type, ThemeVariant.Default, out var resource)
            && resource is ControlTheme theme
            && theme.TargetType == type;
    }

    /// <summary>Adds an attribute value to a resource key set.</summary>
    /// <param name="keys">The key set.</param>
    /// <param name="attribute">The attribute to read.</param>
    internal static void AddAttributeValue(HashSet<string> keys, XAttribute? attribute)
    {
        if (string.IsNullOrWhiteSpace(attribute?.Value))
        {
            return;
        }

        _ = keys.Add(attribute.Value);
    }

    /// <summary>Gets the one-based line number for a character index.</summary>
    /// <param name="text">The complete file text.</param>
    /// <param name="index">The character index.</param>
    /// <returns>The one-based line number.</returns>
    internal static int GetLineNumber(string text, int index)
    {
        var line = 1;
        for (var i = 0; i < index; i++)
        {
            if (text[i] == '\n')
            {
                line++;
            }
        }

        return line;
    }

    /// <summary>Locates the source root while supporting MTP's test working directory.</summary>
    /// <returns>The source root path.</returns>
    /// <exception cref="DirectoryNotFoundException">The test cannot find its source root above its output directory.</exception>
    internal static string LocateSourceRoot()
    {
        var current = new DirectoryInfo(AppContext.BaseDirectory);
        while (current is not null)
        {
            if (File.Exists(Path.Combine(current.FullName, "CrissCross.slnx")))
            {
                return current.FullName;
            }

            current = current.Parent;
        }

        throw new DirectoryNotFoundException("Unable to locate CrissCross.slnx above the test output directory.");
    }

    /// <summary>Gets the resource reference parser.</summary>
    /// <returns>The resource reference parser.</returns>
    [GeneratedRegex(@"\{(?:DynamicResource|StaticResource)\s+(\{x:Type\s+[^\}]+\}|[^\},\s]+)", RegexOptions.CultureInvariant)]
    internal static partial Regex ResourceReferenceExpression();
}
