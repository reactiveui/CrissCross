// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;
using System.Diagnostics;

namespace CrissCross.ControlRules;

/// <summary>Opens the address of a link with the shell.</summary>
internal static class LinkStart
{
    /// <summary>Opens an absolute address. Nothing happens for any other text, and a failed start is only written to the debugger.</summary>
    /// <param name="address">The address of the link.</param>
    /// <param name="start">Starts the process that shows the address.</param>
    /// <param name="category">The debugger category, which names the control.</param>
    internal static void Open(string? address, Action<ProcessStartInfo> start, string category)
    {
        if (string.IsNullOrEmpty(address))
        {
            return;
        }

        try
        {
            Debug.WriteLine($"INFO | HyperlinkButton clicked, with href: {address}", category);

            start(new(new Uri(address).AbsoluteUri) { UseShellExecute = true });
        }
        catch (Exception e)
        {
            Debug.WriteLine(e);
        }
    }
}
