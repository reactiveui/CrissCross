// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.Versioning;
using Avalonia.Automation;
using Avalonia.Automation.Peers;
using Avalonia.Controls;
using Avalonia.Input;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls.Automation.Windows;
using RichTextBox = CrissCross.Reactive.Avalonia.UI.Controls.RichTextBox;
#else
using CrissCross.Avalonia.UI.Controls.Automation.Windows;
using RichTextBox = CrissCross.Avalonia.UI.Controls.RichTextBox;
#endif
using static CrissCross.Avalonia.UI.Tests.WindowsAutomationAnnouncementFixtures;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>WindowsAutomationContext</c>.</summary>
public sealed partial class WindowsAutomationContextTests
{
    /// <summary>Checks changes to a peer are announced, and the name of a live region is announced twice.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [SupportedOSPlatform("windows")]
    [Test]
    public async Task PeerChanges_AreAnnounced()
    {
        var button = new Button();
        var panel = new StackPanel();
        panel.Children.Add(button);
        var window = new Window { Content = panel };
        List<string> calls = [];
        using var context = new WindowsAutomationContext(window) { Calls = Record(calls) };
        var peer = ControlAutomationPeer.CreatePeerForElement(button);
        var panelPeer = ControlAutomationPeer.CreatePeerForElement(panel);
        _ = context.Node(peer);
        _ = context.Node(panelPeer);
        _ = panelPeer.GetChildren();

        panel.Children.Add(new Button());
        peer.RaisePropertyChangedEvent(AutomationElementIdentifiers.NameProperty, "old", "new");
        AutomationProperties.SetLiveSetting(button, AutomationLiveSetting.Polite);
        calls.Add("live");
        peer.RaisePropertyChangedEvent(AutomationElementIdentifiers.NameProperty, "new", "newer");

        await Assert.That(string.Join(';', calls))
            .IsEqualTo($"children;property {NameProperty} old new;live;property {NameProperty} new newer;event {LiveRegionChanged}");
    }

    /// <summary>Checks a call from another thread runs on the UI thread, and reports the same errors as one made there.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [SupportedOSPlatform("windows")]
    [Test]
    public async Task CallsFromAnotherThread_RunOnTheUiThread()
    {
        var thread = Environment.CurrentManagedThreadId;
        var called = 0;
        var context = new WindowsAutomationContext(new Window());

        var queried = await Task.Run(() => context.Invoke(static () => Environment.CurrentManagedThreadId));
        await Task.Run(() => context.Invoke(() => called = Environment.CurrentManagedThreadId));

        await Assert.That(queried).IsEqualTo(thread);
        await Assert.That(called).IsEqualTo(thread);
        await Assert.That(context.Invoke(static () => Environment.CurrentManagedThreadId)).IsEqualTo(thread);
        await Assert.That(() => Task.Run(() => context.Invoke(static () => throw new ArgumentException("bad")))).Throws<WindowsAutomationException>();
        await Assert.That(() => context.Invoke(static () => throw new TimeoutException())).Throws<TimeoutException>();

        context.Dispose();
        await Assert.That(() => Task.Run(() => context.Invoke(static () => 1))).Throws<WindowsAutomationException>();
    }

    /// <summary>Checks a property native clients do not know is not announced.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [SupportedOSPlatform("windows")]
    [Test]
    public async Task UnknownProperty_IsNotAnnounced()
    {
        var button = new Button();
        var window = new Window { Content = button };
        List<string> calls = [];
        using var context = new WindowsAutomationContext(window) { Calls = Record(calls) };
        var peer = ControlAutomationPeer.CreatePeerForElement(button);
        _ = context.Node(peer);
        var strange = (AutomationProperty)System.Runtime.CompilerServices.RuntimeHelpers.GetUninitializedObject(typeof(AutomationProperty));

        peer.RaisePropertyChangedEvent(strange, "old", "new");

        await Assert.That(calls.Count).IsEqualTo(0);
    }

