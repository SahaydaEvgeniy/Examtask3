# Каталог нерухомості

Практичне завдання №3 екзаменаційного білета №23. Застосунок на C# і .NET MAUI для перегляду оголошень про оренду.

## 1. Структура AppShell і реєстрація маршрутів

`AppShell` визначає навігацію застосунку. У [AppShell.xaml](AppShell.xaml) елемент `TabBar` містить три вкладки. Кожен `ShellContent` задає назву вкладки, сторінку через `ContentTemplate` та її маршрут через `Route`. Першою відкривається вкладка «Пошук».

```xml
<TabBar>
    <ShellContent
        Title="Пошук"
        ContentTemplate="{DataTemplate local:MainPage}"
        Route="Search" />
    <ShellContent
        Title="Обране"
        ContentTemplate="{DataTemplate local:FavoritesPage}"
        Route="Favorites" />
    <ShellContent
        Title="Профіль"
        ContentTemplate="{DataTemplate local:ProfilePage}"
        Route="Profile" />
</TabBar>
```

Сторінки деталей оголошення (`ListingDetailsPage`) і заявки на перегляд (`ViewingRequestPage`) відкриваються поверх поточної вкладки. Їхні маршрути реєструються після `InitializeComponent()` у конструкторі [AppShell.xaml.cs](AppShell.xaml.cs). Вираз `nameof` задає ім’я маршруту за назвою класу сторінки.

```csharp
public AppShell()
{
    InitializeComponent();
    Routing.RegisterRoute(nameof(ListingDetailsPage), typeof(ListingDetailsPage));
    Routing.RegisterRoute(nameof(ViewingRequestPage), typeof(ViewingRequestPage));
}
```

Зі списку відкриваються деталі, а з деталей — форма заявки. Обидва переходи виконуються через `Shell.Current.GoToAsync` і передають ідентифікатор оголошення в параметрі `listingId`. Повернення через `GoToAsync("..")` відкриває попередню сторінку.
