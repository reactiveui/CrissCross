// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using Avalonia.Automation.Peers;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
using CrissCross.Reactive.Avalonia.UI.Controls.Automation.Windows;
#else
using CrissCross.Avalonia.UI.Controls;
using CrissCross.Avalonia.UI.Controls.Automation.Windows;
#endif
using static CrissCross.Avalonia.UI.Tests.WindowsComInterfaceFixtures;
using Button = Avalonia.Controls.Button;
using Window = Avalonia.Controls.Window;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>WindowsAutomationContext</c>.</summary>
public sealed partial class WindowsAutomationContextTests
{
    /// <summary>Checks a node answers through its vtable as it does directly, as one object with all its interfaces.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [SupportedOSPlatform("windows")]
    [Test]
    [Cultures]
    public async Task Node_AnswersThroughItsVtables()
    {
        using var arrays = new FakeSafeArrays();
        var window = new Window { Content = new Button { Content = "press" } };
        window.Show();
        window.UpdateLayout();
        using var context = SilentAutomationCalls.Context(window);
        var root = context.RootNode;
        var simple = NativeProxy.Of<INativeRawElementProviderSimple>(root);
        var fragment = (INativeRawElementProviderFragment)simple;
        var fragmentRoot = (INativeRawElementProviderFragmentRoot)simple;

        await Assert.That(simple.GetProviderOptions()).IsEqualTo(root.GetProviderOptions());
        foreach (var property in (int[])[NameProperty, ControlTypeProperty, EnabledProperty])
        {
            await Assert.That(simple.GetPropertyValue(property)).IsEqualTo(root.GetPropertyValue(property));
        }

        await Assert.That(fragment.GetRuntimeId()).IsEquivalentTo(root.GetRuntimeId());
        await Assert.That(fragment.GetBoundingRectangle()).IsEqualTo(root.GetBoundingRectangle());
        await Assert.That(fragment.GetFragmentRoot()).IsSameReferenceAs((object)root);
        await Assert.That(fragment.Navigate(WindowsNavigateDirection.FirstChild))
            .IsSameReferenceAs((object?)root.Navigate(WindowsNavigateDirection.FirstChild));
        await Assert.That(fragment.GetEmbeddedFragmentRoots()).IsEmpty();
        fragment.SetFocus();
        await Assert.That(fragmentRoot.GetFocus()).IsSameReferenceAs((object?)root.GetFocus());
        await Assert.That(fragmentRoot.ElementProviderFromPoint(1, 1)).IsSameReferenceAs((object?)root.ElementProviderFromPoint(1, 1));
        await Assert.That(simple.GetHostRawElementProvider() is null).IsTrue();

        for (var i = 0; i < Repeats; i++)
        {
            _ = fragment.GetRuntimeId();
            _ = simple.GetPropertyValue(NameProperty);
        }

        await Assert.That(arrays.Live).IsEqualTo(0);
        await Assert.That(arrays.Locks).IsEqualTo(0);
        window.Close();
    }

    /// <summary>Checks native code is given the same object each time, and null for a pattern a node lacks.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [SupportedOSPlatform("windows")]
    [Test]
    public async Task Patterns_AreOneObjectEach()
    {
        var window = new Window { Content = new Button() };
        window.Show();
        window.UpdateLayout();
        using var context = SilentAutomationCalls.Context(window);
        var node = context.Node(ControlAutomationPeer.CreatePeerForElement((Button)window.Content!));
        var first = WindowsVariant.Reference((INativeRawElementProviderSimple)node);
        var second = WindowsVariant.Reference((INativeRawElementProviderSimple)node);
        _ = Marshal.Release(first);
        _ = Marshal.Release(second);

        await Assert.That(second).IsEqualTo(first);
        await Assert.That(node.GetPatternProvider(InvokePatternId)).IsSameReferenceAs(node.GetPatternProvider(InvokePatternId)!);
        var simple = NativeProxy.Of<INativeRawElementProviderSimple>(node);
        await Assert.That(simple.GetPatternProvider(InvokePatternId)).IsSameReferenceAs(node.GetPatternProvider(InvokePatternId)!);
        await Assert.That(simple.GetPatternProvider(TogglePatternId) is null).IsTrue();
        window.Close();
    }

    /// <summary>Checks an editor's text pattern and its ranges through their vtables.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [SupportedOSPlatform("windows")]
    [Test]
    public async Task TextRanges_AnswerThroughTheirVtables()
    {
        using var arrays = new FakeSafeArrays();
        await Assert.That(Disagreements("bb", arrays)).IsEqualTo(string.Empty);
        await Assert.That(Disagreements("a bb a", arrays)).IsEqualTo(string.Empty);

        Gen.OneOf(Gen.Const("a"), Gen.Const("bb"), Gen.Const("Ab")).Array[1, Words].Sample(
            words => Disagreements(string.Join(' ', words), arrays).Length == 0,
            iter: Texts,
            threads: 1);
    }

