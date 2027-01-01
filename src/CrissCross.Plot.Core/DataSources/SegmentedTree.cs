// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

namespace CrissCross.Plot.DataSources;

/// <summary>
/// Finds the lowest and highest values in a range of an array quickly, using a segment tree.
/// A segment tree is a set of stored minimum and maximum values for ever larger blocks of the array.
/// </summary>
/// <typeparam name="T">The type of the values. It must be a value type that can be compared and converted to a <see cref="double"/>.</typeparam>
[System.Diagnostics.DebuggerDisplay("SegmentedTree: {SourceArray}")]
public class SegmentedTree<T>
    where T : struct, IComparable
{
    /// <summary>The number of child nodes per segment-tree parent.</summary>
    private const int TreeBranchingFactor = 2;

    /// <summary>Combines two values by selecting the smaller value.</summary>
    private static readonly Func<T, T, T> _minExp = static (left, right) =>
        Comparer<T>.Default.Compare(left, right) <= 0 ? left : right;

    /// <summary>Combines two values by selecting the larger value.</summary>
    private static readonly Func<T, T, T> _maxExp = static (left, right) =>
        Comparer<T>.Default.Compare(left, right) >= 0 ? left : right;

    /// <summary>Determines whether two values are equal.</summary>
    private static readonly Func<T, T, bool> _equalExp = EqualityComparer<T>.Default.Equals;

    /// <summary>Determines whether the first value is smaller than the second.</summary>
    private static readonly Func<T, T, bool> _lessThanExp = static (left, right) =>
        Comparer<T>.Default.Compare(left, right) < 0;

    /// <summary>Determines whether the first value is larger than the second.</summary>
    private static readonly Func<T, T, bool> _greaterThanExp = static (left, right) =>
        Comparer<T>.Default.Compare(left, right) > 0;

    /// <summary>The values that change while the object is in use.</summary>
    private SegmentedTreeState _state = new() { SourceArray = [], Nodes = SegmentedTreeNodes<T>.Empty };

    /// <summary>Initializes a new instance of the <see cref="SegmentedTree{T}"/> class. The source array starts empty, so set it before you query the tree.</summary>
    /// <exception cref="ArgumentOutOfRangeException"><typeparamref name="T"/> cannot be converted to a <see cref="double"/>.</exception>
    public SegmentedTree()
    {
        try
        {
            var value = default(T);
            _ = NumericConversion.GenericToDouble(ref value);
        }
        catch (Exception exception) when (exception is InvalidCastException or FormatException or OverflowException or ArgumentException)
        {
            throw new ArgumentOutOfRangeException(typeof(T).Name, typeof(T), "Unsupported data type; provide a type convertible to double.");
        }
    }

    /// <summary>Initializes a new instance of the <see cref="SegmentedTree{T}"/> class that summarizes an array.</summary>
    /// <param name="values">The values. The array is used as it is.</param>
    public SegmentedTree(T[] values)
        : this() => SetSourceArray(values);

    /// <summary>
    /// Gets or sets a value indicating whether the segment tree is built and range queries may use it. It is <see langword="false"/> before the first build and while a rebuild runs.
    /// When it is <see langword="false"/>, range queries read the source array directly.
    /// </summary>
    public bool TreesReady { get; set; }

    /// <summary>Gets the values the trees summarize. Change the whole set with <see cref="SetSourceArray"/>.</summary>
    public IReadOnlyList<T> SourceArray => _state.SourceArray;

    /// <summary>Summarizes another array. The array is used as it is.</summary>
    /// <param name="values">The values.</param>
    /// <exception cref="ArgumentNullException">The array is <see langword="null"/>.</exception>
    public void SetSourceArray(T[] values)
    {
        ArgumentExceptionHelper.ThrowIfNull(values);
        _state = _state with { SourceArray = values };
        UpdateTrees();
    }

    /// <summary>Replaces the source array and rebuilds the segment tree on a thread pool thread.</summary>
    /// <param name="data">The new source array. It is not copied.</param>
    /// <returns>A task that completes when the tree has been rebuilt.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="data"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="data"/> is empty or too large. The returned task reports this error.</exception>
    public async Task SetSourceAsync(T[] data)
    {
        ArgumentExceptionHelper.ThrowIfNull(data);
        TreesReady = false;
        _state = _state with { SourceArray = data };
        await Task.Run(UpdateTrees);
    }

    /// <summary>Replaces one value in the source array and updates the stored minimum and maximum values that cover it. Build the tree before you call this method.</summary>
    /// <param name="index">The zero-based index of the value to replace.</param>
    /// <param name="newValue">The new value.</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="index"/> is outside the source array.</exception>
    public void UpdateElement(int index, T newValue)
    {
        if ((uint)index >= (uint)_state.SourceArray.Length)
        {
            throw new ArgumentOutOfRangeException(nameof(index));
        }

        _state.SourceArray[index] = newValue;
        var nodes = _state.Nodes;
        var nodeIndex = (nodes.Size / TreeBranchingFactor) + (index / TreeBranchingFactor);

        if (index == _state.SourceArray.Length - 1 && index % TreeBranchingFactor == 0)
        {
            nodes.Minimums[nodeIndex] = _state.SourceArray[index];
            nodes.Maximums[nodeIndex] = _state.SourceArray[index];
        }
        else if (index % TreeBranchingFactor == 0)
        {
            nodes.Minimums[nodeIndex] = _minExp(_state.SourceArray[index], _state.SourceArray[index + 1]);
            nodes.Maximums[nodeIndex] = _maxExp(_state.SourceArray[index], _state.SourceArray[index + 1]);
        }
        else
        {
            nodes.Minimums[nodeIndex] = _minExp(_state.SourceArray[index], _state.SourceArray[index - 1]);
            nodes.Maximums[nodeIndex] = _maxExp(_state.SourceArray[index], _state.SourceArray[index - 1]);
        }

        UpdateAncestors(nodeIndex / TreeBranchingFactor, updateMinimum: true);
        UpdateAncestors(nodeIndex / TreeBranchingFactor, updateMinimum: false);
    }

    /// <summary>Copies new values into part of the source array and updates the affected parts of the tree. Build the tree before you call this method.</summary>
    /// <param name="from">The first source index to replace. This index is included.</param>
    /// <param name="to">The index where replacement stops. This index is not replaced.</param>
    /// <param name="newData">The array that holds the new values.</param>
    /// <exception cref="ArgumentNullException"><paramref name="newData"/> is <see langword="null"/>.</exception>
    /// <exception cref="IndexOutOfRangeException">The requested range does not fit in the source array, <paramref name="newData"/> or the tree.</exception>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public void UpdateRange(int from, int to, T[] newData) =>
        UpdateRange(from, to, newData, 0);

    /// <summary>Copies new values into part of the source array and updates the affected parts of the tree. Build the tree before you call this method.</summary>
    /// <param name="from">The first source index to replace. This index is included.</param>
    /// <param name="to">The index where replacement stops. This index is not replaced.</param>
    /// <param name="newData">The array that holds the new values.</param>
    /// <param name="fromData">The index in <paramref name="newData"/> of the first value to copy. The default is 0.</param>
    /// <exception cref="ArgumentNullException"><paramref name="newData"/> is <see langword="null"/>.</exception>
    /// <exception cref="IndexOutOfRangeException">The requested range does not fit in the source array, <paramref name="newData"/> or the tree.</exception>
    public void UpdateRange(int from, int to, T[] newData, int fromData)
    {
        ArgumentExceptionHelper.ThrowIfNull(newData);
        if (to <= from)
        {
            return;
        }

        Array.Copy(newData, fromData, _state.SourceArray, from, to - from);

        var nodes = _state.Nodes;
        var size = nodes.Size;
        for (int i = (size / TreeBranchingFactor) + (from / TreeBranchingFactor); i < (size / TreeBranchingFactor) + (to / TreeBranchingFactor); i++)
        {
            nodes.Minimums[i] = _minExp(_state.SourceArray[(i * TreeBranchingFactor) - size], _state.SourceArray[(i * TreeBranchingFactor) + 1 - size]);
            nodes.Maximums[i] = _maxExp(_state.SourceArray[(i * TreeBranchingFactor) - size], _state.SourceArray[(i * TreeBranchingFactor) + 1 - size]);
        }

        if (to % TreeBranchingFactor != 0)
        {
            // The last value of an odd-length array has no partner, so it is paired with itself.
            var partner = _state.SourceArray[to == _state.SourceArray.Length ? to - 1 : to];
            nodes.Minimums[(size / TreeBranchingFactor) + (to / TreeBranchingFactor)] = _minExp(_state.SourceArray[to - 1], partner);
            nodes.Maximums[(size / TreeBranchingFactor) + (to / TreeBranchingFactor)] = _maxExp(_state.SourceArray[to - 1], partner);
        }

        var firstAncestor = ((size / TreeBranchingFactor) + (from / TreeBranchingFactor)) / TreeBranchingFactor;
        var lastAncestor = ((size / TreeBranchingFactor) + ((to - 1) / TreeBranchingFactor)) / TreeBranchingFactor;
        UpdateRangeAncestors(firstAncestor, lastAncestor);
    }

    /// <summary>Copies all of <paramref name="newData"/> over the source array, starting at index <paramref name="from"/>, and updates the tree.</summary>
    /// <param name="from">The first source index to replace.</param>
    /// <param name="newData">The new values.</param>
    /// <exception cref="ArgumentNullException"><paramref name="newData"/> is <see langword="null"/>.</exception>
    /// <exception cref="IndexOutOfRangeException">The range does not fit in the source array or the tree.</exception>
    public void UpdateData(int from, T[] newData)
    {
        ArgumentExceptionHelper.ThrowIfNull(newData);
        UpdateRange(from, from + newData.Length, newData);
    }

    /// <summary>
    /// Copies <paramref name="newData"/> over the source array, starting at index 0, and updates the tree.
    /// A shorter array replaces only the first values. To change the array length, set <see cref="SetSourceArray"/>.
    /// </summary>
    /// <param name="newData">The new values.</param>
    /// <exception cref="ArgumentNullException"><paramref name="newData"/> is <see langword="null"/>.</exception>
    /// <exception cref="IndexOutOfRangeException">The new values do not fit in the source array or the tree.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void UpdateData(T[] newData) => UpdateData(0, newData);

    /// <summary>Starts a rebuild of the segment tree on a thread pool thread and returns without waiting. Errors from the rebuild are not reported to the caller.</summary>
    public void UpdateTreesInBackground() => _ = Task.Run(UpdateTrees);

    /// <summary>Builds the segment tree for the current source array on the calling thread.</summary>
    /// <exception cref="ArgumentOutOfRangeException">The source array is empty or has more than 1,073,741,824 values.</exception>
    public void UpdateTrees()
    {
        TreesReady = false;
        var sourceArray = _state.SourceArray;

        SegmentedTreeCapacity.Validate(sourceArray.Length);

        var treeSize = 1;
        while (treeSize < SegmentedTreeCapacity.Maximum && treeSize < sourceArray.Length)
        {
            treeSize *= TreeBranchingFactor;
        }

        var leafStart = treeSize / TreeBranchingFactor;
        var treeMin = new T[treeSize];
        var treeMax = new T[treeSize];

        for (int i = 0; i < sourceArray.Length / TreeBranchingFactor; i++)
        {
            var left = sourceArray[i * TreeBranchingFactor];
            var right = sourceArray[(i * TreeBranchingFactor) + 1];
            treeMin[leafStart + i] = _minExp(left, right);
            treeMax[leafStart + i] = _maxExp(left, right);
        }

        if (sourceArray.Length % TreeBranchingFactor != 0)
        {
            var lastValue = sourceArray[^1];
            treeMin[leafStart + (sourceArray.Length / TreeBranchingFactor)] = lastValue;
            treeMax[leafStart + (sourceArray.Length / TreeBranchingFactor)] = lastValue;
        }

        var paddingValue = sourceArray[^1];
        var padded = leafStart + ((sourceArray.Length + 1) / TreeBranchingFactor);
        treeMin.AsSpan(padded).Fill(paddingValue);
        treeMax.AsSpan(padded).Fill(paddingValue);

        for (int i = leafStart - 1; i > 0; i--)
        {
            treeMin[i] = _minExp(treeMin[TreeBranchingFactor * i], treeMin[(TreeBranchingFactor * i) + 1]);
            treeMax[i] = _maxExp(treeMax[TreeBranchingFactor * i], treeMax[(TreeBranchingFactor * i) + 1]);
        }

        _state = _state with { Nodes = new(treeMin, treeMax, treeSize) };
        TreesReady = true;
    }

    /// <summary>Finds the lowest and highest values in a range of the source array. The array is read directly until the tree is ready.</summary>
    /// <param name="l">The first source index in the range.</param>
    /// <param name="r">The last source index in the range. This index is included.</param>
    /// <param name="lowestValue">Receives the lowest value, converted to a double.</param>
    /// <param name="highestValue">Receives the highest value, converted to a double.</param>
    /// <exception cref="IndexOutOfRangeException">An index that is read is outside the source array.</exception>
    public void MinMaxRangeQuery(int l, int r, out double lowestValue, out double highestValue)
    {
        if (!TreesReady)
        {
            MinMaxSourceRangeQuery(l, r, out lowestValue, out highestValue);
            return;
        }

        MinMaxTreeRangeQuery(l, r, out lowestValue, out highestValue);
    }

    /// <summary>Finds the lowest and highest values of a range of floating-point numbers, many at a time.</summary>
    /// <param name="source">The source array.</param>
    /// <param name="l">The first index in the range.</param>
    /// <param name="r">The last index in the range.</param>
    /// <param name="lowestValue">Receives the lowest value.</param>
    /// <param name="highestValue">Receives the highest value.</param>
    /// <returns>Whether it answered. Other types, an empty or outside range, and a range with NaN are left to the caller.</returns>
    private static bool TryScanNumbers(T[] source, int l, int r, out double lowestValue, out double highestValue)
    {
        lowestValue = 0;
        highestValue = 0;
        if ((typeof(T) != typeof(double) && typeof(T) != typeof(float)) || l < 0 || l > r || r >= source.Length)
        {
            return false;
        }

        // A NaN makes both ends NaN here. The comparer of the caller counts NaN as the lowest number only, so the caller answers then.
        var range = NumberRanges.Of(new ReadOnlySpan<T>(source, l, r - l + 1));
        lowestValue = range.Min;
        highestValue = range.Max;
        return !double.IsNaN(range.Min);
    }

    /// <summary>Finds the lowest and highest values by reading the source array directly.</summary>
    /// <param name="l">The first source index in the range. Its value is always included.</param>
    /// <param name="r">The last source index in the range. This index is included.</param>
    /// <param name="lowestValue">Receives the minimum value converted to a double.</param>
    /// <param name="highestValue">Receives the maximum value converted to a double.</param>
    private void MinMaxSourceRangeQuery(int l, int r, out double lowestValue, out double highestValue)
    {
        if (TryScanNumbers(_state.SourceArray, l, r, out lowestValue, out highestValue))
        {
            return;
        }

        var lowestValueT = _state.SourceArray[l];
        var highestValueT = lowestValueT;

        for (int i = l; i <= r; i++)
        {
            if (_lessThanExp(_state.SourceArray[i], lowestValueT))
            {
                lowestValueT = _state.SourceArray[i];
            }

            if (_greaterThanExp(_state.SourceArray[i], highestValueT))
            {
                highestValueT = _state.SourceArray[i];
            }
        }

        lowestValue = NumericConversion.GenericToDouble(ref lowestValueT);
        highestValue = NumericConversion.GenericToDouble(ref highestValueT);
    }

    /// <summary>Finds the lowest and highest values using the segment tree.</summary>
    /// <param name="l">The first source index in the range.</param>
    /// <param name="r">The last source index in the range. This index is included.</param>
    /// <param name="lowestValue">Receives the minimum value converted to a double.</param>
    /// <param name="highestValue">Receives the maximum value converted to a double.</param>
    private void MinMaxTreeRangeQuery(int l, int r, out double lowestValue, out double highestValue)
    {
        if (l == r)
        {
            lowestValue = NumericConversion.GenericToDouble(ref _state.SourceArray[l]);
            highestValue = lowestValue;
            return;
        }

        var lowestValueT = _state.SourceArray[l];
        var highestValueT = lowestValueT;

        // The value at an odd first index starts both ends, so only an even last index is left to add.
        if ((r & 1) != 1)
        {
            lowestValueT = _minExp(lowestValueT, _state.SourceArray[r]);
            highestValueT = _maxExp(highestValueT, _state.SourceArray[r]);
        }

        var nodes = _state.Nodes;
        l = (l + nodes.Size + 1) / TreeBranchingFactor;
        r = (r + nodes.Size - 1) / TreeBranchingFactor;

        while (l <= r)
        {
            if ((l & 1) == 1)
            {
                lowestValueT = _minExp(lowestValueT, nodes.Minimums[l]);
                highestValueT = _maxExp(highestValueT, nodes.Maximums[l]);
            }

            if ((r & 1) != 1)
            {
                lowestValueT = _minExp(lowestValueT, nodes.Minimums[r]);
                highestValueT = _maxExp(highestValueT, nodes.Maximums[r]);
            }

            l = (l + 1) / TreeBranchingFactor;
            r = (r - 1) / TreeBranchingFactor;
        }

        lowestValue = NumericConversion.GenericToDouble(ref lowestValueT);
        highestValue = NumericConversion.GenericToDouble(ref highestValueT);
    }

    /// <summary>Recalculates a node and the nodes above it. It stops at the first node whose value does not change.</summary>
    /// <param name="nodeIndex">The first node index to recalculate.</param>
    /// <param name="updateMinimum"><see langword="true"/> to update minimum nodes; otherwise update maximum nodes.</param>
    private void UpdateAncestors(int nodeIndex, bool updateMinimum)
    {
        var tree = updateMinimum ? _state.Nodes.Minimums : _state.Nodes.Maximums;
        var combine = updateMinimum ? _minExp : _maxExp;

        for (int i = nodeIndex; i > 0; i /= TreeBranchingFactor)
        {
            var candidate = combine(tree[i * TreeBranchingFactor], tree[(i * TreeBranchingFactor) + 1]);
            if (_equalExp(tree[i], candidate))
            {
                break;
            }

            tree[i] = candidate;
        }
    }

    /// <summary>Recalculates all ancestors affected by a range update.</summary>
    /// <param name="firstAncestor">The first affected ancestor at the lowest changed level.</param>
    /// <param name="lastAncestor">The last affected ancestor at the lowest changed level.</param>
    private void UpdateRangeAncestors(int firstAncestor, int lastAncestor)
    {
        while (firstAncestor != 0)
        {
            if (firstAncestor == lastAncestor)
            {
                UpdateAncestors(firstAncestor, updateMinimum: true);
                UpdateAncestors(firstAncestor, updateMinimum: false);
                return;
            }

            for (int i = firstAncestor; i <= lastAncestor; i++)
            {
                RecalculateNode(i);
            }

            firstAncestor /= TreeBranchingFactor;
            lastAncestor /= TreeBranchingFactor;
        }
    }

    /// <summary>Recalculates the minimum and maximum aggregate for one tree node.</summary>
    /// <param name="nodeIndex">The node to recalculate from its children.</param>
    private void RecalculateNode(int nodeIndex)
    {
        var nodes = _state.Nodes;
        var minimums = nodes.Minimums;
        var maximums = nodes.Maximums;
        minimums[nodeIndex] = _minExp(minimums[nodeIndex * TreeBranchingFactor], minimums[(nodeIndex * TreeBranchingFactor) + 1]);
        maximums[nodeIndex] = _maxExp(maximums[nodeIndex * TreeBranchingFactor], maximums[(nodeIndex * TreeBranchingFactor) + 1]);
    }

    /// <summary>The values that change while the object is in use.</summary>
    private readonly record struct SegmentedTreeState
    {
        /// <summary>Gets the source values indexed by callers of this segment tree.</summary>
        public T[] SourceArray { get; init; }

        /// <summary>Gets the lowest and highest values stored at each node of the tree.</summary>
        public SegmentedTreeNodes<T> Nodes { get; init; }
    }
}