    /// <summary>Checks the editor announces selection and text changes until the registration ends.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [SupportedOSPlatform("windows")]
    [Test]
    public async Task EditorChanges_AreAnnouncedUntilDisposed()
    {
        var editor = new RichTextBox { Text = "content" };
        var window = new Window { Content = editor };
        List<string> calls = [];
        var context = new WindowsAutomationContext(window) { Calls = Record(calls) };
        _ = context.Node(ControlAutomationPeer.CreatePeerForElement(editor));

        editor.Select(0, 1);
        await Assert.That(calls).Contains($"event {SelectionChanged}");
        editor.Text = "other";
        await Assert.That(calls).Contains($"event {TextChanged}");

        context.Dispose();
        calls.Clear();
        editor.Text = "last";
        editor.Select(0, 1);
        await Assert.That(calls.Count).IsEqualTo(0);
    }

    /// <summary>Checks focus is announced only when a control holds it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [SupportedOSPlatform("windows")]
    [Test]
    public async Task Focus_IsAnnouncedOnlyWhenAControlHoldsIt()
    {
        var button = new Button();
        var window = new Window { Content = button };
        window.Show();
        try
        {
            List<string> calls = [];
            using var context = new WindowsAutomationContext(window) { Calls = Record(calls) };

            window.RaiseEvent(new FocusChangedEventArgs(InputElement.GotFocusEvent));
            await Assert.That(calls.Contains($"event {FocusChanged}")).IsFalse();
            _ = button.Focus();
            await Assert.That(calls).Contains($"event {FocusChanged}");
        }
        finally
        {
            window.Close();
        }
    }

    /// <summary>Checks only a request for the root provider is answered with it, and only the root has a host provider.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [SupportedOSPlatform("windows")]
    [Test]
    public async Task RootProvider_AnswersItsRequestAndHasTheHostProvider()
    {
        var button = new Button();
        var window = new Window { Content = button };
        List<string> calls = [];
        using var context = new WindowsAutomationContext(window) { Calls = Record(calls) };
        var node = context.Node(ControlAutomationPeer.CreatePeerForElement(button));
        var otherHandled = false;
        var rootHandled = false;

        var other = context.OnWindowMessage(0, GetObject, 0, 0, ref otherHandled);
        var root = context.OnWindowMessage(0, GetObject, 0, RootObject, ref rootHandled);
        _ = context.RootNode.GetHostRawElementProvider();
        var childHost = node.GetHostRawElementProvider();

        await Assert.That(other).IsEqualTo((nint)0);
        await Assert.That(otherHandled).IsFalse();
        await Assert.That(root).IsEqualTo(Answer);
        await Assert.That(rootHandled).IsTrue();
        await Assert.That(childHost).IsNull();
        await Assert.That(string.Join(';', calls)).IsEqualTo("answer;host");
    }

    /// <summary>Checks a missing native reference gives no provider, and a present one is wrapped once.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [SupportedOSPlatform("windows")]
    [Test]
    public async Task AsProvider_WrapsOnlyAPresentReference()
    {
        var window = new Window();
        using var context = new WindowsAutomationContext(window);
        List<nint> taken = [];

        var missing = WindowsAutomationNative.AsProvider(0, Take);
        var present = WindowsAutomationNative.AsProvider(Answer, Take);

        await Assert.That(missing).IsNull();
        await Assert.That(present).IsSameReferenceAs(context.RootNode);
        await Assert.That(string.Join(';', taken)).IsEqualTo("7");

        object Take(nint pointer)
        {
            taken.Add(pointer);
            return context.RootNode;
        }
    }

    /// <summary>Checks a range answers with the reserved Windows value for an attribute it lacks or that differs across it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [SupportedOSPlatform("windows")]
    [Test]
    public async Task AttributeValue_IsReservedWhenMissingOrMixed()
    {
        const int FontWeightAttribute = 40_007;
        const int UnknownAttribute = 1;
        var editor = new RichTextBox { Text = "<p><b>bold</b>plain</p>" };
        var window = new Window { Content = editor };
        var missing = new object();
        var mixed = new object();
        var calls = new WindowsAutomationCalls { NotSupportedAttributeValue = () => missing, MixedAttributeValue = () => mixed };
        using var context = new WindowsAutomationContext(window) { Calls = calls };
        var range = new WindowsTextRangeProvider(context.Node(ControlAutomationPeer.CreatePeerForElement(editor)), 0, editor.Document.Length);

        await Assert.That(range.GetAttributeValue(UnknownAttribute)).IsSameReferenceAs(missing);
        await Assert.That(range.GetAttributeValue(FontWeightAttribute)).IsSameReferenceAs(mixed);
    }
}
