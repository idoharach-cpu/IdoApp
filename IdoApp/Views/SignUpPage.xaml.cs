using IdoApp.Helpers;
using IdoApp.ViewModel;
using System.Windows.Input;

namespace IdoApp.Views;

public partial class SignUpPage : ContentPage
{
    public SignUpPage()
    {
        InitializeComponent();
        BindingContext = new SignUpViewModel(this.Navigation);
    }
}