// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.InteropServices;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls.Automation.Windows;
#else
using CrissCross.Avalonia.UI.Controls.Automation.Windows;
#endif
using static CrissCross.Avalonia.UI.Tests.WindowsAutomationAbiFixtures;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>WindowsAutomationContext</c>.</summary>
public sealed class WindowsAutomationContextTests
{
    /// <summary>
    /// Verifies each interface handed to Windows against the Windows SDK: its identifier, and its methods in vtable order with their number
    /// of arguments, not counting the returned value. The names are those of Microsoft.Windows.SDK.Win32Metadata 71.0.60-preview.
    /// </summary>
    /// <param name="name">The interface.</param>
    /// <param name="guid">The identifier of the SDK.</param>
    /// <param name="methods">The methods of the SDK, in order.</param>
    /// <returns>The asynchronous assertion task.</returns>
    [Test]
    [Arguments(
        nameof(INativeRawElementProviderSimple),
        "d6dd68d1-86fd-4332-8666-9abedea2d24c",
        "get_ProviderOptions/0 GetPatternProvider/1 GetPropertyValue/1 get_HostRawElementProvider/0")]
    [Arguments(
        nameof(INativeRawElementProviderFragment),
        "f7063da8-8359-439c-9297-bbc5299a7d87",
        "Navigate/1 GetRuntimeId/0 get_BoundingRectangle/0 GetEmbeddedFragmentRoots/0 SetFocus/0 get_FragmentRoot/0")]
    [Arguments(nameof(INativeRawElementProviderFragmentRoot), "620ce2a5-ab8f-40a9-86cb-de3c75599b58", "ElementProviderFromPoint/2 GetFocus/0")]
    [Arguments(
        nameof(INativeTextProvider),
        "3589c92c-63f3-4367-99bb-ada653b77cf2",
        "GetSelection/0 GetVisibleRanges/0 RangeFromChild/1 RangeFromPoint/1 get_DocumentRange/0 get_SupportedTextSelection/0")]
    [Arguments(
        nameof(INativeTextRangeProvider),
        "5347ad7b-c355-46f8-aff5-909033582f63",
        "Clone/0 Compare/1 CompareEndpoints/3 ExpandToEnclosingUnit/1 FindAttribute/3 FindText/3 GetAttributeValue/1 GetBoundingRectangles/0 "
        + "GetEnclosingElement/0 GetText/1 Move/2 MoveEndpointByUnit/3 MoveEndpointByRange/3 Select/0 AddToSelection/0 RemoveFromSelection/0 "
        + "ScrollIntoView/1 GetChildren/0")]
    [Arguments(nameof(INativeInvokeProvider), "54fcb24b-e18e-47a2-b4d3-eccbe77599a2", "Invoke/0")]
    [Arguments(nameof(INativeValueProvider), "c7935180-6fb3-4201-b174-7df73adbf64a", "SetValue/1 get_Value/0 get_IsReadOnly/0")]
    [Arguments(nameof(INativeToggleProvider), "56d00bd0-c4f4-433c-a836-1a52a57e0892", "Toggle/0 get_ToggleState/0")]
    [Arguments(
        nameof(INativeRangeValueProvider),
        "36dc7aef-33e6-4691-afe1-2be7274b3d33",
        "SetValue/1 get_Value/0 get_IsReadOnly/0 get_Maximum/0 get_Minimum/0 get_LargeChange/0 get_SmallChange/0")]
    [Arguments(nameof(INativeSelectionProvider), "fb8b03af-3bdf-48d4-bd36-1a65793be168", "GetSelection/0 get_CanSelectMultiple/0 get_IsSelectionRequired/0")]
    [Arguments(
        nameof(INativeSelectionItemProvider),
        "2acad808-b2d4-452d-a407-91ff1ad167b2",
        "Select/0 AddToSelection/0 RemoveFromSelection/0 get_IsSelected/0 get_SelectionContainer/0")]
    [Arguments(nameof(INativeExpandCollapseProvider), "d847d3a5-cab0-4a98-8c32-ecb45c59ad24", "Expand/0 Collapse/0 get_ExpandCollapseState/0")]
    [Arguments(
        nameof(INativeScrollProvider),
        "b38b8077-1fc3-42a5-8cae-d40c2215055a",
        "Scroll/2 SetScrollPercent/2 get_HorizontalScrollPercent/0 get_VerticalScrollPercent/0 get_HorizontalViewSize/0 get_VerticalViewSize/0 "
        + "get_HorizontallyScrollable/0 get_VerticallyScrollable/0")]
    [Arguments(nameof(INativeScrollItemProvider), "2360c714-4bf1-4b26-ba65-9b21316127eb", "ScrollIntoView/0")]
    [Arguments(nameof(INativeGridProvider), "b17d6187-0907-464b-a168-0ef17a1572b1", "GetItem/2 get_RowCount/0 get_ColumnCount/0")]
    [Arguments(
        nameof(INativeGridItemProvider),
        "d02541f1-fb81-4d64-ae32-f520f8a6dbd1",
        "get_Row/0 get_Column/0 get_RowSpan/0 get_ColumnSpan/0 get_ContainingGrid/0")]
    [Arguments(nameof(INativeTableProvider), "9c860395-97b3-490a-b52a-858cc22af166", "GetRowHeaders/0 GetColumnHeaders/0 get_RowOrColumnMajor/0")]
    [Arguments(nameof(INativeTableItemProvider), "b9734fa6-771f-4d78-9c90-2517999349cd", "GetRowHeaderItems/0 GetColumnHeaderItems/0")]
    [Arguments(
        nameof(INativeWindowProvider),
        "987df77b-db06-4d77-8f8a-86a9c3bb90b9",
        "SetVisualState/1 Close/0 WaitForInputIdle/1 get_CanMaximize/0 get_CanMinimize/0 get_IsModal/0 get_WindowVisualState/0 "
        + "get_WindowInteractionState/0 get_IsTopmost/0")]
    public async Task NativeInterface_MatchesWindowsSdk(string name, string guid, string methods)
    {
        var (identifier, declared) = NativeDeclaration.Read(name);
        var actual = declared.ConvertAll(static method => $"{Subject(method.Name)}/{method.Arguments}");
        var expected = Array.ConvertAll(methods.Split(' '), Subject);

        await Assert.That(identifier).IsEqualTo(guid);
        await Assert.That(string.Join(' ', actual)).IsEqualTo(string.Join(' ', expected));
    }

