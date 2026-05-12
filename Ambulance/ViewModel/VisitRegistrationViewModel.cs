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
    public class VisitRegistrationViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        private void OnPropertyChanged(string name)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }

        private AmDbContext context;
        private DateTime _visitDate;
        private string _complaints;
        private string _selectedVisitType;
        private bool _isFirstTimeDetected;
        private ObservableCollection<Patient> _patients;
        private Patient _selectedPatient;
        private ObservableCollection<MedicalFacility> _facilities;
        private MedicalFacility _selectedFacility;
        private ObservableCollection<Doctor> _doctors;
        private Doctor _selectedDoctor;
        private ObservableCollection<Disease> _diseases;
        private Disease _selectedDisease;
        private ObservableCollection<string> _visitTypeOptions;

        public DateTime VisitDate
        {
            get { return _visitDate; }
            set { _visitDate = value; OnPropertyChanged("VisitDate"); }
        }

        public string Complaints
        {
            get { return _complaints; }
            set { _complaints = value; OnPropertyChanged("Complaints"); }
        }

        public string SelectedVisitType
        {
            get { return _selectedVisitType; }
            set { _selectedVisitType = value; OnPropertyChanged("SelectedVisitType"); }
        }

        public bool IsFirstTimeDetected
        {
            get { return _isFirstTimeDetected; }
            set { _isFirstTimeDetected = value; OnPropertyChanged("IsFirstTimeDetected"); }
        }

        public ObservableCollection<Patient> Patients
        {
            get { return _patients; }
            set { _patients = value; OnPropertyChanged("Patients"); }
        }

        public Patient SelectedPatient
        {
            get { return _selectedPatient; }
            set { _selectedPatient = value; OnPropertyChanged("SelectedPatient"); }
        }

        public ObservableCollection<MedicalFacility> Facilities
        {
            get { return _facilities; }
            set { _facilities = value; OnPropertyChanged("Facilities"); }
        }

        public MedicalFacility SelectedFacility
        {
            get { return _selectedFacility; }
            set { _selectedFacility = value; OnPropertyChanged("SelectedFacility"); }
        }

        public ObservableCollection<Doctor> Doctors
        {
            get { return _doctors; }
            set { _doctors = value; OnPropertyChanged("Doctors"); }
        }

        public Doctor SelectedDoctor
        {
            get { return _selectedDoctor; }
            set { _selectedDoctor = value; OnPropertyChanged("SelectedDoctor"); }
        }

        public ObservableCollection<Disease> Diseases
        {
            get { return _diseases; }
            set { _diseases = value; OnPropertyChanged("Diseases"); }
        }

        public Disease SelectedDisease
        {
            get { return _selectedDisease; }
            set { _selectedDisease = value; OnPropertyChanged("SelectedDisease"); }
        }

        public ObservableCollection<string> VisitTypeOptions
        {
            get { return _visitTypeOptions; }
            set { _visitTypeOptions = value; OnPropertyChanged("VisitTypeOptions"); }
        }

        public ICommand SaveVisitCommand { get; set; }
        public ICommand CancelCommand { get; set; }

        public VisitRegistrationViewModel()
        {
            context = new AmDbContext();
            VisitDate = DateTime.Today;
            SelectedVisitType = "Первичное";
            IsFirstTimeDetected = true;

            VisitTypeOptions = new ObservableCollection<string>();
            VisitTypeOptions.Add("Первичное");
            VisitTypeOptions.Add("Повторное");
            VisitTypeOptions.Add("Экстренное");
            VisitTypeOptions.Add("Профилактическое");

            LoadReferenceData();

            SaveVisitCommand = new RelayCommand(OnSaveVisit);
            CancelCommand = new RelayCommand(OnCancel);
        }

        private void LoadReferenceData()
        {
            // Загружаем справочники в память один раз при открытии окна
            // ToList() выполняет SQL-запрос и возвращает готовую коллекцию
            Patients = new ObservableCollection<Patient>(context.Patients.ToList());
            Facilities = new ObservableCollection<MedicalFacility>(context.MedicalFacilities.ToList());
            Doctors = new ObservableCollection<Doctor>(context.Doctors.ToList());
            Diseases = new ObservableCollection<Disease>(context.Diseases.ToList());
        }

        private void OnSaveVisit(object parameter)
        {
            if (SelectedPatient == null)
            {
                MessageBox.Show("Необходимо выбрать пациента");
                return;
            }
            if (SelectedFacility == null)
            {
                MessageBox.Show("Необходимо выбрать медицинское учреждение");
                return;
            }
            if (SelectedDoctor == null)
            {
                MessageBox.Show("Необходимо выбрать врача");
                return;
            }
            if (SelectedDisease == null)
            {
                MessageBox.Show("Необходимо выбрать диагноз");
                return;
            }
            

            try
            {
                // 1. Создаём объект обращения
                Visit newVisit = new Visit();
                newVisit.VisitDate = VisitDate;
                newVisit.PatientIdentificationNumber = SelectedPatient.IdentificationNumber;
                newVisit.DoctorIdentificationNumber = SelectedDoctor.IdentificationNumber;
                newVisit.MedicalFacilityIdentificationNumber = SelectedFacility.IdentificationNumber;
                newVisit.VisitType = SelectedVisitType;
                if (Complaints == null)
                {
                    newVisit.PatientComplaints = "Нет";                    
                }
                else
                {
                    newVisit.PatientComplaints = Complaints;
                }
                // 2. Создаём запись диагноза
                DiagnosisRecord newDiagnosis = new DiagnosisRecord();
                newDiagnosis.DiseaseInternationalClassificationCode = SelectedDisease.InternationalClassificationCode;
                newDiagnosis.DiagnosisType = "Основной";
                newDiagnosis.IsFirstTimeDetected = IsFirstTimeDetected;

                // 3. Привязываем диагноз к обращению через навигационное свойство
                newVisit.DiagnosisRecords = new List<DiagnosisRecord>();
                newVisit.DiagnosisRecords.Add(newDiagnosis);

                // 4. Добавляем в контекст и сохраняем
                context.Visits.Add(newVisit);
                context.SaveChanges();

                MessageBox.Show("Обращение успешно зарегистрировано");

                // 5. Закрываем окно с успешным результатом
                CloseWindowWithResult(true);
            }
            catch (Exception ex)
            {
                // ✅ Показываем полную цепочку ошибок для отладки
                string fullError = "Ошибка при сохранении:\n" + ex.Message;
                if (ex.InnerException != null)
                {
                    fullError = fullError + "\n\nВнутренняя ошибка:\n" + ex.InnerException.Message;
                    if (ex.InnerException.InnerException != null)
                    {
                        fullError = fullError + "\n\nДетали:\n" + ex.InnerException.InnerException.Message;
                    }
                }
                MessageBox.Show(fullError, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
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
                if (currentWindow is VisitRegistrationWindow)
                {
                    targetWindow = currentWindow;
                    break;
                }
            }

            if (targetWindow != null)
            {
                targetWindow.DialogResult = result;
                targetWindow.Close();
            }
        }

    }
}
