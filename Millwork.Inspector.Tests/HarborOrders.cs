using System.Collections.ObjectModel;
using System.ComponentModel;

// The state behind the small order screen the documentation pictures inspect. Its own namespace,
// because the Inspector shows full type names.
namespace Harbor.Orders;

internal sealed class Customer
{
    public string Name { get; set; } = "Ada Lovelace";
    public string Email { get; set; } = "ada@example.com";
    public bool IsMember { get; set; } = true;
    public int Orders { get; set; } = 14;
}

internal sealed class OrderViewModel : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;
    private bool _termsAccepted;
    private string _note = "Leave at the side door";
    public string Reference { get; set; } = "HB-2041";
    public Customer Customer { get; } = new();
    public ObservableCollection<string> Lines { get; } = ["Rope, 20 m", "Deck brush", "Lantern"];
    public decimal Total { get; set; } = 148.50m;
    public string Note { get => _note; set { _note = value; Raise(nameof(Note)); } }
    public bool TermsAccepted { get => _termsAccepted; set { _termsAccepted = value; Raise(nameof(TermsAccepted)); Raise(nameof(CanPlaceOrder)); } }
    public bool CanPlaceOrder => TermsAccepted;
    private void Raise(string name) => PropertyChanged?.Invoke(this, new(name));
}
