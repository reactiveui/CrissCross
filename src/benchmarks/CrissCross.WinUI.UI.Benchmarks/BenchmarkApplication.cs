// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.WinUI.UI.Markup;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Markup;
using Microsoft.UI.Xaml.XamlTypeInfo;
using ReactiveUI.Builder;

namespace CrissCross.WinUI.UI.Benchmarks;

/// <summary>An application that loads the themes and styles of the library without markup of its own.</summary>
[System.Diagnostics.DebuggerDisplay("BenchmarkApplication")]
internal sealed partial class BenchmarkApplication : Application, IXamlMetadataProvider
{
    /// <summary>Runs after the resources are loaded, with the error when that failed.</summary>
    private readonly Action<Exception?> _launched;

    /// <summary>Describes the controls of WinUI to markup.</summary>
    private readonly XamlControlsXamlMetaDataProvider _controls = new();

    /// <summary>Describes the controls of the library to markup.</summary>
    private IXamlMetadataProvider? _library;

    /// <summary>Initializes a new instance of the <see cref="BenchmarkApplication"/> class.</summary>
    /// <param name="launched">Runs after the resources are loaded, with the error when that failed.</param>
    internal BenchmarkApplication(Action<Exception?> launched)
    {
        _launched = launched;
        _ = RxAppBuilder.CreateReactiveUIBuilder().WithWinUI().BuildApp();
    }

    /// <summary>Gets the type information of the library.</summary>
    private IXamlMetadataProvider Library =>
        _library ??= LibraryTypeInfo.Create() ?? throw new InvalidOperationException("The library has no generated XAML type information.");

    /// <inheritdoc/>
    public IXamlType GetXamlType(Type type) => _controls.GetXamlType(type) ?? Library.GetXamlType(type);

    /// <inheritdoc/>
    public IXamlType GetXamlType(string fullName) => _controls.GetXamlType(fullName) ?? Library.GetXamlType(fullName);

    /// <inheritdoc/>
    public XmlnsDefinition[] GetXmlnsDefinitions() => [];

    /// <inheritdoc/>
    protected override void OnLaunched(LaunchActivatedEventArgs args)
    {
        try
        {
            Resources.MergedDictionaries.Add(new XamlControlsResources());
            Resources.MergedDictionaries.Add(new ThemesDictionary());
            Resources.MergedDictionaries.Add(new ControlsDictionary());
        }
        catch (Exception error)
        {
            _launched(error);
            return;
        }

        _launched(null);
    }
}
