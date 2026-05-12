using Ambulance.AmbulanceDbContext;
using Ambulance.Model;
using Ambulance.View;
using Ambulance.ViewModel.Command;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Text;
using System.Windows;
using System.Windows.Input;

namespace Ambulance.ViewModel
{
    public class PatientRegistrationViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;
        private void OnPropertyChanged(string name)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }

        private AmDbContext context;
        private string _lastName;
        private string _firstName;
        private string _middleName;
        private DateTime _birthDate;
        private string _selectedGender;
        private string _policyNumber;
        private ObservableCollection<string> _genderOptions;

        public string LastName { get { return _lastName; } set { _lastName = value; OnPropertyChanged("LastName"); } }
        public string FirstName { get { return _firstName; } set { _firstName = value; OnPropertyChanged("FirstName"); } }
        public string MiddleName { get { return _middleName; } set { _middleName = value; OnPropertyChanged("MiddleName"); } }
        public DateTime BirthDate { get { return _birthDate; } set { _birthDate = value; OnPropertyChanged("BirthDate"); } }
        public string SelectedGender { get { return _selectedGender; } set { _selectedGender = value; OnPropertyChanged("SelectedGender"); } }
        public string PolicyNumber { get { return _policyNumber; } set { _policyNumber = value; OnPropertyChanged("PolicyNumber"); } }
        public ObservableCollection<string> GenderOptions { get { return _genderOptions; } set { _genderOptions = value; OnPropertyChanged("GenderOptions"); } }

        public ICommand SavePatientCommand { get; set; }
        public ICommand CancelCommand { get; set; }

        public PatientRegistrationViewModel()
        {
            context = new AmDbContext();
            BirthDate = DateTime.Now.AddYears(-30);
            SelectedGender = "М";

            GenderOptions = new ObservableCollection<string>();
            GenderOptions.Add("М");
            GenderOptions.Add("Ж");

            SavePatientCommand = new RelayCommand(OnSavePatient);
            CancelCommand = new RelayCommand(OnCancel);
        }

        private void OnSavePatient(object parameter)
        {
            if (string.IsNullOrEmpty(LastName) || string.IsNullOrEmpty(FirstName))
            {
                MessageBox.Show("Заполните фамилию и имя пациента");
                return;
            }

            Patient newPatient = new Patient();
            newPatient.LastName = LastName.Trim();
            newPatient.FirstName = FirstName.Trim();
            newPatient.MiddleName = MiddleName.Trim();
            newPatient.DateOfBirth = BirthDate;
            newPatient.Gender = SelectedGender;
            newPatient.HealthInsurancePolicyNumber = PolicyNumber.Trim();
            newPatient.MunicipalityIdentificationNumber = 1; // Привязка к первому району по умолчанию

            context.Patients.Add(newPatient);
            context.SaveChanges();

            MessageBox.Show("Пациент успешно зарегистрирован");
            CloseWindowWithResult(true);
        }

        private void OnCancel(object parameter)
        {
            CloseWindowWithResult(false);
        }

        private void CloseWindowWithResult(bool result)
        {
            Window targetWindow = null;
            foreach (Window currentWindow in Application.Current.Windows)
            {
                if (currentWindow is PatientRegistrationWindow)
                {
                    targetWindow = currentWindow;
                    break;
                }
            }
            if (targetWindow != null)
            {
                targetWindow.DialogResult = result;
            }
        }

    }
}
