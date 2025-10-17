using Shaunebu.MAUI.WizardManager.Client.ViewModels;
using Shaunebu.MAUI.WizardManager.Services;
using Microsoft.Maui.Controls;

namespace Shaunebu.MAUI.WizardManager.Client.Views;

public partial class WizardHostPage : ContentPage
{
    private readonly Services.WizardManager _wizard;

    public Command GoNextCommand { get; }
    public Command GoPreviousCommand { get; }
    public Command FinishCommand { get; }

    public WizardHostPage()
    {
        InitializeComponent();

        // Initialize WizardManager
        _wizard = new Services.WizardManager()
            .AddStep<WelcomePage, WelcomeViewModel>("Welcome", "Welcome to the setup wizard")
            .AddStep<PreferencesPage, PreferencesViewModel>("Preferences", "Configure your preferences")
            .AddStep<SummaryPage, SummaryViewModel>("Summary", "Confirm your settings")
            .OnFinish(async () =>
            {
                await DisplayAlert("Done", "Wizard completed successfully!", "OK");
                await Shell.Current.GoToAsync("///MainPage");
            })
            .OnCancel(() =>
            {
                DisplayAlert("Canceled", "Wizard canceled", "OK");
            });

        // Inject the placeholder container
        _wizard.StepContainer = StepContainer;

        // Set binding context to the wizard itself
        BindingContext = _wizard;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        _wizard.Start(); // Start wizard flow
    }
}
