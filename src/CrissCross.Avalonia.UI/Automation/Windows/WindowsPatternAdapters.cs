// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.Versioning;
using Avalonia.Automation.Provider;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls.Automation.Windows;
#else
namespace CrissCross.Avalonia.UI.Controls.Automation.Windows;
#endif

/// <summary>Adapts public Avalonia patterns to native UI Automation.</summary>
[SupportedOSPlatform("windows")]
internal static partial class WindowsPatternAdapters
{
    /// <summary>The native Invoke pattern identifier.</summary>
    private const int InvokePatternId = 10_000;

    /// <summary>The native Selection pattern identifier.</summary>
    private const int SelectionPatternId = 10_001;

    /// <summary>The native Value pattern identifier.</summary>
    private const int ValuePatternId = 10_002;

    /// <summary>The native RangeValue pattern identifier.</summary>
    private const int RangeValuePatternId = 10_003;

    /// <summary>The native Scroll pattern identifier.</summary>
    private const int ScrollPatternId = 10_004;

    /// <summary>The native ExpandCollapse pattern identifier.</summary>
    private const int ExpandCollapsePatternId = 10_005;

    /// <summary>The native SelectionItem pattern identifier.</summary>
    private const int SelectionItemPatternId = 10_010;

    /// <summary>The native Toggle pattern identifier.</summary>
    private const int TogglePatternId = 10_015;

    /// <summary>The adapters of each node, kept only while the node lives. Used on the UI thread.</summary>
    private static readonly ConditionalWeakTable<WindowsAutomationNode, Dictionary<int, WindowsCachedPattern>> Adapters = [];

    /// <summary>Gets the supported native pattern for an automation node.</summary>
    /// <param name="node">The node argument.</param>
    /// <param name="patternId">The patternId argument.</param>
    /// <returns>The native pattern result.</returns>
    internal static object? GetProvider(WindowsAutomationNode node, int patternId) => patternId switch
    {
        InvokePatternId => Adapt(node, patternId, node.Peer.GetProvider<IInvokeProvider>(), static (n, p) => new InvokeAdapter(n, p)),
        SelectionPatternId => Adapt(node, patternId, node.Peer.GetProvider<ISelectionProvider>(), static (n, p) => new SelectionAdapter(n, p)),
        ValuePatternId => Adapt(node, patternId, node.Peer.GetProvider<IValueProvider>(), static (n, p) => new ValueAdapter(n, p)),
        RangeValuePatternId => Adapt(node, patternId, node.Peer.GetProvider<IRangeValueProvider>(), static (n, p) => new RangeValueAdapter(n, p)),
        ScrollPatternId => Adapt(node, patternId, node.Peer.GetProvider<IScrollProvider>(), static (n, p) => new ScrollAdapter(n, p)),
        ExpandCollapsePatternId => Adapt(node, patternId, node.Peer.GetProvider<IExpandCollapseProvider>(), static (n, p) => new ExpandCollapseAdapter(n, p)),
        SelectionItemPatternId => Adapt(node, patternId, node.Peer.GetProvider<ISelectionItemProvider>(), static (n, p) => new SelectionItemAdapter(n, p)),
        TogglePatternId => Adapt(node, patternId, node.Peer.GetProvider<IToggleProvider>(), static (n, p) => new ToggleAdapter(n, p)),
        _ => GetDocumentProvider(node, patternId),
    };

    /// <summary>Gets the one adapter of a node's pattern, so that native code sees the same object each time.</summary>
    /// <typeparam name="TSource">What the adapter forwards to.</typeparam>
    /// <param name="node">The node.</param>
    /// <param name="patternId">The pattern.</param>
    /// <param name="source">What the adapter forwards to, or <see langword="null"/> when the node has no such pattern.</param>
    /// <param name="create">Makes the adapter.</param>
    /// <returns>The adapter, or <see langword="null"/> when there is no source.</returns>
    internal static object? Adapt<TSource>(WindowsAutomationNode node, int patternId, TSource? source, Func<WindowsAutomationNode, TSource, object> create)
        where TSource : class
    {
        if (source is null)
        {
            return null;
        }

        var adapters = Adapters.GetValue(node, static _ => []);
        if (adapters.TryGetValue(patternId, out var cached) && ReferenceEquals(cached.Source, source))
        {
            return cached.Adapter;
        }

        var adapter = create(node, source);
        adapters[patternId] = new(source, adapter);
        return adapter;
    }

    /// <summary>Maps selected Avalonia peers to their stable native nodes.</summary>
    /// <param name="node">The node argument.</param>
    /// <param name="provider">The provider argument.</param>
    /// <returns>The native pattern result.</returns>
    private static IWindowsRawElementProviderSimple[] MapSelection(WindowsAutomationNode node, ISelectionProvider provider)
    {
        var selection = provider.GetSelection();
        var result = new IWindowsRawElementProviderSimple[selection.Count];
        for (var i = 0; i < result.Length; i++)
        {
            result[i] = node.Context.Node(selection[i]);
        }

        return result;
    }
}
