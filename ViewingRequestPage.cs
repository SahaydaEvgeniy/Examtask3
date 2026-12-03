namespace Examtask3;

public class ViewingRequestPage : ContentPage, IQueryAttributable
{
    private readonly Label address = new() { FontAttributes = FontAttributes.Bold };
    private readonly Entry name = new() { Placeholder = "Ваше ім’я" };
    private readonly Entry phone = new() { Placeholder = "Телефон", Keyboard = Keyboard.Telephone };
    private readonly Editor comment = new() { Placeholder = "Зручний час або побажання", AutoSize = EditorAutoSizeOption.TextChanges };
    private readonly VerticalStackLayout form = new() { Spacing = 8, IsVisible = false };
    private int? listingId;

    public ViewingRequestPage()
    {
        Title = "Заявка на перегляд";
        var back = new Button { Text = "Назад до деталей" };
        back.Clicked += async (_, _) => await Shell.Current.GoToAsync("..");
        form.Children.Add(new Label { Text = "Ім’я" });
        form.Children.Add(name);
        form.Children.Add(new Label { Text = "Телефон" });
        form.Children.Add(phone);
        form.Children.Add(new Label { Text = "Коментар" });
        form.Children.Add(comment);
        Content = new ScrollView
        {
            Content = new VerticalStackLayout
            {
                Padding = 16,
                Spacing = 12,
                Children = { address, form, back }
            }
        };
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        var listing = query.TryGetValue("listingId", out var value)
            && int.TryParse(value?.ToString(), out var id)
            ? Listing.Find(id)
            : null;

        address.Text = listing?.Address ?? "Оголошення не знайдено";
        form.IsVisible = listing is not null;
        if (listingId == listing?.Id)
            return;

        SaveDraft();
        listingId = listing?.Id;
        if (listingId is int currentId)
        {
            var prefix = $"viewing.{currentId}.";
            name.Text = Preferences.Default.Get(prefix + "name", "");
            phone.Text = Preferences.Default.Get(prefix + "phone", "");
            comment.Text = Preferences.Default.Get(prefix + "comment", "");
        }
    }

    protected override void OnDisappearing()
    {
        SaveDraft();
        base.OnDisappearing();
    }

    public void SaveDraft()
    {
        if (listingId is not int currentId)
            return;

        var prefix = $"viewing.{currentId}.";
        Preferences.Default.Set(prefix + "name", name.Text ?? "");
        Preferences.Default.Set(prefix + "phone", phone.Text ?? "");
        Preferences.Default.Set(prefix + "comment", comment.Text ?? "");
    }
}
