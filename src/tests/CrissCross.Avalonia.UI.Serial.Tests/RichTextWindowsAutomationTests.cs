// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.Versioning;
using Avalonia.Automation;
using Avalonia.Automation.Peers;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
using CrissCross.Reactive.Avalonia.UI.Controls.Automation.Windows;
#else
using CrissCross.Avalonia.UI.Controls;
using CrissCross.Avalonia.UI.Controls.Automation.Windows;
#endif
using static CrissCross.Avalonia.UI.Tests.WindowsAutomationRegistrationFixtures;
using AvaloniaWindow = Avalonia.Controls.Window;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>RichTextWindowsAutomation</c>.</summary>
public sealed class RichTextWindowsAutomationTests
{
    /// <summary>Checks only a Windows window is accepted, whether or not code can be made while the program runs.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [SupportedOSPlatform("windows")]
    [Test]
    public async Task Platform_MustBeWindowsWithAWindowHandle()
    {
        Gen.Select(Gen.Bool, Gen.OneOf(Gen.Const("HWND"), Gen.String, Gen.Const((string)null!)), Drawn.Of).Sample(
            static (isWindows, handle) =>
            {
                var expected = isWindows && handle == "HWND" ? null : typeof(PlatformNotSupportedException);
                Type? thrown = null;
                try
                {
                    RichTextWindowsAutomation.ThrowIfUnsupported(isWindows, handle);
                }
                catch (NotSupportedException exception)
                {
                    thrown = exception.GetType();
                }

                return thrown == expected;
            },
            threads: 1);

        await Assert.That(static () => RichTextWindowsAutomation.Enable(null!)).Throws<ArgumentNullException>();
    }

    /// <summary>Checks a window holds one registration at a time.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [SupportedOSPlatform("windows")]
    [Test]
    public async Task Window_HoldsOneRegistrationAtATime()
    {
        var window = new AvaloniaWindow();
        var first = RichTextWindowsAutomation.Register(window);

        await Assert.That(() => RichTextWindowsAutomation.Register(window)).Throws<InvalidOperationException>();

        first.Dispose();
        first.Dispose();
        using var second = RichTextWindowsAutomation.Register(window);
        await Assert.That(second).IsNotSameReferenceAs(first);
    }

    /// <summary>Checks closing the window ends the registration.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [SupportedOSPlatform("windows")]
    [Test]
    public async Task ClosingTheWindow_EndsTheRegistration()
    {
        var window = new AvaloniaWindow();
        window.Show();
        using var context = new WindowsAutomationContext(window);
        var node = context.RootNode;
        await Assert.That(context.IsDisposed).IsFalse();

        window.Close();

        await Assert.That(context.IsDisposed).IsTrue();
        await Assert.That(() => node.GetRuntimeId()).Throws<WindowsAutomationException>()
            .And.Member(static x => x.HResult, static x => x.IsEqualTo(ElementUnavailableError));
        await Assert.That(() => context.Node(node.Peer)).Throws<ObjectDisposedException>();
    }

    /// <summary>Checks managed failures reach native clients as their Windows error numbers.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [SupportedOSPlatform("windows")]
    [Test]
    public async Task ManagedFailures_BecomeWindowsErrors()
    {
        var window = new AvaloniaWindow();
        using var context = new WindowsAutomationContext(window);

        await Assert.That(() => context.Invoke(static () => throw new ElementNotEnabledException())).Throws<WindowsAutomationException>()
            .And.Member(static x => x.HResult, static x => x.IsEqualTo(ElementDisabledError));
        await Assert.That(() => context.Invoke(static () => throw new ArgumentException("bad"))).Throws<WindowsAutomationException>()
            .And.Member(static x => x.HResult, static x => x.IsEqualTo(InvalidArgumentError));
    }

