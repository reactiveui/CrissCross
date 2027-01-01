// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Markup;
using Microsoft.UI.Xaml.XamlTypeInfo;

namespace CrissCross.WinUI.Benchmarks;

/// <summary>An application with the WinUI control styles, which the navigation shell needs.</summary>
/// <param name="launched">Runs once the styles are loaded, with the error when that failed.</param>
[System.Diagnostics.DebuggerDisplay("BenchmarkApplication")]
internal sealed partial class BenchmarkApplication(Action<Exception?> launched) : Application, IXamlMetadataProvider
{
    /// <summary>Describes the WinUI control types to the XAML loader.</summary>
    private readonly XamlControlsXamlMetaDataProvider _metadata = new();

    /// <inheritdoc/>
    public IXamlType GetXamlType(Type type) =>
        type == typeof(NavigationShell) ? Shell() : _metadata.GetXamlType(type);

    /// <inheritdoc/>
    public IXamlType GetXamlType(string fullName) =>
        fullName == typeof(NavigationShell).FullName ? Shell() : _metadata.GetXamlType(fullName);

    /// <inheritdoc/>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public XmlnsDefinition[] GetXmlnsDefinitions() => _metadata.GetXmlnsDefinitions();

    /// <inheritdoc/>
    protected override void OnLaunched(LaunchActivatedEventArgs args)
    {
        try
        {
            Resources.MergedDictionaries.Add(new XamlControlsResources());
        }
        catch (Exception error)
        {
            launched(error);
            return;
        }

        launched(null);
    }

    /// <summary>Describes the navigation shell.</summary>
    /// <returns>The description.</returns>
    private ShellXamlType Shell() => new(typeof(NavigationShell), _metadata.GetXamlType(typeof(NavigationView)));
}
