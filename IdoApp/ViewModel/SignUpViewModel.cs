using IdoApp.Helpers;
using IdoApp.ViewModels;
using IdoApp.Model;
using IdoApp.Views;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using IdoApp.Service;
using CommunityToolkit.Mvvm.ComponentModel;


namespace IdoApp.ViewModel
{
    public class SignUpViewModel : ObservableObject
    {
        private string? _firstName;
        private string? _lastName;
        private string? _email;
        private string? _password;
        private string? _mobile;
        private bool _entryAsPassword;
        private string? _passwordIconCode;
        private INavigation _navigation;
        private AppUser? _user;
        private DBMokup? _dB = new DBMokup();

        public string? FirstName
        {
            get => _firstName;
            set
            {
                if (_firstName != value)
                {
                    _firstName = value;
                    OnPropertyChanged();
                    (SignUpCommand as Command)?.ChangeCanExecute();
                }
            }
        }
        public string? LastName
        {
            get => _lastName;
            set
            {
                if (_lastName != value)
                {
                    _lastName = value;
                    OnPropertyChanged();
                    (SignUpCommand as Command)?.ChangeCanExecute();
                }
            }
        }
        public string? UserEmail
        {
            get => _email;
            set
            {
                if (_email != value)
                {
                    _email = value;
                    OnPropertyChanged();
                    (SignUpCommand as Command)?.ChangeCanExecute();
                }
            }
        }
        public string? UserPassword
        {
            get => _password;
            set
            {
                if (_password != value)
                {
                    _password = value;
                    OnPropertyChanged();
                    (SignUpCommand as Command)?.ChangeCanExecute();
                }
            }
        }
        public string? Mobile
        {
            get => _mobile;
            set
            {
                if (_mobile != value)
                {
                    _mobile = value;
                    OnPropertyChanged();
                    (SignUpCommand as Command)?.ChangeCanExecute();
                }
            }
        }
        public bool EntryAsPassword
        {
            get => _entryAsPassword;
            set
            {
                if (_entryAsPassword != value)
                {
                    _entryAsPassword = value;
                    OnPropertyChanged();
                }
            }
        }
        public string? PasswordIconCode
        {
            get => _passwordIconCode;
            set
            {
                if (_passwordIconCode != value)
                {
                    _passwordIconCode = value;
                    OnPropertyChanged();
                }
            }
        }

        public ICommand ShowPasswordCommand { get; }
        public ICommand SignUpCommand { get; }
        public ICommand NavigateToSignInCommand { get; }

        public SignUpViewModel(INavigation navigation)
        {
            EntryAsPassword = true;
            PasswordIconCode = FontHelper.CLOSED_EYE_ICON;
            ShowPasswordCommand = new Command(TogglePasswordButton);
            SignUpCommand = new Command(SignUp, Validate);
            NavigateToSignInCommand = new Command(NavigateToSignIn);

            _navigation = navigation;

            if ((App.Current as App)!.IsDebugMode == true)
            {
                FirstName = "Amigo";
                LastName = "Cartel";
                UserEmail = "admin@mail.com";
                UserPassword = "123456";
                Mobile = "0526655423";
            }
        }

        private void TogglePasswordButton()
        {           
            PasswordIconCode = EntryAsPassword
                ? FontHelper.CLOSED_EYE_ICON
                : FontHelper.OPEN_EYE_ICON;

            EntryAsPassword = !EntryAsPassword;
        }

        private bool Validate()
        {
            var fnameOK = !string.IsNullOrEmpty(FirstName);
            var lnameOK = !string.IsNullOrEmpty(LastName);
            var emailOK = !string.IsNullOrEmpty(UserEmail);
            var passOK = string.IsNullOrEmpty(UserPassword) ? false : UserPassword.Length > 5;
            var mobileOK = string.IsNullOrEmpty(Mobile) ? false : Mobile.Length == 10;

            return fnameOK && lnameOK && emailOK && passOK && mobileOK;
        }


        private async void SignUp()
        {
            _user = new AppUser
            {
                //Id = new Random().Next( 1, 1000 ),
                FirstName = this.FirstName,
                LastName = this.LastName,
                UserEmail = this.UserEmail,
                UserPassword = this.UserPassword,
                UserMobile = this.Mobile
            };
            //Insert the new user into the database
            _dB!.AddUser(_user);
            //Update the CurrentUser in the App class with the newly created user
            (App.Current as App)!.CurrentUser = _user;
            //Go to main page after successful registration
            Application.Current.Windows[0].Page = new AppShell();
        }

        private async void NavigateToSignIn()
        {
            await _navigation.PopAsync();
        }
    }
}
