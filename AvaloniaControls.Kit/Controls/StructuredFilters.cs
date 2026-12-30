using System.Globalization;
using Avalonia;
using Avalonia.Controls;

namespace AvaloniaControls.Kit.Controls;

/// <summary>How a column combines its constraints.</summary>
public enum FilterJoin
{
    /// <summary>Every rule must match.</summary>
    And,
    /// <summary>At least one rule must match.</summary>
    Or,
}
/// <summary>The type of a filter operand; temporal operands use invariant text.</summary>
public enum FilterValueKind
{
    /// <summary>Text with invariant, case-insensitive comparison.</summary>
    Text,
    /// <summary>A finite numeric value.</summary>
    Number,
    /// <summary>A boolean.</summary>
    Boolean,
    /// <summary>A calendar date, without timezone conversion.</summary>
    Date,
    /// <summary>An instant, compared in UTC.</summary>
    Timestamp,
    /// <summary>A duration or time of day.</summary>
    Time,
}
/// <summary>How a <see cref="FilterRule"/> compares a cell with a value.</summary>
public enum FilterOperator
{
    /// <summary>Equal to the operand.</summary>
    Equal,
    /// <summary>Different from the operand; null is not equal to a nonnull operand.</summary>
    NotEqual,
    /// <summary>Text contains the operand.</summary>
    Contains,
    /// <summary>Text starts with the operand.</summary>
    StartsWith,
    /// <summary>Text ends with the operand.</summary>
    EndsWith,
    /// <summary>Greater than the operand.</summary>
    Greater,
    /// <summary>Greater than or equal to the operand.</summary>
    GreaterOrEqual,
    /// <summary>Less than the operand.</summary>
    Less,
    /// <summary>Less than or equal to the operand.</summary>
    LessOrEqual,
    /// <summary>Between two inclusive bounds.</summary>
    Between,
    /// <summary>Null or an empty string.</summary>
    IsEmpty,
    /// <summary>Neither null nor an empty string.</summary>
    IsNotEmpty,
}
/// <summary>A serializable typed operand. Use Parse to validate invariant text.</summary>
/// <param name="Kind">What type the value is.</param>
/// <param name="Text">The value of a text, date, timestamp or time, written the same way in every culture.</param>
/// <param name="Number">The value of a number.</param>
/// <param name="Boolean">The value of a true or false.</param>
public sealed record FilterValue(FilterValueKind Kind, string? Text = null, double? Number = null, bool? Boolean = null)
{
    /// <summary>Reads a value from text, such as "2026-03-09" for a date. Throws <see cref="FormatException"/> when it does not fit the kind.</summary>
    public static FilterValue Parse(FilterValueKind kind, string text) => kind switch
    {
        FilterValueKind.Number => new(kind, Number: double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out var number) && double.IsFinite(number) ? number : throw new FormatException("Enter a finite number.")),
        FilterValueKind.Boolean => new(kind, Boolean: bool.Parse(text)),
        FilterValueKind.Date => new(kind, DateOnly.ParseExact(text, "yyyy-MM-dd", CultureInfo.InvariantCulture).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)),
        FilterValueKind.Timestamp => new(kind, ParseInstant(text).ToString("O", CultureInfo.InvariantCulture)),
        FilterValueKind.Time => new(kind, TimeSpan.Parse(text, CultureInfo.InvariantCulture).ToString("c", CultureInfo.InvariantCulture)),
        _ => new(kind, text),
    };
    internal IComparable Comparable => Kind switch
    {
        FilterValueKind.Number => Number is { } value && double.IsFinite(value) ? value : throw new FormatException("Enter a finite number."),
        FilterValueKind.Boolean => Boolean ?? throw new FormatException("Choose true or false."),
        FilterValueKind.Date => DateOnly.ParseExact(Text ?? "", "yyyy-MM-dd", CultureInfo.InvariantCulture).DayNumber,
        FilterValueKind.Timestamp => ParseInstant(Text ?? "").UtcTicks,
        FilterValueKind.Time => TimeSpan.Parse(Text ?? "", CultureInfo.InvariantCulture).Ticks,
        _ => Text ?? "",
    };
    internal IComparable? ConvertCell(object? cell)
    {
        if (cell is null) return null;
        return Kind switch
        {
            FilterValueKind.Number => Convert.ToDouble(cell, CultureInfo.InvariantCulture),
            FilterValueKind.Boolean => Convert.ToBoolean(cell, CultureInfo.InvariantCulture),
            FilterValueKind.Date => cell switch { DateOnly date => date.DayNumber, DateTime date => DateOnly.FromDateTime(date).DayNumber, DateTimeOffset date => DateOnly.FromDateTime(date.Date).DayNumber, _ => DateOnly.Parse(Convert.ToString(cell, CultureInfo.InvariantCulture)!, CultureInfo.InvariantCulture).DayNumber },
            FilterValueKind.Timestamp => cell switch { DateTimeOffset date => date.UtcTicks, DateTime { Kind: DateTimeKind.Utc } date => date.Ticks, DateTime => throw new FormatException("Timestamp cells require UTC DateTime or DateTimeOffset."), _ => ParseInstant(Convert.ToString(cell, CultureInfo.InvariantCulture)!).UtcTicks },
            FilterValueKind.Time => (cell is TimeSpan time ? time : TimeSpan.Parse(Convert.ToString(cell, CultureInfo.InvariantCulture)!, CultureInfo.InvariantCulture)).Ticks,
            _ => Convert.ToString(cell, CultureInfo.InvariantCulture) ?? "",
        };
    }
    internal static int Compare(IComparable a, IComparable b) => a is string first && b is string second ? StringComparer.InvariantCultureIgnoreCase.Compare(first, second) : a.CompareTo(b);
    private static DateTimeOffset ParseInstant(string text)
    {
        var value = text.Trim();
        if (!value.Contains('T') || !(value.EndsWith("Z", StringComparison.OrdinalIgnoreCase) || value.Length >= 6 && value[^6] is '+' or '-' && value[^3] == ':'))
            throw new FormatException("Enter an ISO timestamp with Z or an explicit timezone offset.");
        return DateTimeOffset.Parse(value, CultureInfo.InvariantCulture, DateTimeStyles.None);
    }
}
/// <summary>One test on a cell, such as "greater than 10".</summary>
/// <param name="Operator">How the cell is compared.</param>
/// <param name="Value">What the cell is compared with. Not needed for <see cref="FilterOperator.IsEmpty"/> and <see cref="FilterOperator.IsNotEmpty"/>.</param>
/// <param name="UpperBound">The upper end for <see cref="FilterOperator.Between"/>.</param>
public sealed record FilterRule(FilterOperator Operator, FilterValue? Value = null, FilterValue? UpperBound = null)
{
    /// <summary>Checks that the rule makes sense. Returns what is wrong, or null.</summary>
    public string? Validate()
    {
        if (!Enum.IsDefined(Operator)) return "Unknown comparison operator.";
        if (Operator is FilterOperator.IsEmpty or FilterOperator.IsNotEmpty) return null;
        if (Value is null) return "A comparison value is required.";
        if (!Enum.IsDefined(Value.Kind)) return "Unknown operand type.";
        try
        {
            var lower = Value.Comparable;
            if (Operator is FilterOperator.Contains or FilterOperator.StartsWith or FilterOperator.EndsWith && Value.Kind != FilterValueKind.Text) return "Text matching requires a text operand.";
            if (Operator == FilterOperator.Between && (UpperBound is null || UpperBound.Kind != Value.Kind || FilterValue.Compare(lower, UpperBound.Comparable) > 0)) return "Choose ordered bounds of the same type.";
            return null;
        }
        catch (Exception error) when (error is FormatException or OverflowException or ArgumentException) { return error.Message; }
    }
    /// <summary>Tests a cell. An invalid rule matches nothing.</summary>
    public bool Matches(object? cell)
    {
        if (Validate() is not null) return false;
        if (Operator == FilterOperator.IsEmpty) return cell is null or "";
        if (Operator == FilterOperator.IsNotEmpty) return cell is not null and not "";
        if (cell is null) return Operator == FilterOperator.NotEqual;
        try
        {
            var actual = Value!.ConvertCell(cell)!; var expected = Value.Comparable;
            if (actual is double number && !double.IsFinite(number)) return false;
            var comparison = FilterValue.Compare(actual, expected);
            return Operator switch
            {
                FilterOperator.Equal => comparison == 0,
                FilterOperator.NotEqual => comparison != 0,
                FilterOperator.Greater => comparison > 0,
                FilterOperator.GreaterOrEqual => comparison >= 0,
                FilterOperator.Less => comparison < 0,
                FilterOperator.LessOrEqual => comparison <= 0,
                FilterOperator.Between => comparison >= 0 && FilterValue.Compare(actual, UpperBound!.Comparable) <= 0,
                FilterOperator.Contains => ((string)actual).Contains((string)expected, StringComparison.InvariantCultureIgnoreCase),
                FilterOperator.StartsWith => ((string)actual).StartsWith((string)expected, StringComparison.InvariantCultureIgnoreCase),
                FilterOperator.EndsWith => ((string)actual).EndsWith((string)expected, StringComparison.InvariantCultureIgnoreCase),
                _ => false,
            };
        }
        catch (Exception error) when (error is FormatException or InvalidCastException or OverflowException or ArgumentException) { return false; }
    }
}
/// <summary>Empty rule lists match every value. Invalid constraints match no value.</summary>
/// <param name="Join">Whether a cell must pass every rule or any of them.</param>
/// <param name="Rules">The rules to test a cell against.</param>
public sealed record ColumnFilter(FilterJoin Join, IReadOnlyList<FilterRule> Rules)
{
    /// <summary>Checks that the rules make sense. Returns what is wrong, or null.</summary>
    public string? Validate() => !Enum.IsDefined(Join) ? "Unknown rule combination." : Rules is null ? "A rule list is required." : Rules.Select(rule => rule?.Validate() ?? (rule is null ? "A rule cannot be null." : null)).FirstOrDefault(error => error is not null);
    /// <summary>Tests a cell. An invalid filter matches nothing.</summary>
    public bool Matches(object? cell) => Validate() is null && (Rules.Count == 0 || (Join == FilterJoin.And ? Rules.All(rule => rule.Matches(cell)) : Rules.Any(rule => rule.Matches(cell))));
}
public partial class DataGridColumn
{
    /// <summary>Identifies filter criteria property.</summary>
    public static readonly StyledProperty<ColumnFilter?> FilterCriteriaProperty = AvaloniaProperty.Register<DataGridColumn, ColumnFilter?>(nameof(FilterCriteria));
    /// <summary>Identifies filter value kind property.</summary>
    public static readonly StyledProperty<FilterValueKind> FilterValueKindProperty = AvaloniaProperty.Register<DataGridColumn, FilterValueKind>(nameof(FilterValueKind));
    /// <summary>The rules a cell must pass for its row to be shown.</summary>
    public ColumnFilter? FilterCriteria { get => GetValue(FilterCriteriaProperty); set => SetValue(FilterCriteriaProperty, value); }
    /// <summary>What the column holds, which decides the comparisons and the editor its filter offers.</summary>
    public FilterValueKind FilterValueKind { get => GetValue(FilterValueKindProperty); set => SetValue(FilterValueKindProperty, value); }
    /// <summary>Optional display labels/typed values for enum or boolean filter operands.</summary>
    public IReadOnlyList<FilterChoice>? FilterChoices { get => GetValue(FilterChoicesProperty); set => SetValue(FilterChoicesProperty, value); }
    /// <summary>Defines the <see cref="FilterChoices"/> property.</summary>
    public static readonly StyledProperty<IReadOnlyList<FilterChoice>?> FilterChoicesProperty = AvaloniaProperty.Register<DataGridColumn, IReadOnlyList<FilterChoice>?>(nameof(FilterChoices));
}
/// <summary>One entry in a filter's list of values.</summary>
/// <param name="Label">What the choice is called.</param>
/// <param name="Value">The value a cell is compared with.</param>
public sealed record FilterChoice(string Label, FilterValue Value);
public partial class DataGrid
{
    /// <summary>Delegates sort application to a host while retaining native sort headers and descriptors.</summary>
    public static readonly StyledProperty<bool> UseExternalSortingProperty = AvaloniaProperty.Register<DataGrid, bool>(nameof(UseExternalSorting));
    /// <summary>Leaves sorting to you. The headers still show and report the sort.</summary>
    public bool UseExternalSorting { get => GetValue(UseExternalSortingProperty); set => SetValue(UseExternalSortingProperty, value); }
    /// <summary>Identifies use external filtering property.</summary>
    public static readonly StyledProperty<bool> UseExternalFilteringProperty = AvaloniaProperty.Register<DataGrid, bool>(nameof(UseExternalFiltering));
    /// <summary>Leaves filtering to you. The filter settings are still kept and reported.</summary>
    public bool UseExternalFiltering { get => GetValue(UseExternalFilteringProperty); set => SetValue(UseExternalFilteringProperty, value); }
    /// <summary>Builds a filter editor for a column.</summary>
    public ColumnFilterEditor CreateFilterEditor(DataGridColumn column) => new() { Column = column };
}
