using Ambulance.AmbulanceDbContext;
using Ambulance.Model;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ambulance.Services
{
    public class AuthService
    {
        private AmDbContext _dbCpntext;

        public AuthService()
        {
            _dbCpntext = new AmDbContext();
        }

        public User Login(string login, string password)
        {
            User foundUser = _dbCpntext.Users
               .Where(u => u.Login == login)
               .Where(u => u.Password == password)
               .Where(u => u.IsActive == true)
               .FirstOrDefault();

            if (foundUser != null)
            {
                // Загружаем роль, чтобы не делать отдельный запрос позже
                _dbCpntext.Entry(foundUser).Reference(u => u.Role).Load();
            }

            return foundUser;
        }
    }
}
