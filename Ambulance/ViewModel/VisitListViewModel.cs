using Ambulance.AmbulanceDbContext;
using Ambulance.Model;
using Ambulance.View;
using Ambulance.ViewModel.Command;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Text;
using System.Windows;
using System.Windows.Input;

namespace Ambulance.ViewModel
{
    public class VisitListViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;
        private void OnPropertyChanged(string name)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }

        private AmDbContext context;
        private DateTime _startDate;
        private DateTime _endDate;
        private MedicalFacility _selectedFacilityFilter;
        private string _selectedVisitTypeFilter;
        private string _selectedDiseaseCategoryFilter;
        private ObservableCollection<MedicalFacility> _facilities;
        private ObservableCollection<string> _visitTypeOptions;
        private ObservableCollection<string> _diseaseCategories;
        private ObservableCollection<VisitRow> _visits;

        public DateTime StartDate { get { return _startDate; } set { _startDate = value; OnPropertyChanged("StartDate"); } }
        public DateTime EndDate { get { return _endDate; } set { _endDate = value; OnPropertyChanged("EndDate"); } }
        public MedicalFacility SelectedFacilityFilter { get { return _selectedFacilityFilter; } set { _selectedFacilityFilter = value; OnPropertyChanged("SelectedFacilityFilter"); } }
        public string SelectedVisitTypeFilter { get { return _selectedVisitTypeFilter; } set { _selectedVisitTypeFilter = value; OnPropertyChanged("SelectedVisitTypeFilter"); } }
        public string SelectedDiseaseCategoryFilter { get { return _selectedDiseaseCategoryFilter; } set { _selectedDiseaseCategoryFilter = value; OnPropertyChanged("SelectedDiseaseCategoryFilter"); } }
        public ObservableCollection<MedicalFacility> Facilities { get { return _facilities; } set { _facilities = value; OnPropertyChanged("Facilities"); } }
        public ObservableCollection<string> VisitTypeOptions { get { return _visitTypeOptions; } set { _visitTypeOptions = value; OnPropertyChanged("VisitTypeOptions"); } }
        public ObservableCollection<string> DiseaseCategories { get { return _diseaseCategories; } set { _diseaseCategories = value; OnPropertyChanged("DiseaseCategories"); } }
        public ObservableCollection<VisitRow> Visits { get { return _visits; } set { _visits = value; OnPropertyChanged("Visits"); } }

        public ICommand LoadVisitsCommand { get; set; }
        public ICommand ClearFiltersCommand { get; set; }
        public ICommand ExportCommand { get; set; }
        public ICommand OpenPatientRegistrationCommand { get; set; }

        public VisitListViewModel()
        {
            context = new AmDbContext();

            StartDate = DateTime.Today.AddDays(-30);
            EndDate = DateTime.Today;

            VisitTypeOptions = new ObservableCollection<string>();
            VisitTypeOptions.Add("Все типы");
            VisitTypeOptions.Add("Первичное");
            VisitTypeOptions.Add("Повторное");
            VisitTypeOptions.Add("Экстренное");
            VisitTypeOptions.Add("Профилактическое");

            DiseaseCategories = new ObservableCollection<string>();
            DiseaseCategories.Add("Все классы");
            foreach (string category in context.Diseases.Select(d => d.DiseaseCategory))
            {
                bool alreadyExists = false;
                foreach (string existing in DiseaseCategories)
                {
                    if (existing == category)
                    {
                        alreadyExists = true;
                        break;
                    }
                }
                if (!alreadyExists)
                {
                    DiseaseCategories.Add(category);
                }
            }

            Facilities = new ObservableCollection<MedicalFacility>();
            MedicalFacility allFacilitiesOption = new MedicalFacility();
            allFacilitiesOption.IdentificationNumber = 0;
            allFacilitiesOption.FullName = "Все учреждения";
            Facilities.Add(allFacilitiesOption);
            foreach (MedicalFacility facility in context.MedicalFacilities.ToList())
            {
                Facilities.Add(facility);
            }
            SelectedFacilityFilter = allFacilitiesOption;
            SelectedVisitTypeFilter = "Все типы";
            SelectedDiseaseCategoryFilter = "Все классы";

            LoadVisitsCommand = new RelayCommand(LoadVisits);
            ClearFiltersCommand = new RelayCommand(ClearFilters);
            ExportCommand = new RelayCommand(ExportVisits);
            OpenPatientRegistrationCommand = new RelayCommand(OpenPatientRegistration);

            LoadVisits(null);
        }

        private void LoadVisits(object parameter)
        {
            Visits = new ObservableCollection<VisitRow>();

            var query = context.Visits
                .Include(v => v.Patient)
                .Include(v => v.Doctor)
                .Include(v => v.MedicalFacility)
                .Include(v => v.DiagnosisRecords)
                    .ThenInclude(dr => dr.Disease)
                .Where(v => v.VisitDate >= StartDate.Date)
                .Where(v => v.VisitDate <= EndDate.Date.AddDays(1));

            if (SelectedFacilityFilter != null && SelectedFacilityFilter.IdentificationNumber > 0)
            {
                query = query.Where(v => v.MedicalFacilityIdentificationNumber == SelectedFacilityFilter.IdentificationNumber);
            }

            if (SelectedVisitTypeFilter != null && SelectedVisitTypeFilter != "Все типы")
            {
                query = query.Where(v => v.VisitType == SelectedVisitTypeFilter);
            }

            var visitsList = query.ToList();

            foreach (Visit visit in visitsList)
            {
                VisitRow row = new VisitRow();
                row.VisitId = visit.IdentificationNumber;
                row.VisitDate = visit.VisitDate;
                row.PatientName = GetPatientFullName(visit.Patient);
                row.FacilityName = visit.MedicalFacility != null ? visit.MedicalFacility.FullName : "";
                row.DoctorName = GetDoctorFullName(visit.Doctor);
                row.VisitType = visit.VisitType;
                row.Complaints = visit.PatientComplaints;

                if (visit.DiagnosisRecords.Count > 0)
                {
                    DiagnosisRecord mainDiagnosis = null;
                    foreach (DiagnosisRecord dr in visit.DiagnosisRecords)
                    {
                        if (dr.DiagnosisType == "Основной")
                        {
                            mainDiagnosis = dr;
                            break;
                        }
                    }
                    if (mainDiagnosis == null)
                    {
                        mainDiagnosis = visit.DiagnosisRecords[0];
                    }
                    row.DiagnosisCode = mainDiagnosis.DiseaseInternationalClassificationCode;
                    row.DiagnosisName = mainDiagnosis.Disease != null ? mainDiagnosis.Disease.OfficialName : "";
                    row.DiseaseCategory = mainDiagnosis.Disease != null ? mainDiagnosis.Disease.DiseaseCategory : "";
                    row.IsFirstTime = mainDiagnosis.IsFirstTimeDetected;
                }

                Visits.Add(row);
            }

            // Фильтрация по классу болезни применяется после загрузки, чтобы не усложнять SQL-запрос
            if (SelectedDiseaseCategoryFilter != null && SelectedDiseaseCategoryFilter != "Все классы")
            {
                ObservableCollection<VisitRow> filteredRows = new ObservableCollection<VisitRow>();
                foreach (VisitRow row in Visits)
                {
                    if (row.DiseaseCategory == SelectedDiseaseCategoryFilter)
                    {
                        filteredRows.Add(row);
                    }
                }
                Visits = filteredRows;
            }
        }

        private string GetPatientFullName(Patient patient)
        {
            if (patient == null) return "";
            string result = patient.LastName;
            if (!string.IsNullOrEmpty(patient.FirstName)) result = result + " " + patient.FirstName;
            if (!string.IsNullOrEmpty(patient.MiddleName)) result = result + " " + patient.MiddleName;
            return result;
        }

        private string GetDoctorFullName(Doctor doctor)
        {
            if (doctor == null) return "";
            string result = doctor.LastName;
            if (!string.IsNullOrEmpty(doctor.FirstName)) result = result + " " + doctor.FirstName;
            if (!string.IsNullOrEmpty(doctor.MiddleName)) result = result + " " + doctor.MiddleName;
            return result;
        }

        private void ClearFilters(object parameter)
        {
            StartDate = DateTime.Today.AddDays(-30);
            EndDate = DateTime.Today;
            foreach (MedicalFacility facility in Facilities)
            {
                if (facility.IdentificationNumber == 0)
                {
                    SelectedFacilityFilter = facility;
                    break;
                }
            }
            SelectedVisitTypeFilter = "Все типы";
            SelectedDiseaseCategoryFilter = "Все классы";
            LoadVisits(null);
        }

        private void ExportVisits(object parameter)
        {
            if (Visits.Count == 0)
            {
                MessageBox.Show("Нет данных для экспорта");
                return;
            }

            System.Text.StringBuilder csv = new System.Text.StringBuilder();
            csv.AppendLine("Дата;Пациент;Учреждение;Врач;Тип;Класс болезни;Диагноз;Код МКБ;Впервые");

            foreach (VisitRow row in Visits)
            {
                string line = row.VisitDate.ToString("dd.MM.yyyy") + ";";
                line = line + row.PatientName + ";";
                line = line + row.FacilityName + ";";
                line = line + row.DoctorName + ";";
                line = line + row.VisitType + ";";
                line = line + row.DiseaseCategory + ";";
                line = line + row.DiagnosisName + ";";
                line = line + row.DiagnosisCode + ";";
                if (row.IsFirstTime) line = line + "Да"; else line = line + "Нет";
                csv.AppendLine(line);
            }

            string filePath = System.IO.Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
                "VisitsExport_" + DateTime.Now.ToString("yyyyMMdd") + ".csv");

            System.IO.File.WriteAllText(filePath, csv.ToString(), System.Text.Encoding.UTF8);
            MessageBox.Show("Файл экспортирован: " + filePath);
        }

        private void OpenPatientRegistration(object parameter)
        {
            PatientRegistrationWindow regWindow = new PatientRegistrationWindow();
            regWindow.DataContext = new PatientRegistrationViewModel();
            bool? result = regWindow.ShowDialog();
            if (result == true)
            {
                LoadVisits(null); // Обновляем список, если нужно сразу видеть новых пациентов
            }
        }
    }

    public class VisitRow : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;
        private void OnPropertyChanged(string name) { PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name)); }

        public int VisitId { get; set; }
        public DateTime VisitDate { get; set; }
        public string PatientName { get; set; } = "";
        public string FacilityName { get; set; } = "";
        public string DoctorName { get; set; } = "";
        public string VisitType { get; set; } = "";
        public string Complaints { get; set; } = "";
        public string DiseaseCategory { get; set; } = "";
        public string DiagnosisCode { get; set; } = "";
        public string DiagnosisName { get; set; } = "";
        public bool IsFirstTime { get; set; }
    }
}