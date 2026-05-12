using Ambulance.AmbulanceDbContext;
using Ambulance.Model;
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
    public class StatisticsViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;
        private void OnPropertyChanged(string name)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }

        private AmDbContext context;
        private DateTime _startDate;
        private DateTime _endDate;
        private ObservableCollection<StatisticsRow> _reportRows;

        public DateTime StartDate { get { return _startDate; } set { _startDate = value; OnPropertyChanged("StartDate"); } }
        public DateTime EndDate { get { return _endDate; } set { _endDate = value; OnPropertyChanged("EndDate"); } }
        public ObservableCollection<StatisticsRow> ReportRows { get { return _reportRows; } set { _reportRows = value; OnPropertyChanged("ReportRows"); } }

        public ICommand GenerateReportCommand { get; set; }
        public ICommand ExportCommand { get; set; }

        public StatisticsViewModel()
        {
            context = new AmDbContext();
            StartDate = DateTime.Today.AddMonths(-3);
            EndDate = DateTime.Today;
            ReportRows = new ObservableCollection<StatisticsRow>();
            GenerateReportCommand = new RelayCommand(GenerateReport);
            ExportCommand = new RelayCommand(ExportReport);
            GenerateReport(null);
        }

        private void GenerateReport(object parameter)
        {
            ReportRows.Clear();

            // Загружаем только первичные случаи за период
            var diagnoses = context.DiagnosisRecords
                .Include(dr => dr.Disease)
                .Include(dr => dr.Visit)
                .Where(dr => dr.IsFirstTimeDetected == true)
                .Where(dr => dr.Visit.VisitDate >= StartDate.Date)
                .Where(dr => dr.Visit.VisitDate <= EndDate.Date.AddDays(1))
                .ToList();

            // Считаем количество по каждому диагнозу (простой перебор, без LINQ GroupBy)
            foreach (DiagnosisRecord dr in diagnoses)
            {
                StatisticsRow existing = null;
                foreach (StatisticsRow row in ReportRows)
                {
                    if (row.DiseaseCode == dr.DiseaseInternationalClassificationCode)
                    {
                        existing = row;
                        break;
                    }
                }

                if (existing == null)
                {
                    StatisticsRow newRow = new StatisticsRow();
                    newRow.DiseaseCode = dr.Disease.InternationalClassificationCode;
                    newRow.DiseaseName = dr.Disease.OfficialName;
                    newRow.DiseaseCategory = dr.Disease.DiseaseCategory;
                    newRow.Count = 1;
                    ReportRows.Add(newRow);
                }
                else
                {
                    existing.Count = existing.Count + 1;
                }
            }

            // Сортируем по убыванию (простой пузырь, без OrderBy)
            for (int i = 0; i < ReportRows.Count - 1; i++)
            {
                for (int j = 0; j < ReportRows.Count - i - 1; j++)
                {
                    if (ReportRows[j].Count < ReportRows[j + 1].Count)
                    {
                        StatisticsRow temp = ReportRows[j];
                        ReportRows[j] = ReportRows[j + 1];
                        ReportRows[j + 1] = temp;
                    }
                }
            }
        }

        private void ExportReport(object parameter)
        {
            if (ReportRows.Count == 0)
            {
                MessageBox.Show("Нет данных для экспорта");
                return;
            }

            System.Text.StringBuilder csv = new System.Text.StringBuilder();
            csv.AppendLine("Код МКБ-10;Название;Класс;Количество первичных случаев");

            foreach (StatisticsRow row in ReportRows)
            {
                csv.AppendLine(row.DiseaseCode + ";" + row.DiseaseName + ";" + row.DiseaseCategory + ";" + row.Count.ToString());
            }

            string path = System.IO.Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
                "Report_" + DateTime.Now.ToString("yyyyMMdd") + ".csv");

            System.IO.File.WriteAllText(path, csv.ToString(), System.Text.Encoding.UTF8);
            MessageBox.Show("Отчёт сохранён: " + path);
        }

    }
    public class StatisticsRow
    {
        public string DiseaseCode { get; set; } = "";
        public string DiseaseName { get; set; } = "";
        public string DiseaseCategory { get; set; } = "";
        public int Count { get; set; }
    }
}
