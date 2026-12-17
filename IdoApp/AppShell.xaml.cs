using IdoApp.ViewModels;
using IdoApp.Views;

namespace IdoApp
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            BindingContext = AppShellViewModel();
            Routing.RegisterRoute(nameof(), typeof(UsersListPage));
            Routing.RegisterRoute(nameof(UserDetailsPage), typeof(UserDetailsPage));
        }
    }
}
