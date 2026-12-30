// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;

using System.Runtime.CompilerServices;
using System.Runtime.Versioning;
using System.Threading.Tasks;
using Avalonia.Automation.Peers;
using Avalonia.Automation.Provider;
using BenchmarkDotNet.Attributes;
using CrissCross.Avalonia.UI.Controls;
using CrissCross.Avalonia.UI.Controls.Automation.Windows;
using Window = Avalonia.Controls.Window;

namespace CrissCross.Avalonia.UI.Benchmarks;

/// <summary>Measures the value pattern of the rich text peer and walking its text ranges. Nothing is told to Windows.</summary>
[MemoryDiagnoser]
[System.Diagnostics.DebuggerDisplay("AutomationStateBenchmark")]
[SupportedOSPlatform("windows")]
public class AutomationStateBenchmark : IDisposable
{
    /// <summary>The width and height of the window.</summary>
    private const int Side = 600;

    /// <summary>The number of paragraphs.</summary>
    private const int Paragraphs = 100;

    /// <summary>The number of words a range walks.</summary>
    private const int Words = 100;

    /// <summary>The value pattern.</summary>
    private IValueProvider _value = null!;

    /// <summary>The text pattern.</summary>
    private WindowsTextProvider _text = null!;

    /// <summary>Whether the next call sets the other value.</summary>
    private bool _odd;

    /// <summary>The registration with automation.</summary>
    private WindowsAutomationContext _context = null!;

    /// <summary>Shows the editor and builds its providers.</summary>
    /// <returns>A task that completes when everything is ready.</returns>
    [GlobalSetup]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task SetupAsync() => HeadlessUi.RunAsync(() =>
    {
        var editor = new RichTextBox { Text = string.Concat(System.Linq.Enumerable.Repeat("<p>Pumps, valves and alarms on the plant floor.</p>", Paragraphs)), EditMode = RichTextEditMode.Edit };
        var window = new Window { Content = editor, Width = Side, Height = Side };
        window.Show();
        _context = new(window)
        {
            Calls = new()
            {
                RaiseEvent = static (_, _) => { },
                RaisePropertyChanged = static (_, _, _, _) => { },
                RaiseChildrenChanged = static _ => { },
                HostProvider = static _ => null,
                MixedAttributeValue = static () => "mixed",
                NotSupportedAttributeValue = static () => "none",
            },
        };
        var peer = ControlAutomationPeer.CreatePeerForElement(editor);
        _value = (IValueProvider)peer;
        _text = new(_context.Node(peer));
    });

    /// <summary>Releases the registration.</summary>
    /// <returns>A task that completes when it is released.</returns>
    [GlobalCleanup]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task CleanupAsync() => HeadlessUi.RunAsync(Dispose);

    /// <inheritdoc/>
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    /// <summary>Sets the value through the peer.</summary>
    /// <returns>A task for the work.</returns>
    [Benchmark]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task SetValueAsync() => HeadlessUi.RunAsync(() =>
    {
        _odd = !_odd;
        _value.SetValue(_odd ? "Pumps running." : "Valves closed.");
        _value.SetValue(_odd ? "Alarms clear." : "Floor empty.");
    });

    /// <summary>Walks the document a word at a time.</summary>
    /// <returns>A task for the work.</returns>
    [Benchmark]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task WalkRangeAsync() => HeadlessUi.RunAsync(() =>
    {
        var range = _text.GetDocumentRange();
        range.ExpandToEnclosingUnit(WindowsTextUnit.Word);
        for (var word = 0; word < Words && range.Move(WindowsTextUnit.Word, 1) != 0; word++)
        {
            _ = range.GetText(-1);
        }
    });

    /// <summary>Releases the registration.</summary>
    /// <param name="disposing"><see langword="true"/> when called from <see cref="Dispose()"/>.</param>
    protected virtual void Dispose(bool disposing)
    {
        if (!disposing)
        {
            return;
        }

        _context?.Dispose();
    }
}
