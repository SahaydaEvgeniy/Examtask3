namespace Examtask3;

public class ListingDetailsPage : ContentPage, IQueryAttributable
{
    private readonly Label address = new() { FontAttributes = FontAttributes.Bold, FontSize = 22 };
    private readonly Label summary = new();
    private readonly Label description = new();
    private readonly Image photo = new() { Aspect = Aspect.AspectFill, HeightRequest = 240 };
    private readonly Button request = new() { Text = "Подати заявку", IsEnabled = false };
    private Listing? listing;

    public ListingDetailsPage()
    {
        Title = "Деталі оголошення";
        var back = new Button { Text = "Назад до списку" };
        back.Clicked += async (_, _) => await Shell.Current.GoToAsync("..");
        request.Clicked += OpenRequest;

        Content = new ScrollView
        {
            Content = new VerticalStackLayout
            {
                Padding = 16,
                Spacing = 12,
                Children = { address, summary, photo, description, request, back }
            }
        };
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        listing = query.TryGetValue("listingId", out var value)
            && int.TryParse(value?.ToString(), out var id)
            ? Listing.Find(id)
            : null;

        address.Text = listing?.Address ?? "Оголошення не знайдено";
        summary.Text = listing is null ? "" : $"{listing.Price:N0} грн/міс. · {listing.Area} м²";
        description.Text = listing?.Description ?? "";
        photo.Source = listing is null ? null : ImageSource.FromUri(new Uri(listing.PhotoUrl));
        photo.IsVisible = listing is not null;
        request.IsEnabled = listing is not null;
    }

    private async void OpenRequest(object? sender, EventArgs e)
    {
        if (listing is null)
            return;

        await Shell.Current.GoToAsync(
            $"{nameof(ViewingRequestPage)}?listingId={listing.Id}");
    }
}
