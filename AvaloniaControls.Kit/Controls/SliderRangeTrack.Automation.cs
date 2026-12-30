using Avalonia.Automation;
using Avalonia.Automation.Peers;
using Avalonia.Automation.Provider;

namespace AvaloniaControls.Kit.Controls;

internal sealed partial class SliderRangeTrack
{
    /// <inheritdoc/>
    protected override AutomationPeer OnCreateAutomationPeer() => new RangePeer(this);
    private sealed class RangePeer(SliderRangeTrack owner) : ControlAutomationPeer(owner)
    {
        /// <inheritdoc/>
        protected override string GetClassNameCore() => nameof(SliderRangeTrack);
        /// <inheritdoc/>
        protected override AutomationControlType GetAutomationControlTypeCore() => AutomationControlType.Group;
        /// <inheritdoc/>
        protected override IReadOnlyList<AutomationPeer> GetChildrenCore() => [new EndpointPeer(owner, false), new EndpointPeer(owner, true)];
    }
    private sealed class EndpointPeer(SliderRangeTrack owner, bool end) : ControlAutomationPeer(owner), IRangeValueProvider
    {
        /// <inheritdoc/>
        protected override string GetNameCore() => end ? "Range end" : "Range start";
        /// <inheritdoc/>
        protected override string GetClassNameCore() => nameof(SliderRangeTrack);
        /// <inheritdoc/>
        protected override AutomationControlType GetAutomationControlTypeCore() => AutomationControlType.Slider;
        public bool IsReadOnly => owner.IsReadOnly || !owner.IsEffectivelyEnabled;
        public double Minimum => end ? Math.Min(Math.Max(owner.Minimum, owner.Maximum), owner.Value.Start + owner.MinimumDistance) : owner.Minimum;
        public double Maximum => end ? Math.Max(owner.Minimum, owner.Maximum) : Math.Max(owner.Minimum, owner.Value.End - owner.MinimumDistance);
        public double Value => end ? owner.Value.End : owner.Value.Start;
        public double SmallChange => owner.Step;
        public double LargeChange => owner.Step * 10;
        public void SetValue(double value)
        {
            if (!double.IsFinite(value) || value < Minimum || value > Maximum) throw new ArgumentOutOfRangeException(nameof(value));
            if (IsReadOnly) return;
            owner._endActive = end; owner.Begin(InputChangeSource.Programmatic); owner.Move(value); owner.Complete();
        }
    }
}

