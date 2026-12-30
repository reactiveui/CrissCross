// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Tests;

/// <summary>Checks every navigation call reaches the host it names, with its arguments, and that hosts are found by their names.</summary>
public sealed partial class ViewModelRoutedViewHostMixinsPropertyTests
{
    /// <summary>The largest number of calls or values in a sequence.</summary>
    private const int MaximumSteps = 8;

    /// <summary>Adds a host's answer to the expected reports if it changes them.</summary>
    /// <param name="expected">The reports so far.</param>
    /// <param name="answer">The host's answer.</param>
    private static void Report(List<bool> expected, bool? answer)
    {
        var can = answer == true;
        if (expected[^1] == can)
        {
            return;
        }

        expected.Add(can);
    }
}
