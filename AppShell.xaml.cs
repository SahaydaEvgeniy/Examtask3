namespace Examtask3
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            Routing.RegisterRoute(nameof(ListingDetailsPage), typeof(ListingDetailsPage));
            Routing.RegisterRoute(nameof(ViewingRequestPage), typeof(ViewingRequestPage));
        }
    }
}
