using Avalonia.Automation;
using Avalonia.Automation.Peers;
using Avalonia.Automation.Provider;

namespace AvaloniaControls.Kit.Controls;

public partial class Rating
{
    /// <inheritdoc />
    protected override AutomationPeer OnCreateAutomationPeer() => new RatingPeer(this);
    private sealed class RatingPeer(Rating owner) : ControlAutomationPeer(owner), IRangeValueProvider
    {
        /// <inheritdoc/>
        protected override string GetClassNameCore() => nameof(Rating);
        /// <inheritdoc/>
        protected override AutomationControlType GetAutomationControlTypeCore() => AutomationControlType.Slider;
        public bool IsReadOnly => owner.IsReadOnly || !owner.IsEffectivelyEnabled;
        public double Minimum => 0;
        public double Maximum => owner.Maximum;
        public double Value => owner.Value;
        public double SmallChange => owner.RatingStep;
        public double LargeChange => 1;
        public void SetValue(double value)
        { if (!double.IsFinite(value) || value < Minimum || value > Maximum) throw new ArgumentOutOfRangeException(nameof(value)); if (!IsReadOnly) owner.SetRating(value); }
    }
}

