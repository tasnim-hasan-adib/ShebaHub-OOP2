using System;
using System.Text.RegularExpressions;
using ShebaHub.DAL;
using ShebaHub.Models;

namespace ShebaHub.BLL
{
    public class AuthService
    {
        private readonly UserRepository _userRepo = new UserRepository();

        public User Login(string email, string password)
        {
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
                throw new ArgumentException("Email and Password are required.");

            User user = _userRepo.Authenticate(email.Trim(), password);
            if (user == null)
                throw new UnauthorizedAccessException("Invalid email or password.");

            return user;
        }

        public static bool IsValidEmail(string email)
        {
            return !string.IsNullOrWhiteSpace(email) && Regex.IsMatch(email.Trim(), @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
        }

        public static bool IsValidPassword(string password)
        {
            return !string.IsNullOrWhiteSpace(password) && password.Length >= 6;
        }
    }
}
