using IdoApp.Model;
using IdoApp.Views;

namespace IdoApp
{
    public partial class App : Application
    {
        public AppUser CurrentUser { get; set; }
        public bool IsDebugMode { get; set; } = true;


        public App()
        {
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            var navPage = new NavigationPage(new SignInPage());
            return new Window(navPage);
        }
    }
}