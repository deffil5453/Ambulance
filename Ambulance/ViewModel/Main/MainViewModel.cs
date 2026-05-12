using Ambulance.View;
using Ambulance.View.Main;
using Ambulance.ViewModel.Command;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using System.Windows;
using System.Windows.Input;

namespace Ambulance.ViewModel.Main
{
    public class MainViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        private void OnPropertyChanged(string name)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }

        private string _userName;
        private bool _isAdmin;
        private object _currentView;

        public string UserName
        {
            get { return _userName; }
            set { _userName = value; OnPropertyChanged("UserName"); }
        }

        public bool IsAdmin
        {
            get { return _isAdmin; }
            set { _isAdmin = value; OnPropertyChanged("IsAdmin"); }
        }

        public object CurrentView
        {
            get { return _currentView; }
            set { _currentView = value; OnPropertyChanged("CurrentView"); }
        }

        public ICommand ShowVisitRegistrationCommand { get; set; }
        public ICommand ShowVisitListCommand { get; set; }
        public ICommand ShowAdminPanelCommand { get; set; }
        public ICommand LogoutCommand { get; set; }
        public ICommand ShowStatisticsCommand { get; set; }
        public MainViewModel(string loggedInUserName, bool isAdmin)
        {
            _userName = loggedInUserName;
            _isAdmin = isAdmin;

            ShowVisitRegistrationCommand = new RelayCommand(OnShowVisitRegistration);
            ShowVisitListCommand = new RelayCommand(OnShowVisitList);
            ShowAdminPanelCommand = new RelayCommand(OnShowAdminPanel);
            ShowStatisticsCommand = new RelayCommand(OnShowStatistics);
            LogoutCommand = new RelayCommand(OnLogout);

            OnShowVisitRegistration(null);
        }

        private void OnShowVisitRegistration(object parameter)
        {
            var registrationWindow = new VisitRegistrationWindow();
            registrationWindow.DataContext = new VisitRegistrationViewModel();

            bool? result = registrationWindow.ShowDialog();

            if (result == true)
            {
                // Здесь можно обновить список обращений или показать уведомление
                MessageBox.Show("Данные сохранены и будут учтены в отчётах");
            }
        }

        private void OnShowVisitList(object parameter)
        {
            CurrentView = new VisitListViewModel();
        }
        private void OnShowStatistics(object parameter)
        {
            CurrentView = new StatisticsViewModel();
        }
        private void OnShowAdminPanel(object parameter)
        {
            CurrentView = new AdminReferenceViewModel(_isAdmin);
        }

        private void OnLogout(object parameter)
        {
            LoginWindow loginWindow = new LoginWindow();
            loginWindow.DataContext = new LoginViewModel();
            loginWindow.Show();

            Window windowToClose = null;
            foreach (Window currentWindow in Application.Current.Windows)
            {
                if (currentWindow is MainWindow)
                {
                    windowToClose = currentWindow;
                    break;
                }
            }
            if (windowToClose != null)
            {
                windowToClose.Close();
            }
        }


    }
}