    /// <summary>Verifies geometry contains native doubles in sequential order.</summary>
    /// <returns>The asynchronous assertion task.</returns>
    [Test]
    public async Task Geometry_HasNativeLayout()
    {
        await Assert.That(Marshal.SizeOf<WindowsAutomationRect>()).IsEqualTo(RectangleSize);
        await Assert.That(Marshal.SizeOf<WindowsAutomationPoint>()).IsEqualTo(PointSize);
        var rectangle = new WindowsAutomationRect(RectangleLeft, RectangleTop, RectangleWidth, RectangleHeight);
        await Assert.That(rectangle.Width).IsEqualTo(RectangleWidth);
        await Assert.That(rectangle.Height).IsEqualTo(RectangleHeight);
    }

    /// <summary>Verifies a VARIANT is laid out as Windows reads it: four 16-bit words, then a union of two pointers.</summary>
    /// <returns>The asynchronous assertion task.</returns>
    [Test]
    public async Task Variant_HasNativeLayout()
    {
        var variant = new WindowsAutomationVariant(VariantType, FirstReserved, SecondReserved, ThirdReserved, Payload, RecordPayload);
        var bytes = MemoryMarshal.AsBytes(new ReadOnlySpan<WindowsAutomationVariant>(in variant)).ToArray();
        var expected = new byte[(sizeof(ushort) * VariantWords) + (IntPtr.Size * VariantPointers)];
        ushort[] words = [VariantType, FirstReserved, SecondReserved, ThirdReserved];
        MemoryMarshal.AsBytes(words.AsSpan()).CopyTo(expected);
        nint[] pointers = [Payload, RecordPayload];
        MemoryMarshal.AsBytes(pointers.AsSpan()).CopyTo(expected.AsSpan(sizeof(ushort) * VariantWords));

        await Assert.That(Marshal.SizeOf<WindowsAutomationVariant>()).IsEqualTo(expected.Length);
        await Assert.That(bytes).IsEquivalentTo(expected);
    }

    /// <summary>Verifies UIA BOOL uses four bytes and rectangle arrays are SAFEARRAYs of doubles.</summary>
    /// <returns>The asynchronous assertion task.</returns>
    [Test]
    public async Task TextRange_UsesNativeBoolAndDoubleSafeArray()
    {
        var declared = NativeDeclaration.Read(nameof(INativeTextRangeProvider)).Methods;

        await Assert.That(declared.Find(static method => method.Name == nameof(INativeTextRangeProvider.Compare)).Return)
            .IsEqualTo("[return: MarshalAs(UnmanagedType.Bool)]");
        await Assert.That(declared.Find(static method => method.Name == nameof(INativeTextRangeProvider.GetBoundingRectangles)).Return)
            .IsEqualTo("[return: MarshalUsing(typeof(WindowsSafeArrayMarshaller<double>))]");
    }

    /// <summary>Verifies provider and range arrays use IUnknown rather than VARIANT.</summary>
    /// <param name="name">The interface.</param>
    /// <param name="methodName">The array method.</param>
    /// <returns>The asynchronous assertion task.</returns>
    [Test]
    [Arguments(nameof(INativeTextProvider), nameof(INativeTextProvider.GetSelection))]
    [Arguments(nameof(INativeRawElementProviderFragment), nameof(INativeRawElementProviderFragment.GetEmbeddedFragmentRoots))]
    [Arguments(nameof(INativeSelectionProvider), nameof(INativeSelectionProvider.GetSelection))]
    public async Task ProviderArrays_UseUnknownSafeArrays(string name, string methodName)
    {
        var declared = NativeDeclaration.Read(name).Methods;

        await Assert.That(declared.Find(method => method.Name == methodName).Return)
            .IsEqualTo("[return: MarshalUsing(typeof(WindowsSafeArrayUnknownMarshaller))]");
    }
}
