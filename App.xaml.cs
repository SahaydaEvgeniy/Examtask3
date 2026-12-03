using Microsoft.Extensions.DependencyInjection;

namespace Examtask3
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            var shell = new AppShell();
            var window = new Window(shell);
            window.Stopped += (_, _) => SaveCurrentDraft(shell);
            window.Destroying += (_, _) => SaveCurrentDraft(shell);
            return window;
        }

        private static void SaveCurrentDraft(AppShell shell)
        {
            if (shell.CurrentPage is ViewingRequestPage requestPage)
                requestPage.SaveDraft();
        }
    }
}
