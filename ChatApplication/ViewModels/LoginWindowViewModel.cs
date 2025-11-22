using System;
using System.Windows.Input;
using CommunityToolkit.Mvvm.Input;

namespace ChatApplication.ViewModels;

public class LoginWindowViewModel : ViewModelBase
{
    private IServiceProvider _serviceProvider;

    public LoginWindowViewModel(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;

        ConnectButtonOnClick = new RelayCommand(ConnectButtonOnClickHandler);
    }

    public ICommand ConnectButtonOnClick { get; }

    public void ConnectButtonOnClickHandler()
    {
        
    }
}