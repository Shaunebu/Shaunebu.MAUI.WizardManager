# Shaunebu.MAUI.WizardManager

A lightweight, **MVVM-friendly wizard manager** for .NET MAUI applications.  
Easily create **multi-step setup flows** with full control over navigation, validation, and UI content.  


---


![NuGet Version](https://img.shields.io/nuget/v/Shaunebu.MAUI.WizardManager?color=blue&label=NuGet)

![NET Support](https://img.shields.io/badge/.NET%20MAUI-%3E%3D%209.0-blueviolet) [![Support](https://img.shields.io/badge/support-buy%20me%20a%20coffee-FFDD00)](https://buymeacoffee.com/jcz65te)



## ✨ Quick Features

- 🏗 **Fluent Step Definition** – Add all your wizard steps in just a few lines of code.  
- 🧩 **MVVM Ready** – Each step can have its own ViewModel with full data-binding support.  
- 🔄 **Automatic Navigation** – Built-in `Next`, `Previous`, and `Finish` commands.  
- ✅ **Step Validation** – Use `CanProceed` to control navigation per step.  
- 📄 **Single-Page Mode** – Show all steps inside a single `ContentView` placeholder.  
- 📊 **Progress Tracking** – Optional progress bar that updates automatically as you move through steps.  
- 🎨 **Customizable UI** – Each step can have a fully custom view and layout.  
- ⚡ **Lightweight** – Pure .NET MAUI, no extra dependencies.  
- ⏳ **Auto State Updates** – Titles, descriptions, and button states refresh automatically.  
- 📝 **Finish & Cancel Callbacks** – Simple `OnFinish` and `OnCancel` actions for clean workflow.  
- 💡 **Flexible** – Use as multi-page wizard or single-page wizard with placeholders.  

## Features

- Define **wizard steps** with strongly typed **View + ViewModel** pairs.
- **Fluent API** for adding steps, finish and cancel actions.
- Built-in **Next, Previous, Finish, and Cancel commands**.
- Supports **single-page content hosting** or **full-page navigation**.
- Automatic **step validation** and **conditional navigation**.
- **Bindable properties** for `Title`, `Description`, `CanGoNext`, `CanGoPrevious`, `CanFinish`.
- Optional **progress bar integration**.
- Lightweight, **no external dependencies**.

---

## Installation

Install via NuGet:

```bash
dotnet add package Shaunebu.MAUI.WizardManager
```

Or via Visual Studio Package Manager:

```bash
Install-Package Shaunebu.MAUI.WizardManager
```

Quick Start
-----------

### 1. Create a Wizard Host Page

```csharp
using Shaunebu.MAUI.WizardManager.Client.Views;
using Shaunebu.MAUI.WizardManager.Services;

public partial class WizardHostPage : ContentPage
{
    private readonly WizardManager _wizard;

    public WizardHostPage()
    {
        InitializeComponent();

        _wizard = new WizardManager()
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

        _wizard.StepContainer = StepContainer; // ContentView placeholder
        BindingContext = _wizard;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        _wizard.Start();
    }
}
```


* * *

### 2. Create Wizard Steps

#### **WelcomePage.xaml**

```xml
<ContentPage xmlns="http://schemas.microsoft.com/dotnet/2021/maui"
             x:Class="Shaunebu.MAUI.WizardManager.Client.Views.WelcomePage"
             BackgroundColor="White">
    <StackLayout Padding="30" Spacing="25" VerticalOptions="Center">
        <Label Text="Welcome!" FontSize="28" FontAttributes="Bold" HorizontalOptions="Center"/>
        <Label Text="This wizard will guide you through setup." FontSize="16" HorizontalTextAlignment="Center"/>
    </StackLayout>
</ContentPage>
```

#### **PreferencesPage.xaml**

```xml
<ContentPage xmlns="http://schemas.microsoft.com/dotnet/2021/maui"
             x:Class="Shaunebu.MAUI.WizardManager.Client.Views.PreferencesPage"
             BackgroundColor="White">
    <StackLayout Padding="30" Spacing="25">
        <Label Text="Your Preferences" FontSize="28" FontAttributes="Bold"/>
        <StackLayout Spacing="15">
            <Label Text="Enable notifications"/>
            <Switch IsToggled="{Binding EnableNotifications}"/>
        </StackLayout>
    </StackLayout>
</ContentPage>
```

#### **SummaryPage.xaml**

```xml
<ContentPage xmlns="http://schemas.microsoft.com/dotnet/2021/maui"
             x:Class="Shaunebu.MAUI.WizardManager.Client.Views.SummaryPage"
             BackgroundColor="White">
    <StackLayout Padding="30" Spacing="25">
        <Label Text="Summary" FontSize="28" FontAttributes="Bold"/>
        <Label Text="Review your settings before finishing." FontSize="16"/>
    </StackLayout>
</ContentPage>
```

* * *

### 3. Bind Navigation Buttons

```xml
<Button Command="{Binding GoPreviousCommand}" Text="Previous" IsVisible="{Binding CanGoPrevious}" />
<Button Command="{Binding FinishCommand}" Text="Finish" IsVisible="{Binding CanFinish}" />
<Button Command="{Binding GoNextCommand}" Text="Next" IsVisible="{Binding CanGoNext}" />
```

* * *

Advanced Features
-----------------
## Advantages 🚀

| Feature / Advantage                       | Description                                                                                  |
|-------------------------------------------|----------------------------------------------------------------------------------------------|
| **✨ Easy to Use**                         | Simple fluent API to define steps, finish, and cancel actions without boilerplate.          |
| **🧩 MVVM-Friendly**                       | Fully supports binding to ViewModels for each step.                                         |
| **📄 Single-Page or Multi-Page Support**   | Steps can be displayed in a single `ContentView` or via full-page navigation.               |
| **✅ Step Validation**                      | Conditional navigation and validation before proceeding to the next step.                   |
| **🎛️ Automatic Commands**                  | Built-in `Next`, `Previous`, and `Finish` commands ready to bind to UI buttons.             |
| **📊 Dynamic UI Updates**                   | Automatically updates `Title`, `Description`, `CanGoNext`, `CanGoPrevious`, `CanFinish`.    |
| **🎨 Customizable Steps**                   | Each step can have a unique View + ViewModel pairing for complete flexibility.              |
| **⚡ Lightweight**                          | No external dependencies; works out of the box with .NET MAUI.                               |
| **⏳ Progress Tracking**                     | Optional progress bar integration for enhanced UX.                                           |
| **🔧 Reusable & Extensible**                | Easily integrate in any MAUI project and extend functionality with custom logic.            |


## Shaunebu.MAUI.WizardManager vs Manual Wizard 🆚

| Feature / Aspect                       | Shaunebu.MAUI.WizardManager ✅           | Manual Wizard ❌                                  |
|----------------------------------------|----------------------------------------|-------------------------------------------------|
| **🚀 Rapid Setup**                      | Add steps with fluent API in one line  | Requires multiple pages, navigation logic, and event wiring manually |
| **🧩 MVVM Support**                      | Fully supports binding ViewModels per step | Manual bindings per page, repetitive code      |
| **✅ Built-in Navigation**               | `Next`, `Previous`, `Finish` commands automatically available | You must implement commands and update UI manually |
| **📄 Single-Page Mode**                  | Steps can be displayed in one placeholder `ContentView` | Each step usually requires a separate page or complex frame swapping |
| **🔧 Validation & Conditional Logic**    | Supports `CanProceed` and step validation automatically | Must manually check validity and enable/disable buttons |
| **📊 Progress Tracking**                 | Optional progress bar support included | Must implement progress tracking manually      |
| **🎨 Customizable UI**                   | Each step can have its own View + ViewModel | Customization requires boilerplate for each page |
| **⚡ Lightweight & No Extra Dependencies** | Pure .NET MAUI, no third-party libs   | Depends on your implementation; can become bulky |
| **⏳ Automatic State Updates**           | Updates `Title`, `Description`, and button states automatically | Requires manual property updates and notification |
| **📝 Finish & Cancel Actions**           | Simple `OnFinish` / `OnCancel` callbacks | Must manually define actions and wire events  |


*   **Validation per step**:
    

```csharp
CurrentStep.CanProceed = () => ViewModel.IsValid;
```

*   **Progress bar integration** (optional):
    

```chsarp
<ProgressBar Progress="{Binding CurrentStepIndex, Converter={StaticResource StepToProgressConverter}}" />
```

*   **Single-page hosting**: All steps rendered inside a single `ContentView`.
