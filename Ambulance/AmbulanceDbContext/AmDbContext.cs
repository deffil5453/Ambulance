using Ambulance.Model;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ambulance.AmbulanceDbContext
{
    public class AmDbContext : DbContext
    {
        public AmDbContext()
        {
            Database.EnsureCreated();
        }
        public DbSet<Role> Roles { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<DiagnosisRecord> DiagnosisRecords { get; set; }
        public DbSet<Disease> Diseases { get; set; }
        public DbSet<Doctor> Doctors { get; set; }
        public DbSet<MedicalFacility> MedicalFacilities { get; set; }
        public DbSet<Municipality> Municipalities { get; set; }
        public DbSet<Patient> Patients { get; set; }
        public DbSet<Visit> Visits { get; set; }

        private const string _connectionString = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=DBAMBULANCE;Integrated Security=True;Connect Timeout=30;Encrypt=False;Trust Server Certificate=False;Application Intent=ReadWrite;Multi Subnet Failover=False";
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(_connectionString);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // === 1. Настройка связей и каскадного удаления ===
            modelBuilder.Entity<MedicalFacility>()
                .HasOne(f => f.Municipality)
                .WithMany(m => m.MedicalFacilities)
                .HasForeignKey(f => f.MunicipalityIdentificationNumber)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Doctor>()
                .HasOne(d => d.MedicalFacility)
                .WithMany(f => f.Doctors)
                .HasForeignKey(d => d.MedicalFacilityIdentificationNumber)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Patient>()
                .HasOne(p => p.Municipality)
                .WithMany(m => m.Patients)
                .HasForeignKey(p => p.MunicipalityIdentificationNumber)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Visit>()
                .HasOne(v => v.Patient)
                .WithMany(p => p.Visits)
                .HasForeignKey(v => v.PatientIdentificationNumber)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Visit>()
                .HasOne(v => v.Doctor)
                .WithMany(d => d.Visits)
                .HasForeignKey(v => v.DoctorIdentificationNumber)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Visit>()
                .HasOne(v => v.MedicalFacility)
                .WithMany(f => f.Visits)
                .HasForeignKey(v => v.MedicalFacilityIdentificationNumber)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<DiagnosisRecord>()
                .HasOne(dr => dr.Visit)
                .WithMany(v => v.DiagnosisRecords)
                .HasForeignKey(dr => dr.VisitIdentificationNumber)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<DiagnosisRecord>()
                .HasOne(dr => dr.Disease)
                .WithMany(d => d.DiagnosisRecords)
                .HasForeignKey(dr => dr.DiseaseInternationalClassificationCode)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<User>()
                .HasOne(u => u.Role)
                .WithMany(r => r.Users)
                .HasForeignKey(u => u.RoleIdentificationNumber)
                .OnDelete(DeleteBehavior.Restrict);

            // === 2. Начальные данные (сидирование) ===
            modelBuilder.Entity<Municipality>().HasData(
                new Municipality { IdentificationNumber = 1, Name = "Центральный район" }
            );

            modelBuilder.Entity<MedicalFacility>().HasData(
                new MedicalFacility { IdentificationNumber = 1, FullName = "Центральная районная больница", FacilityType = "Стационар", MunicipalityIdentificationNumber = 1 },
                new MedicalFacility { IdentificationNumber = 2, FullName = "Городская поликлиника №1", FacilityType = "Поликлиника", MunicipalityIdentificationNumber = 1 }
            );

            modelBuilder.Entity<Doctor>().HasData(
                new Doctor { IdentificationNumber = 1, LastName = "Иванов", FirstName = "Иван", MiddleName = "Иванович", Specialty = "Терапевт", MedicalFacilityIdentificationNumber = 1 },
                new Doctor { IdentificationNumber = 2, LastName = "Петрова", FirstName = "Анна", MiddleName = "Сергеевна", Specialty = "Педиатр", MedicalFacilityIdentificationNumber = 2 },
                new Doctor { IdentificationNumber = 3, LastName = "Сидоров", FirstName = "Алексей", MiddleName = "Павлович", Specialty = "Хирург", MedicalFacilityIdentificationNumber = 1 },
                new Doctor { IdentificationNumber = 4, LastName = "Козлова", FirstName = "Елена", MiddleName = "Дмитриевна", Specialty = "Кардиолог", MedicalFacilityIdentificationNumber = 2 }
            );

            modelBuilder.Entity<Patient>().HasData(
                 new Patient { IdentificationNumber = 1, LastName = "Смирнов", FirstName = "Дмитрий", MiddleName = "Алексеевич", DateOfBirth = new DateTime(1980, 5, 12), Gender = "М", HealthInsurancePolicyNumber = "1234567890123456", MunicipalityIdentificationNumber = 1 },
                 new Patient { IdentificationNumber = 2, LastName = "Кузнецова", FirstName = "Мария", MiddleName = "Игоревна", DateOfBirth = new DateTime(1995, 11, 20), Gender = "Ж", HealthInsurancePolicyNumber = "9876543210987654", MunicipalityIdentificationNumber = 1 },
                 new Patient { IdentificationNumber = 3, LastName = "Васильев", FirstName = "Игорь", MiddleName = "Петрович", DateOfBirth = new DateTime(2010, 3, 15), Gender = "М", HealthInsurancePolicyNumber = "5555666677778888", MunicipalityIdentificationNumber = 1 },
                 new Patient { IdentificationNumber = 4, LastName = "Попова", FirstName = "Ольга", MiddleName = "Сергеевна", DateOfBirth = new DateTime(1975, 8, 3), Gender = "Ж", HealthInsurancePolicyNumber = "1111222233334444", MunicipalityIdentificationNumber = 1 },
                 new Patient { IdentificationNumber = 5, LastName = "Лебедев", FirstName = "Андрей", MiddleName = "Владимирович", DateOfBirth = new DateTime(2005, 12, 25), Gender = "М", HealthInsurancePolicyNumber = "2222333344445555", MunicipalityIdentificationNumber = 1 },
                 new Patient { IdentificationNumber = 6, LastName = "Новикова", FirstName = "Татьяна", MiddleName = "Александровна", DateOfBirth = new DateTime(1960, 4, 18), Gender = "Ж", HealthInsurancePolicyNumber = "3333444455556666", MunicipalityIdentificationNumber = 1 },
                 new Patient { IdentificationNumber = 7, LastName = "Морозов", FirstName = "Сергей", MiddleName = "Николаевич", DateOfBirth = new DateTime(1990, 7, 9), Gender = "М", HealthInsurancePolicyNumber = "4444555566667777", MunicipalityIdentificationNumber = 1 },
                 new Patient { IdentificationNumber = 8, LastName = "Волкова", FirstName = "Екатерина", MiddleName = "Павловна", DateOfBirth = new DateTime(2015, 1, 30), Gender = "Ж", HealthInsurancePolicyNumber = "5555666677778889", MunicipalityIdentificationNumber = 1 },
                 new Patient { IdentificationNumber = 9, LastName = "Соколов", FirstName = "Михаил", MiddleName = "Юрьевич", DateOfBirth = new DateTime(1985, 10, 14), Gender = "М", HealthInsurancePolicyNumber = "6666777788889999", MunicipalityIdentificationNumber = 1 },
                 new Patient { IdentificationNumber = 10, LastName = "Орлова", FirstName = "Анна", MiddleName = "Ивановна", DateOfBirth = new DateTime(2000, 6, 22), Gender = "Ж", HealthInsurancePolicyNumber = "7777888899990000", MunicipalityIdentificationNumber = 1 }
             );

            modelBuilder.Entity<Disease>().HasData(
                new Disease { InternationalClassificationCode = "J06.9", OfficialName = "Острая инфекция верхних дыхательных путей неуточнённая", DiseaseCategory = "Болезни органов дыхания" },
                new Disease { InternationalClassificationCode = "I10", OfficialName = "Эссенциальная артериальная гипертензия", DiseaseCategory = "Болезни системы кровообращения" },
                new Disease { InternationalClassificationCode = "E11.9", OfficialName = "Сахарный диабет 2 типа без осложнений", DiseaseCategory = "Болезни эндокринной системы" },
                new Disease { InternationalClassificationCode = "S72.0", OfficialName = "Перелом шейки бедра", DiseaseCategory = "Травмы, отравления" },
                new Disease { InternationalClassificationCode = "J45.9", OfficialName = "Бронхиальная астма неуточнённая", DiseaseCategory = "Болезни органов дыхания" },
                new Disease { InternationalClassificationCode = "I25.1", OfficialName = "Атеросклеротическая болезнь сердца", DiseaseCategory = "Болезни системы кровообращения" },
                new Disease { InternationalClassificationCode = "K29.7", OfficialName = "Гастрит неуточнённый", DiseaseCategory = "Болезни органов пищеварения" },
                new Disease { InternationalClassificationCode = "M54.5", OfficialName = "Боль в пояснице", DiseaseCategory = "Болезни костно-мышечной системы" },
                new Disease { InternationalClassificationCode = "F41.9", OfficialName = "Тревожное расстройство неуточнённое", DiseaseCategory = "Психические расстройства" },
                new Disease { InternationalClassificationCode = "H04.9", OfficialName = "Болезнь слёзного аппарата неуточнённая", DiseaseCategory = "Болезни глаза" },
                new Disease { InternationalClassificationCode = "N39.0", OfficialName = "Инфекция мочевыводящих путей без уточнения локализации", DiseaseCategory = "Болезни мочеполовой системы" },
                new Disease { InternationalClassificationCode = "L20.9", OfficialName = "Атопический дерматит неуточнённый", DiseaseCategory = "Болезни кожи" }
            );

            modelBuilder.Entity<Role>().HasData(
                new Role { IdentificationNumber = 1, RoleName = "Администратор" },
                new Role { IdentificationNumber = 2, RoleName = "Пользователь" }
            );

            modelBuilder.Entity<User>().HasData(
                new User { IdentificationNumber = 1, Login = "admin", Password = "admin123", RoleIdentificationNumber = 1, IsActive = true, CreatedAt = new DateTime(2024, 1, 1) },
                new User { IdentificationNumber = 2, Login = "doctor1", Password = "123456", RoleIdentificationNumber = 2, IsActive = true, CreatedAt = new DateTime(2024, 1, 1) }
            );

            modelBuilder.Entity<Visit>().HasData(
                new Visit { IdentificationNumber = 1, VisitDate = new DateTime(2024, 10, 15), PatientIdentificationNumber = 1, DoctorIdentificationNumber = 1, MedicalFacilityIdentificationNumber = 1, VisitType = "Первичное", PatientComplaints = "Кашель, повышенная температура, слабость" },
                new Visit { IdentificationNumber = 2, VisitDate = new DateTime(2024, 10, 20), PatientIdentificationNumber = 2, DoctorIdentificationNumber = 2, MedicalFacilityIdentificationNumber = 2, VisitType = "Повторное", PatientComplaints = "Головная боль, повышенное давление" },
                new Visit { IdentificationNumber = 3, VisitDate = new DateTime(2024, 11, 5), PatientIdentificationNumber = 3, DoctorIdentificationNumber = 3, MedicalFacilityIdentificationNumber = 1, VisitType = "Экстренное", PatientComplaints = "Травма правой руки после падения" },
                new Visit { IdentificationNumber = 4, VisitDate = new DateTime(2024, 10, 25), PatientIdentificationNumber = 4, DoctorIdentificationNumber = 4, MedicalFacilityIdentificationNumber = 2, VisitType = "Первичное", PatientComplaints = "Одышка при физической нагрузке, боли в груди" },
                new Visit { IdentificationNumber = 5, VisitDate = new DateTime(2024, 11, 10), PatientIdentificationNumber = 5, DoctorIdentificationNumber = 2, MedicalFacilityIdentificationNumber = 2, VisitType = "Повторное", PatientComplaints = "Приступы удушья ночью, кашель" },
                new Visit { IdentificationNumber = 6, VisitDate = new DateTime(2024, 11, 12), PatientIdentificationNumber = 6, DoctorIdentificationNumber = 1, MedicalFacilityIdentificationNumber = 1, VisitType = "Первичное", PatientComplaints = "Боли в желудке после еды, изжога" },
                new Visit { IdentificationNumber = 7, VisitDate = new DateTime(2024, 11, 18), PatientIdentificationNumber = 7, DoctorIdentificationNumber = 3, MedicalFacilityIdentificationNumber = 1, VisitType = "Экстренное", PatientComplaints = "Острая боль в пояснице, ограничение движений" },
                new Visit { IdentificationNumber = 8, VisitDate = new DateTime(2024, 11, 20), PatientIdentificationNumber = 8, DoctorIdentificationNumber = 2, MedicalFacilityIdentificationNumber = 2, VisitType = "Первичное", PatientComplaints = "Сыпь на щеках, зуд" },
                new Visit { IdentificationNumber = 9, VisitDate = new DateTime(2024, 11, 22), PatientIdentificationNumber = 9, DoctorIdentificationNumber = 4, MedicalFacilityIdentificationNumber = 2, VisitType = "Повторное", PatientComplaints = "Учащённое сердцебиение, головокружение" },
                new Visit { IdentificationNumber = 10, VisitDate = new DateTime(2024, 11, 25), PatientIdentificationNumber = 10, DoctorIdentificationNumber = 1, MedicalFacilityIdentificationNumber = 1, VisitType = "Первичное", PatientComplaints = "Тревожность, бессонница, раздражительность" },
                new Visit { IdentificationNumber = 11, VisitDate = new DateTime(2024, 12, 1), PatientIdentificationNumber = 1, DoctorIdentificationNumber = 1, MedicalFacilityIdentificationNumber = 1, VisitType = "Повторное", PatientComplaints = "Кашель сохраняется, температура нормализовалась" },
                new Visit { IdentificationNumber = 12, VisitDate = new DateTime(2024, 12, 3), PatientIdentificationNumber = 4, DoctorIdentificationNumber = 4, MedicalFacilityIdentificationNumber = 2, VisitType = "Повторное", PatientComplaints = "Контрольный осмотр, давление стабилизировалось" },
                new Visit { IdentificationNumber = 13, VisitDate = new DateTime(2024, 12, 5), PatientIdentificationNumber = 6, DoctorIdentificationNumber = 1, MedicalFacilityIdentificationNumber = 1, VisitType = "Повторное", PatientComplaints = "Боли уменьшились, продолжаю диету" },
                new Visit { IdentificationNumber = 14, VisitDate = new DateTime(2024, 12, 8), PatientIdentificationNumber = 7, DoctorIdentificationNumber = 3, MedicalFacilityIdentificationNumber = 1, VisitType = "Повторное", PatientComplaints = "Подвижность восстановилась, боли редкие" },
                new Visit { IdentificationNumber = 15, VisitDate = new DateTime(2024, 12, 10), PatientIdentificationNumber = 9, DoctorIdentificationNumber = 4, MedicalFacilityIdentificationNumber = 2, VisitType = "Профилактическое", PatientComplaints = "Плановый осмотр, жалоб нет" }
            );

            modelBuilder.Entity<DiagnosisRecord>().HasData(
                new DiagnosisRecord { IdentificationNumber = 1, VisitIdentificationNumber = 1, DiseaseInternationalClassificationCode = "J06.9", DiagnosisType = "Основной", IsFirstTimeDetected = true },
                new DiagnosisRecord { IdentificationNumber = 2, VisitIdentificationNumber = 2, DiseaseInternationalClassificationCode = "I10", DiagnosisType = "Основной", IsFirstTimeDetected = false },
                new DiagnosisRecord { IdentificationNumber = 3, VisitIdentificationNumber = 3, DiseaseInternationalClassificationCode = "S72.0", DiagnosisType = "Основной", IsFirstTimeDetected = true },
                new DiagnosisRecord { IdentificationNumber = 4, VisitIdentificationNumber = 4, DiseaseInternationalClassificationCode = "I25.1", DiagnosisType = "Основной", IsFirstTimeDetected = true },
                new DiagnosisRecord { IdentificationNumber = 5, VisitIdentificationNumber = 5, DiseaseInternationalClassificationCode = "J45.9", DiagnosisType = "Основной", IsFirstTimeDetected = false },
                new DiagnosisRecord { IdentificationNumber = 6, VisitIdentificationNumber = 6, DiseaseInternationalClassificationCode = "K29.7", DiagnosisType = "Основной", IsFirstTimeDetected = true },
                new DiagnosisRecord { IdentificationNumber = 7, VisitIdentificationNumber = 7, DiseaseInternationalClassificationCode = "M54.5", DiagnosisType = "Основной", IsFirstTimeDetected = true },
                new DiagnosisRecord { IdentificationNumber = 8, VisitIdentificationNumber = 8, DiseaseInternationalClassificationCode = "L20.9", DiagnosisType = "Основной", IsFirstTimeDetected = true },
                new DiagnosisRecord { IdentificationNumber = 9, VisitIdentificationNumber = 9, DiseaseInternationalClassificationCode = "I25.1", DiagnosisType = "Основной", IsFirstTimeDetected = false },
                new DiagnosisRecord { IdentificationNumber = 10, VisitIdentificationNumber = 10, DiseaseInternationalClassificationCode = "F41.9", DiagnosisType = "Основной", IsFirstTimeDetected = true },
                new DiagnosisRecord { IdentificationNumber = 11, VisitIdentificationNumber = 11, DiseaseInternationalClassificationCode = "J06.9", DiagnosisType = "Сопутствующий", IsFirstTimeDetected = false },
                new DiagnosisRecord { IdentificationNumber = 12, VisitIdentificationNumber = 12, DiseaseInternationalClassificationCode = "I10", DiagnosisType = "Основной", IsFirstTimeDetected = false },
                new DiagnosisRecord { IdentificationNumber = 13, VisitIdentificationNumber = 13, DiseaseInternationalClassificationCode = "K29.7", DiagnosisType = "Основной", IsFirstTimeDetected = false },
                new DiagnosisRecord { IdentificationNumber = 14, VisitIdentificationNumber = 14, DiseaseInternationalClassificationCode = "M54.5", DiagnosisType = "Основной", IsFirstTimeDetected = false },
                new DiagnosisRecord { IdentificationNumber = 15, VisitIdentificationNumber = 15, DiseaseInternationalClassificationCode = "I25.1", DiagnosisType = "Основной", IsFirstTimeDetected = false }
            );
        }
    }
}
