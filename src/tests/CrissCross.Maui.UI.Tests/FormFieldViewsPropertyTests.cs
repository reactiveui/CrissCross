// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Maui.UI.Tests;

/// <summary>Checks the value that holds the views of a form field's template.</summary>
public sealed class FormFieldViewsPropertyTests
{
    /// <summary>The number of views a change can replace.</summary>
    private const int Members = 7;

    /// <summary>The number that picks the status label.</summary>
    private const int StatusMember = 2;

    /// <summary>The number that picks the header view.</summary>
    private const int HeaderMember = 3;

    /// <summary>The number that picks the state bar.</summary>
    private const int RailMember = 4;

    /// <summary>The number that picks the header text.</summary>
    private const int HeaderTextMember = 5;

    /// <summary>The longest sequence of changes.</summary>
    private const int MaximumSteps = 12;

    /// <summary>Checks each change replaces one view and leaves the others.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Changes_ReplaceOneView()
    {
        var checkedInputs = PropertyCheck.Holds(Gen.Int[0, Members - 1].Array[0, MaximumSteps], static changes =>
        {
            FormFieldViews state = new(new(), new(), new(), new(), new(), new(), new());
            foreach (var member in changes)
            {
                var earlier = state;
                state = Replace(state, member);
                if (!IsOnlyChanged(earlier, state, member))
                {
                    return false;
                }
            }

            return true;
        });

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }

    /// <summary>Replaces one view with a new one.</summary>
    /// <param name="state">The views.</param>
    /// <param name="member">Which view to replace.</param>
    /// <returns>The changed views.</returns>
    private static FormFieldViews Replace(in FormFieldViews state, int member) => member switch
    {
        0 => state with { Required = new() },
        1 => state with { Helper = new() },
        StatusMember => state with { Status = new() },
        HeaderMember => state with { Header = new() },
        RailMember => state with { Rail = new() },
        HeaderTextMember => state with { HeaderText = new() },
        _ => state with { Messages = new() },
    };

    /// <summary>Checks exactly one view differs.</summary>
    /// <param name="before">The views before.</param>
    /// <param name="after">The views after.</param>
    /// <param name="member">The view that should differ.</param>
    /// <returns>Whether only that view differs.</returns>
    private static bool IsOnlyChanged(in FormFieldViews before, in FormFieldViews after, int member) =>
        ReferenceEquals(before.Required, after.Required) == (member != 0)
        && ReferenceEquals(before.Helper, after.Helper) == (member != 1)
        && ReferenceEquals(before.Status, after.Status) == (member != StatusMember)
        && ReferenceEquals(before.Header, after.Header) == (member != HeaderMember)
        && ReferenceEquals(before.Rail, after.Rail) == (member != RailMember)
        && ReferenceEquals(before.HeaderText, after.HeaderText) == (member != HeaderTextMember)
        && ReferenceEquals(before.Messages, after.Messages) == (member != Members - 1);
}
