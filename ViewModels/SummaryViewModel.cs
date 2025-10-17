using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shaunebu.MAUI.WizardManager.Client.ViewModels
{
    public class SummaryViewModel : BaseViewModel
    {
        public Command FinishCommand { get; }
        public Command BackCommand { get; }

        public SummaryViewModel()
        {
            Wizard.CurrentStep.IsValid = true;

            FinishCommand = new Command(async () => await Finish());
            BackCommand = new Command(async () => await GoBack());
        }

        private async Task Finish()
        {
            await Wizard.FinishAsync();
        }

        private async Task GoBack() => await Wizard.GoToPreviousAsync();
    }
}