    /// <summary>Checks only a request for the root object is answered, and not once a native control has been added.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [SupportedOSPlatform("windows")]
    [Test]
    public async Task RootRequest_IsAnsweredUntilANativeControlAppears()
    {
        var window = new AvaloniaWindow();
        window.Show();
        using var context = new WindowsAutomationContext(window);
        AvaloniaWindow? reported = null;
        RichTextWindowsAutomation.RegistrationUnavailable += OnUnavailable;
        try
        {
            Gen.Select(Gen.OneOf(Gen.Const(GetObjectMessage), Gen.UInt), Gen.OneOf(Gen.Const(RootObjectId), Gen.Int), Drawn.Of).Sample(
                (message, parameter) => WindowsAutomationContext.TryAcceptRootRequest(context, message, parameter)
                    == (message == GetObjectMessage && parameter == RootObjectId),
                threads: 1);

            window.Content = new global::Avalonia.Controls.NativeControlHost();
            window.UpdateLayout();
            var accepted = WindowsAutomationContext.TryAcceptRootRequest(context, GetObjectMessage, RootObjectId);
            global::Avalonia.Threading.Dispatcher.UIThread.RunJobs();

            await Assert.That(accepted).IsFalse();
            await Assert.That(context.IsDisposed).IsTrue();
            await Assert.That(reported).IsSameReferenceAs(window);
            await Assert.That(() => new WindowsAutomationContext(window)).Throws<NotSupportedException>();
        }
        finally
        {
            RichTextWindowsAutomation.RegistrationUnavailable -= OnUnavailable;
            window.Close();
        }

        void OnUnavailable(object? sender, RichTextWindowsAutomationUnavailableEventArgs args) =>
            reported = ReferenceEquals(sender, args.Window) ? args.Window : null;
    }

    /// <summary>Checks a property change reaches native clients only for properties they know.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [SupportedOSPlatform("windows")]
    [Test]
    public async Task PropertyChange_IsAnnouncedForTheNameOfALiveRegion()
    {
        var control = new global::Avalonia.Controls.Button();
        var peer = ControlAutomationPeer.CreatePeerForElement(control);
        var knownName = WindowsAutomationNode.TryGetPropertyChange(AutomationElementIdentifiers.NameProperty, peer, out var name, out var quiet);
        AutomationProperties.SetLiveSetting(control, AutomationLiveSetting.Polite);
        _ = WindowsAutomationNode.TryGetPropertyChange(AutomationElementIdentifiers.NameProperty, peer, out _, out var announced);
        var knownHelp = WindowsAutomationNode.TryGetPropertyChange(AutomationElementIdentifiers.HelpTextProperty, peer, out var help, out var helpAnnounced);
        var strange = (AutomationProperty)System.Runtime.CompilerServices.RuntimeHelpers.GetUninitializedObject(typeof(AutomationProperty));
        var unknown = WindowsAutomationNode.TryGetPropertyChange(strange, peer, out _, out _);

        await Assert.That(knownName).IsTrue();
        await Assert.That(quiet).IsFalse();
        await Assert.That(announced).IsTrue();
        await Assert.That(knownHelp).IsTrue();
        await Assert.That(helpAnnounced).IsFalse();
        await Assert.That(help).IsNotEqualTo(name);
        await Assert.That(unknown).IsFalse();
    }

    /// <summary>Checks two native values are equal only when every part is.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [SupportedOSPlatform("windows")]
    [Test]
    public async Task Variant_IsEqualWhenEveryPartIs()
    {
        var variant = Gen.Select(Gen.UShort[0, 1], Gen.UShort[0, 1], Gen.UShort[0, 1], Gen.UShort[0, 1], Gen.Int[0, 1], Gen.Int[0, 1], static (a, b, c, d, e, f) =>
            Drawn.Of(new Drawn<ushort, ushort, ushort, ushort, int, int>(a, b, c, d, e, f), new WindowsAutomationVariant(a, b, c, d, e, f)));

        Gen.Select(variant, variant, Drawn.Of).Sample(
            static (left, right) =>
            {
                var same = left.First == right.First;
                return left.Second.Equals(right.Second) == same
                    && (left.Second == right.Second) == same
                    && (left.Second != right.Second) != same
                    && left.Second.Equals((object)right.Second) == same
                    && (!same || left.Second.GetHashCode() == right.Second.GetHashCode());
            },
            iter: 1000);

        await Assert.That(default(WindowsAutomationVariant).Equals("variant")).IsFalse();
    }
}
