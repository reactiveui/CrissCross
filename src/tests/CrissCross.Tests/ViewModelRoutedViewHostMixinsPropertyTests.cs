// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
using static CrissCross.Tests.NavigationDoubles;

namespace CrissCross.Tests;

/// <summary>Checks every navigation call reaches the host it names, with its arguments, and that hosts are found by their names.</summary>
public sealed partial class ViewModelRoutedViewHostMixinsPropertyTests
{
    /// <summary>Checks the back stream follows only the latest host it is given, and never repeats a value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ObserveCanNavigateBack_FollowsTheLatestHost()
    {
        var step = Gen.Select(Gen.Int[0, 2], Gen.Int[0, 1], Gen.OneOf((bool?)null, false, true), Drawn.Of);

        var checkedInputs = PropertyCheck.Holds(step.Array[0, MaximumSteps], static steps =>
        {
            using var first = new RecordingHost();
            using var second = new RecordingHost();
            RecordingHost[] hosts = [first, second];
            using var chosen = new Signal<IViewModelRoutedViewHost?>();
            var reported = new List<bool>();
            using var subscription = ViewModelRoutedViewHostMixins.ObserveCanNavigateBack(chosen).Subscribe(reported.Add);
            RecordingHost? latest = null;
            List<bool> expected = [false];
            foreach (var (action, index, value) in steps)
            {
                var host = hosts[index];
                if (action == 0)
                {
                    latest = host;
                    chosen.OnNext(host);
                    Report(expected, host.Back.Value);
                }
                else if (action == 1)
                {
                    chosen.OnNext(null);
                }
                else
                {
                    host.Back.OnNext(value);
                    if (ReferenceEquals(host, latest))
                    {
                        Report(expected, value);
                    }
                }
            }

            return reported.SequenceEqual(expected);
        });

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }
}
