using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shaunebu.MAUI.WizardManager.Client.ViewModels
{
    public class PreferencesViewModel : BaseViewModel
    {
        public Command NextCommand { get; }
        public Command BackCommand { get; }

        public PreferencesViewModel()
        {
            Wizard.CurrentStep.IsValid = true;
            NextCommand = new Command(async () => await GoNext());
            BackCommand = new Command(async () => await GoBack());
        }

        private async Task GoNext()
        {
            await Wizard.GoToNextAsync();
        }

        private async Task GoBack() => await Wizard.GoToPreviousAsync();
    }
}
