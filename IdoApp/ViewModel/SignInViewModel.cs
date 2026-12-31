using CommunityToolkit.Mvvm.ComponentModel;
using IdoApp.Helpers;
using IdoApp.Service;
using IdoApp.Views;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;


namespace IdoApp.ViewModels
{
    public class SignInViewModel : ObservableObject
    {
        private string? _togglePasswordButtonText;
        private string? _userName;
        private string? _password;
        private bool _entryAsPassword;
        private bool _isMessageLableVisible;
        private string _signInMessageColor;
        private string? _messageText;
        private Color? _messageColor;
        private DBMokup? _dBMokup;

        public string TogglePasswordButtonText
        {
            get => _togglePasswordButtonText!;
            set
            {
                if (_togglePasswordButtonText != value)
                {
                    _togglePasswordButtonText = value;
                    OnPropertyChanged(nameof(TogglePasswordButtonText));
                }
            }
        }  
        public bool IsMessageLableVisible
        {
            get => _isMessageLableVisible;
            set
            {
                if (_isMessageLableVisible != value)
                {
                    _isMessageLableVisible = value;
                    OnPropertyChanged(nameof(IsMessageLableVisible));
                }
            }
        }

        public string SignInMessageColor
        {
            get => _signInMessageColor;
            set
            {
                if (value != _signInMessageColor)
                {
                    _signInMessageColor = value;
                    OnPropertyChanged(nameof(SignInMessageColor));
                }

            }
        }

        public string UserName
        {
            get => _userName!;
            set
            {
                if (_userName != value)
                {
                    _userName = value;
                    OnPropertyChanged(nameof(UserName));
                    //OnPropertyChanged(nameof(IsSignInButtonEnabled));
                    (SignInCommand as Command)!.ChangeCanExecute();
                }
            }
        }
        public string UserPassword
        {
            get => _password!;
            set
            {
                if (_password != value)
                {
                    _password = value;
                    OnPropertyChanged(nameof(UserPassword));
                    //OnPropertyChanged(nameof(IsSignInButtonEnabled));
                    (SignInCommand as Command)!.ChangeCanExecute();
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
                    OnPropertyChanged(nameof(EntryAsPassword));
                }
            }
        }
        public string MessageText
        {
            get => _messageText;
            set
            {
                if (_messageText != value)
                {
                    _messageText = value;
                    OnPropertyChanged(nameof(MessageText));
                }
            }
        }
        public Color MessageColor
        {
            get => _messageColor;
            set
            {
                if (_messageColor != value)
                {
                    _messageColor = value;
                    OnPropertyChanged(nameof(MessageColor));
                }
            }
        }
        private INavigation _navigation;

        // Commands
        public ICommand ShowPasswordCommand { get; }
        public ICommand SignInCommand { get; }
        public ICommand NavigateToSignUpCommand { get; }

        public SignInViewModel(INavigation navigation)
        {
            //ShowPasswordCommand = new Command(OnTugglePasswordButtonClicked);

            //Using a lambda expression to define the command action
            ShowPasswordCommand = new Command(() => 
            {
                if (EntryAsPassword)
                    TogglePasswordButtonText = FontHelper.CLOSED_EYE_ICON;
                else
                    TogglePasswordButtonText = FontHelper.OPEN_EYE_ICON;
                EntryAsPassword = !EntryAsPassword;
            });
            SignInCommand = new Command(OnSignInButtonClicked, CanSignIn);
            NavigateToSignUpCommand = new Command(NavigateToSignUp);

            TogglePasswordButtonText = FontHelper.OPEN_EYE_ICON;

            EntryAsPassword = true;
            _dBMokup = new DBMokup();
            _navigation = navigation;

            if ((App.Current as App)!.IsDebugMode==true)
            {
                UserName = "admin@mail.com";
                UserPassword = "123456";
            }
        }

        void OnSignInButtonClicked()
        {
            // זיהוי משתשמש לפי שם משתמש וסיסמה
            if (_dBMokup!.IsExist(UserName, UserPassword))
            {
                //Update the current user in the app's state
                (App.Current as App)!.CurrentUser = _dBMokup.GetUserByEmail(UserName);

                //Navigate to the main page
                Application.Current.Windows[0].Page = new AppShell();             
            }
            else
            {
                MessageText = MessagesHelper.SIGNINERRORMESSAGE;
                MessageColor = Colors.Red;
                //DisplayAlert("Error", "Invalid username or password.", "OK");
                IsMessageLableVisible = true;
            }
        }
        private bool CanSignIn()
        {
            return !(string.IsNullOrEmpty(UserName) || string.IsNullOrEmpty(UserPassword));
        }
        private async void NavigateToSignUp()
        {
            await _navigation.PushAsync(new SignUpPage());
        }
    }
}
