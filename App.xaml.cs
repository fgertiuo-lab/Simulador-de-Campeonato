using Microsoft.Extensions.DependencyInjection;
using MauiApp2.Pages;
namespace MauiApp2
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            
        }


        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new NavigationPage(new TeamSetupPage()));
        }
    }
}