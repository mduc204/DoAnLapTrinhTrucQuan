using System.Globalization;

namespace DoAnLapTrinhTrucQuan.Helpers;

internal sealed class SalesGridSort(int defaultColumn)
{
    private int _column = defaultColumn;
    private bool _descending = true;
    private static readonly StringComparer Natural = StringComparer.Create(
        CultureInfo.CurrentCulture, CompareOptions.NumericOrdering | CompareOptions.IgnoreCase);

    internal void Attach(DataGridView grid, Action render)
    {
        foreach (DataGridViewColumn column in grid.Columns)
            column.SortMode = DataGridViewColumnSortMode.Programmatic;

        void ShowDirection() => grid.Columns[_column].HeaderCell.SortGlyphDirection =
            _descending ? SortOrder.Descending : SortOrder.Ascending;

        ShowDirection();
        grid.ColumnHeaderMouseClick += (_, e) =>
        {
            if (e.Button != MouseButtons.Left || e.ColumnIndex < 0) return;
            grid.Columns[_column].HeaderCell.SortGlyphDirection = SortOrder.None;
            _descending = _column == e.ColumnIndex && !_descending;
            _column = e.ColumnIndex;
            ShowDirection();
            render();
        };
    }

    internal IOrderedEnumerable<T> Apply<T>(IEnumerable<T> rows, params Func<T, IComparable>[] keys)
    {
        var comparer = Comparer<IComparable>.Create((a, b) =>
            a is string x && b is string y ? Natural.Compare(x, y) : a.CompareTo(b));
        return _descending ? rows.OrderByDescending(keys[_column], comparer)
                           : rows.OrderBy(keys[_column], comparer);
    }
}