    /// <summary>Checks an exception in a provider reaches native code as its error number.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [SupportedOSPlatform("windows")]
    [Test]
    [Cultures]
    public async Task Exceptions_ReachNativeCodeAsErrorNumbers()
    {
        using var arrays = new FakeSafeArrays();
        var window = new Window { Content = new RichTextBox { Text = "words" } };
        window.Show();
        window.UpdateLayout();
        var context = SilentAutomationCalls.Context(window);
        var node = context.Node(new RichTextBoxAutomationPeer((RichTextBox)window.Content!));
        var range = ((IWindowsTextProvider)node.GetPatternProvider(TextPatternId)!).GetDocumentRange();
        var proxy = NativeProxy.Of<INativeRawElementProviderFragment>(node);
        var other = NativeProxy.Of<INativeRawElementProviderSimple>(node);

        await Assert.That(Error(() => NativeProxy.Of<INativeTextRangeProvider>(range).Compare((INativeTextRangeProvider)range)))
            .IsEqualTo(0);
        context.Dispose();
        var expected = Error(() => node.GetRuntimeId());

        await Assert.That(expected).IsNotEqualTo(0);
        await Assert.That(Error(() => proxy.GetRuntimeId())).IsEqualTo(expected);
        await Assert.That(Error(() => other.GetPropertyValue(NameProperty))).IsEqualTo(Error(() => node.GetPropertyValue(NameProperty)));
        window.Close();
    }

    /// <summary>Checks a provider of Windows is handed back to Windows as the object it gave.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [SupportedOSPlatform("windows")]
    [Test]
    [Cultures]
    public async Task HostProvider_GoesBackToWindowsAsItself()
    {
        using var arrays = new FakeSafeArrays();
        var window = new Window { Content = new Button() };
        window.Show();
        using var context = SilentAutomationCalls.Context(window);
        var foreign = NativeProxy.Of<INativeRawElementProviderSimple>(context.RootNode);
        var host = WindowsNativeProvider.Public<IWindowsRawElementProviderSimple>(foreign);

        await Assert.That(WindowsNativeProvider.Native<INativeRawElementProviderSimple>(host)).IsSameReferenceAs(foreign);
        await Assert.That(host.GetProviderOptions()).IsEqualTo(context.RootNode.GetProviderOptions());
        await Assert.That(host.GetPropertyValue(ControlTypeProperty)).IsEqualTo(context.RootNode.GetPropertyValue(ControlTypeProperty));
        await Assert.That(host.GetPatternProvider(TogglePatternId) is null).IsTrue();
        await Assert.That(host.GetHostRawElementProvider() is null).IsTrue();
        await Assert.That(static () => WindowsNativeProvider.Public<IWindowsTextRangeProvider>(new())).Throws<ArgumentException>();

        var direct = WindowsVariant.Reference<object>(foreign);
        var variant = WindowsVariant.From(host, arrays.Calls);
        await Assert.That(variant.Data).IsEqualTo(direct);
        WindowsVariant.Free(in variant, arrays.Calls);
        _ = Marshal.Release(direct);
        window.Close();
    }

    /// <summary>Checks providers and ranges cross as COM objects, alone, in arrays, and as the hosts of other providers.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [SupportedOSPlatform("windows")]
    [Test]
    public async Task Providers_CrossAsComObjects()
    {
        using var arrays = new FakeSafeArrays();
        var window = new Window { Content = new RichTextBox { Text = "words" } };
        window.Show();
        window.UpdateLayout();
        IWindowsRawElementProviderSimple? host = null;
        using var context = SilentAutomationCalls.Context(window, static () => SilentAutomationCalls.NotSupported, _ => host);
        var node = context.Node(new RichTextBoxAutomationPeer((RichTextBox)window.Content!));
        host = node;
        var range = ((IWindowsTextProvider)node.GetPatternProvider(TextPatternId)!).GetDocumentRange();

        var variant = WindowsVariant.From(new IWindowsRawElementProviderSimple[] { node }, arrays.Calls);
        var read = (object[])WindowsVariant.ToObject(in variant, arrays.Calls)!;
        WindowsVariant.Free(in variant, arrays.Calls);
        await Assert.That(read.Length).IsEqualTo(1);
        await Assert.That(read[0]).IsSameReferenceAs((object)node);

        variant = WindowsVariant.From(range, arrays.Calls);
        await Assert.That(WindowsVariant.ToObject(in variant, arrays.Calls)).IsSameReferenceAs((object)range);
        WindowsVariant.Free(in variant, arrays.Calls);

        var windowHost = WindowsNativeProvider.Public<IWindowsRawElementProviderSimple>(
            NativeProxy.Of<INativeRawElementProviderSimple>(context.RootNode));
        await Assert.That(windowHost.GetHostRawElementProvider()).IsSameReferenceAs((object)node);
        await Assert.That(WindowsAutomationNative.TakeUnknown(WindowsAutomationNative.SimplePointer(node))).IsSameReferenceAs((object)node);
        await Assert.That(WindowsSafeArrayCalls.Native).IsEqualTo(WindowsSafeArrayCalls.Native);
        await Assert.That(WindowsSafeArrayCalls.Native).IsNotEqualTo(WindowsSafeArrayCalls.Unavailable);
        await Assert.That(arrays.Live).IsEqualTo(0);
        window.Close();
    }
}
