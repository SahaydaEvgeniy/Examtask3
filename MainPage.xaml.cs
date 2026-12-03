namespace Examtask3;

public partial class MainPage : ContentPage
{
    private const string AddressKey = "search.address";
    private const string PriceKey = "search.maxPrice";
    private static readonly int[] PriceLimits = [0, 15000, 20000, 25000, 30000];

    public MainPage()
    {
        InitializeComponent();
        AddressFilter.Text = Preferences.Default.Get(AddressKey, "");
        PriceFilter.ItemsSource = PriceLimits
            .Select(limit => limit == 0 ? "Будь-яка ціна" : $"До {limit:N0} грн/міс.")
            .ToList();
        PriceFilter.SelectedIndex = Math.Max(0,
            Array.IndexOf(PriceLimits, Preferences.Default.Get(PriceKey, 0)));
        AddressFilter.TextChanged += (_, _) => ApplyFilters();
        PriceFilter.SelectedIndexChanged += (_, _) => ApplyFilters();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        RefreshListings();
    }

    private int MaxPrice => PriceLimits[Math.Max(0, PriceFilter.SelectedIndex)];

    private void ApplyFilters()
    {
        Preferences.Default.Set(AddressKey, AddressFilter.Text ?? "");
        Preferences.Default.Set(PriceKey, MaxPrice);
        RefreshListings();
    }

    private void RefreshListings()
    {
        var address = AddressFilter.Text?.Trim() ?? "";
        var maxPrice = MaxPrice;
        Listings.ItemsSource = Listing.All
            .Where(listing => listing.Address.Contains(address, StringComparison.CurrentCultureIgnoreCase)
                && (maxPrice == 0 || listing.Price <= maxPrice))
            .ToList();
    }

    private async void OnListingSelected(object? sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is not Listing listing)
            return;

        Listings.SelectedItem = null;
        await Shell.Current.GoToAsync(
            $"{nameof(ListingDetailsPage)}?listingId={listing.Id}");
    }
}
