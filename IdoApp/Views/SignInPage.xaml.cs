using IdoApp.Helpers;
using IdoApp.Service;
using IdoApp.ViewModels;

namespace IdoApp.Views;

public partial class SignInPage : ContentPage
{
    public SignInPage()
	{
		InitializeComponent();
        BindingContext = new SignInViewModel(this.Navigation);       
    }  
}