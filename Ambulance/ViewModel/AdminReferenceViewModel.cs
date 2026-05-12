using Ambulance.AmbulanceDbContext;
using Ambulance.Model;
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
    public class AdminReferenceViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        private void OnPropertyChanged(string name)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }

        private AmDbContext context;
        private bool _isAdmin;

        // === Медицинские учреждения ===
        private ObservableCollection<MedicalFacility> _facilities;
        private MedicalFacility _selectedFacility;
        private string _newFacilityName;
        private string _newFacilityType;

        // === Врачи ===
        private ObservableCollection<Doctor> _doctors;
        private Doctor _selectedDoctor;
        private string _newDoctorLastName;
        private string _newDoctorFirstName;
        private string _newDoctorMiddleName;
        private string _newDoctorSpecialty;
        private MedicalFacility _selectedDoctorFacility;

        // === Заболевания (МКБ-10) ===
        private ObservableCollection<Disease> _diseases;
        private Disease _selectedDisease;
        private string _newDiseaseCode;
        private string _newDiseaseName;
        private string _newDiseaseCategory;

        // --- Свойства: Учреждения ---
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
        public string NewFacilityName
        {
            get { return _newFacilityName; }
            set { _newFacilityName = value; OnPropertyChanged("NewFacilityName"); }
        }
        public string NewFacilityType
        {
            get { return _newFacilityType; }
            set { _newFacilityType = value; OnPropertyChanged("NewFacilityType"); }
        }

        // --- Свойства: Врачи ---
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
        public string NewDoctorLastName
        {
            get { return _newDoctorLastName; }
            set { _newDoctorLastName = value; OnPropertyChanged("NewDoctorLastName"); }
        }
        public string NewDoctorFirstName
        {
            get { return _newDoctorFirstName; }
            set { _newDoctorFirstName = value; OnPropertyChanged("NewDoctorFirstName"); }
        }
        public string NewDoctorMiddleName
        {
            get { return _newDoctorMiddleName; }
            set { _newDoctorMiddleName = value; OnPropertyChanged("NewDoctorMiddleName"); }
        }
        public string NewDoctorSpecialty
        {
            get { return _newDoctorSpecialty; }
            set { _newDoctorSpecialty = value; OnPropertyChanged("NewDoctorSpecialty"); }
        }
        public MedicalFacility SelectedDoctorFacility
        {
            get { return _selectedDoctorFacility; }
            set { _selectedDoctorFacility = value; OnPropertyChanged("SelectedDoctorFacility"); }
        }

        // --- Свойства: Диагнозы ---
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
        public string NewDiseaseCode
        {
            get { return _newDiseaseCode; }
            set { _newDiseaseCode = value; OnPropertyChanged("NewDiseaseCode"); }
        }
        public string NewDiseaseName
        {
            get { return _newDiseaseName; }
            set { _newDiseaseName = value; OnPropertyChanged("NewDiseaseName"); }
        }
        public string NewDiseaseCategory
        {
            get { return _newDiseaseCategory; }
            set { _newDiseaseCategory = value; OnPropertyChanged("NewDiseaseCategory"); }
        }

        // === Команды ===
        public ICommand AddFacilityCommand { get; set; }
        public ICommand DeleteFacilityCommand { get; set; }
        public ICommand AddDoctorCommand { get; set; }
        public ICommand DeleteDoctorCommand { get; set; }
        public ICommand AddDiseaseCommand { get; set; }
        public ICommand DeleteDiseaseCommand { get; set; }

        public AdminReferenceViewModel(bool isAdmin)
        {
            _isAdmin = isAdmin;
            context = new AmDbContext();

            AddFacilityCommand = new RelayCommand(OnAddFacility);
            DeleteFacilityCommand = new RelayCommand(OnDeleteFacility);
            AddDoctorCommand = new RelayCommand(OnAddDoctor);
            DeleteDoctorCommand = new RelayCommand(OnDeleteDoctor);
            AddDiseaseCommand = new RelayCommand(OnAddDisease);
            DeleteDiseaseCommand = new RelayCommand(OnDeleteDisease);

            LoadAllReferenceData();
        }

        private void LoadAllReferenceData()
        {
            Facilities = new ObservableCollection<MedicalFacility>(context.MedicalFacilities.ToList());
            Doctors = new ObservableCollection<Doctor>(context.Doctors.ToList());
            Diseases = new ObservableCollection<Disease>(context.Diseases.ToList());
        }

        // === Методы: Учреждения ===
        private void OnAddFacility(object parameter)
        {
            if (_isAdmin == false)
            {
                MessageBox.Show("Операция доступна только администратору");
                return;
            }
            if (string.IsNullOrEmpty(NewFacilityName) || string.IsNullOrEmpty(NewFacilityType))
            {
                MessageBox.Show("Заполните название и тип учреждения");
                return;
            }

            MedicalFacility newFacility = new MedicalFacility();
            newFacility.FullName = NewFacilityName.Trim();
            newFacility.FacilityType = NewFacilityType.Trim();
            newFacility.MunicipalityIdentificationNumber = 1; // Привязка к первому муниципалитету по умолчанию

            context.MedicalFacilities.Add(newFacility);
            context.SaveChanges();
            LoadAllReferenceData();
            NewFacilityName = string.Empty;
            NewFacilityType = string.Empty;
            MessageBox.Show("Учреждение добавлено");
        }

        private void OnDeleteFacility(object parameter)
        {
            if (_isAdmin == false) return;
            if (SelectedFacility == null)
            {
                MessageBox.Show("Выберите учреждение для удаления");
                return;
            }

            bool hasDoctors = context.Doctors.Any(d => d.MedicalFacilityIdentificationNumber == SelectedFacility.IdentificationNumber);
            bool hasVisits = context.Visits.Any(v => v.MedicalFacilityIdentificationNumber == SelectedFacility.IdentificationNumber);

            if (hasDoctors || hasVisits)
            {
                MessageBox.Show("Невозможно удалить: учреждение связано с врачами или обращениями");
                return;
            }

            context.MedicalFacilities.Remove(SelectedFacility);
            context.SaveChanges();
            LoadAllReferenceData();
            MessageBox.Show("Учреждение удалено");
        }

        // === Методы: Врачи ===
        private void OnAddDoctor(object parameter)
        {
            if (_isAdmin == false) return;
            if (string.IsNullOrEmpty(NewDoctorLastName) || string.IsNullOrEmpty(NewDoctorSpecialty))
            {
                MessageBox.Show("Заполните фамилию и специальность врача");
                return;
            }
            if (SelectedDoctorFacility == null)
            {
                MessageBox.Show("Выберите учреждение для врача");
                return;
            }

            Doctor newDoctor = new Doctor();
            newDoctor.LastName = NewDoctorLastName.Trim();
            newDoctor.FirstName = NewDoctorFirstName.Trim();
            newDoctor.MiddleName = NewDoctorMiddleName.Trim();
            newDoctor.Specialty = NewDoctorSpecialty.Trim();
            newDoctor.MedicalFacilityIdentificationNumber = SelectedDoctorFacility.IdentificationNumber;

            context.Doctors.Add(newDoctor);
            context.SaveChanges();
            LoadAllReferenceData();
            NewDoctorLastName = string.Empty;
            NewDoctorFirstName = string.Empty;
            NewDoctorMiddleName = string.Empty;
            NewDoctorSpecialty = string.Empty;
            MessageBox.Show("Врач добавлен");
        }

        private void OnDeleteDoctor(object parameter)
        {
            if (_isAdmin == false) return;
            if (SelectedDoctor == null)
            {
                MessageBox.Show("Выберите врача для удаления");
                return;
            }

            bool hasVisits = context.Visits.Any(v => v.DoctorIdentificationNumber == SelectedDoctor.IdentificationNumber);
            if (hasVisits)
            {
                MessageBox.Show("Невозможно удалить: врач указан в зарегистрированных обращениях");
                return;
            }

            context.Doctors.Remove(SelectedDoctor);
            context.SaveChanges();
            LoadAllReferenceData();
            MessageBox.Show("Врач удалён");
        }

        // === Методы: Диагнозы (МКБ-10) ===
        private void OnAddDisease(object parameter)
        {
            if (_isAdmin == false) return;
            if (string.IsNullOrEmpty(NewDiseaseCode) || string.IsNullOrEmpty(NewDiseaseName))
            {
                MessageBox.Show("Заполните код МКБ-10 и название заболевания");
                return;
            }

            bool exists = false;
            foreach (Disease existing in Diseases)
            {
                if (existing.InternationalClassificationCode == NewDiseaseCode.Trim())
                {
                    exists = true;
                    break;
                }
            }
            if (exists)
            {
                MessageBox.Show("Заболевание с таким кодом МКБ-10 уже существует");
                return;
            }

            Disease newDisease = new Disease();
            newDisease.InternationalClassificationCode = NewDiseaseCode.Trim();
            newDisease.OfficialName = NewDiseaseName.Trim();
            newDisease.DiseaseCategory = NewDiseaseCategory.Trim();

            context.Diseases.Add(newDisease);
            context.SaveChanges();
            LoadAllReferenceData();
            NewDiseaseCode = string.Empty;
            NewDiseaseName = string.Empty;
            NewDiseaseCategory = string.Empty;
            MessageBox.Show("Диагноз добавлен в справочник");
        }

        private void OnDeleteDisease(object parameter)
        {
            if (_isAdmin == false) return;
            if (SelectedDisease == null)
            {
                MessageBox.Show("Выберите диагноз для удаления");
                return;
            }

            bool hasRecords = context.DiagnosisRecords.Any(dr => dr.DiseaseInternationalClassificationCode == SelectedDisease.InternationalClassificationCode);
            if (hasRecords)
            {
                MessageBox.Show("Невозможно удалить: диагноз указан в историях обращений");
                return;
            }

            context.Diseases.Remove(SelectedDisease);
            context.SaveChanges();
            LoadAllReferenceData();
            MessageBox.Show("Диагноз удалён из справочника");
        }

    }
}
