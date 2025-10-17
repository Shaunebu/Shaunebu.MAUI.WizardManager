using Shaunebu.MAUI.WizardManager.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shaunebu.MAUI.WizardManager.Client.ViewModels
{
    public class WelcomeViewModel : BaseViewModel
    {

        public Command NextCommand { get; }

        public WelcomeViewModel()
        {
            NextCommand = new Command(async () => await GoNext());

            Wizard.CurrentStep.IsValid = true;
        }

        private async Task GoNext()
        {
            await Wizard.GoToNextAsync();
        }
    }
}
