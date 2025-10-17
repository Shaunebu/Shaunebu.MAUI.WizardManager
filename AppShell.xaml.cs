namespace Shaunebu.MAUI.WizardManager.Client
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            Routing.RegisterRoute(nameof(Views.WelcomePage), typeof(Views.WelcomePage));
            Routing.RegisterRoute(nameof(Views.PreferencesPage), typeof(Views.PreferencesPage));
            Routing.RegisterRoute(nameof(Views.SummaryPage), typeof(Views.SummaryPage));
        }
    }
}
