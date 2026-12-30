// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls.Automation.Windows;
#else
using CrissCross.Avalonia.UI.Controls.Automation.Windows;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>The setup the windows automation abi tests share.</summary>
internal static class WindowsAutomationAbiFixtures
{
    /// <summary>The native rectangle byte size.</summary>
    internal const int RectangleSize = 32;

    /// <summary>The native point byte size.</summary>
    internal const int PointSize = 16;

    /// <summary>The native rectangle's left edge.</summary>
    internal const double RectangleLeft = 1;

    /// <summary>The native rectangle's top edge.</summary>
    internal const double RectangleTop = 2;

    /// <summary>The native rectangle's width.</summary>
    internal const double RectangleWidth = 3;

    /// <summary>The native rectangle's height.</summary>
    internal const double RectangleHeight = 4;

    /// <summary>The type code of the laid out VARIANT.</summary>
    internal const ushort VariantType = 0x2005;

    /// <summary>The first reserved word of the laid out VARIANT.</summary>
    internal const ushort FirstReserved = 2;

    /// <summary>The second reserved word of the laid out VARIANT.</summary>
    internal const ushort SecondReserved = 3;

    /// <summary>The third reserved word of the laid out VARIANT.</summary>
    internal const ushort ThirdReserved = 4;

    /// <summary>The first pointer of the laid out VARIANT.</summary>
    internal const int Payload = 0x1234_5678;

    /// <summary>The second pointer of the laid out VARIANT.</summary>
    internal const int RecordPayload = 0x0BAD_F00D;

    /// <summary>The 16-bit words before the union.</summary>
    internal const int VariantWords = 4;

    /// <summary>The pointers in the union.</summary>
    internal const int VariantPointers = 2;

    /// <summary>Gets what a method is about: its name without the words that say it reads a value.</summary>
    /// <param name="name">The name.</param>
    /// <returns>The name without <c>get_</c>, <c>Get</c> or <c>Read</c>.</returns>
    internal static string Subject(string name)
    {
        foreach (var prefix in (string[])["get_", "Get", "Read"])
        {
            if (name.StartsWith(prefix, StringComparison.Ordinal))
            {
                return name[prefix.Length..];
            }
        }

        return name;
    }
}
