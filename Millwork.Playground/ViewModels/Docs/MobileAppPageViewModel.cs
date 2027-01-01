using CommunityToolkit.Mvvm.ComponentModel;
using Millwork.Controls;

namespace Millwork.Playground.ViewModels.Docs;

public enum MobileAppExample
{
    All, NavigationStack, NavigationDrawer, Tabs, Carousel, ActionSheet, SectionedList,
    Chip, SegmentedControl, NumericStepper, SlideToConfirm, OtpField, DateTimeField, TimeField, ToastHost,
}

public partial class MobileAppPageViewModel : ViewModelBase
{
    public MobileAppPageViewModel(MobileAppExample example = MobileAppExample.All)
    {
        Example = example;

        // A focused example opens on the state its figure is about.
        _isDrawerOpen = example == MobileAppExample.NavigationDrawer;
    }

    public MobileAppExample Example { get; }
    public bool ShowAll => Example == MobileAppExample.All;
    public bool ShowNavigationStack => ShowAll || Example == MobileAppExample.NavigationStack;
    public bool ShowNavigationDrawer => ShowAll || Example == MobileAppExample.NavigationDrawer;
    public bool ShowTabs => ShowAll || Example == MobileAppExample.Tabs;
    public bool ShowCarousel => ShowAll || Example == MobileAppExample.Carousel;
    public bool ShowActionSheet => ShowAll || Example == MobileAppExample.ActionSheet;
    public bool ShowSectionedList => ShowAll || Example == MobileAppExample.SectionedList;
    public bool ShowChip => ShowAll || Example == MobileAppExample.Chip;
    public bool ShowSegmentedControl => ShowAll || Example == MobileAppExample.SegmentedControl;
    public TimeSpan SlideHold => TimeSpan.FromMilliseconds(SlideHoldMilliseconds);
    public void RecordPayment() => SlideStatus = $"Paid at {DateTime.Now:t}.";
    public bool ShowSlideToConfirm => ShowAll || Example == MobileAppExample.SlideToConfirm;
    public bool ShowNumericStepper => ShowAll || Example == MobileAppExample.NumericStepper;
    public bool ShowOtpField => ShowAll || Example == MobileAppExample.OtpField;
    public bool ShowDateField => ShowAll || Example == MobileAppExample.DateTimeField;
    public bool ShowTimeField => ShowAll || Example == MobileAppExample.TimeField;
    public bool ShowToastHost => ShowAll || Example == MobileAppExample.ToastHost;

    public string Heading => Example switch
    {
        MobileAppExample.NavigationStack => "Navigation stack", MobileAppExample.NavigationDrawer => "Navigation drawer",
        MobileAppExample.Tabs => "Tabs", MobileAppExample.Carousel => "Carousel",
        MobileAppExample.ActionSheet => "Action sheet", MobileAppExample.SectionedList => "Sectioned list",
        MobileAppExample.Chip => "Chip", MobileAppExample.SegmentedControl => "Segmented control",
        MobileAppExample.NumericStepper => "Numeric field with step buttons", MobileAppExample.SlideToConfirm => "Slide to confirm", MobileAppExample.OtpField => "OTP field",
        MobileAppExample.DateTimeField => "Date and time field", MobileAppExample.TimeField => "Time field", MobileAppExample.ToastHost => "Toast host",
        _ => "App structure and inputs",
    };

    public string[] Ranges { get; } = ["Day", "Week", "Month"];

    [ObservableProperty] private bool _isDrawerOpen;
    [ObservableProperty] private bool _isActionSheetOpen;
    [ObservableProperty] private string _lastAction = "Nothing chosen yet.";
    [ObservableProperty] private string _range = "Week";
    [ObservableProperty] private string _slideStatus = "Not paid yet.";
    [ObservableProperty] private int _slideHoldMilliseconds = 600;
    [ObservableProperty] private bool _carouselArrows = true;
    [ObservableProperty] private bool _carouselAutoPlay;
    [ObservableProperty] private double _guests = 2;
    [ObservableProperty] private double _quantity = 2.5;
    [ObservableProperty] private string _code = "4821";
    [ObservableProperty] private bool _isCodeMasked;
    [ObservableProperty] private DateTimeOffset? _due = new DateTimeOffset(2026, 3, 16, 9, 30, 0, TimeSpan.Zero);
    [ObservableProperty] private TimeSpan? _reminder = new TimeSpan(9, 30, 0);
    [ObservableProperty] private bool _filterUnread = true;
    [ObservableProperty] private bool _filterStarred;
    [ObservableProperty] private bool _isLoadingMore;
    [ObservableProperty] private ChipVariant _chipVariant;
    [ObservableProperty] private ChipShape _chipShape;
    [ObservableProperty] private ControlSize _chipSize = ControlSize.Medium;
    [ObservableProperty] private bool _chipClickable = true;
    [ObservableProperty, NotifyPropertyChangedFor(nameof(ChipRemoveIcon))] private bool _chipCustomRemoveIcon;
    public ChipVariant[] ChipVariants { get; } = Enum.GetValues<ChipVariant>();
    public ChipShape[] ChipShapes { get; } = Enum.GetValues<ChipShape>();
    public ControlSize[] ChipSizes { get; } = Enum.GetValues<ControlSize>();
    public string ChipRemoveIcon => ChipCustomRemoveIcon ? "−" : "×";
    [ObservableProperty] private bool _datesReadOnly;
    [ObservableProperty] private bool _datesUseCalendar = true;
    [ObservableProperty] private bool _datesIncludeTime = true;
    public DateTimeOffset EarliestDate => new(2026, 1, 1, 0, 0, 0, TimeSpan.Zero);
    public DateTimeOffset LatestDate => new(2026, 12, 31, 0, 0, 0, TimeSpan.Zero);
    public Func<DateTimeOffset, bool> WeekendUnavailable { get; } = date => date.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday;
}
