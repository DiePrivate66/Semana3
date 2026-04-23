using Microsoft.Extensions.DependencyInjection;

namespace Semana3
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            // Set the RegistroPage as the startup page instead of the Shell
            return new Window(new views.RegistroPage());
        }
    }
}