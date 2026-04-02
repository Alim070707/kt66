using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text.RegularExpressions;

namespace DataValidationApp
{
    public class User : INotifyDataErrorInfo
    {
        private string email;
        private readonly Dictionary<string, List<string>> _errors = new Dictionary<string, List<string>>();

        public string Email
        {
            get => email;
            set
            {
                email = value;
                ValidateEmail(value);
            }
        }

        public bool HasErrors => _errors.Any();

        public event EventHandler<DataErrorsChangedEventArgs> ErrorsChanged;

        private void ValidateEmail(string email)
        {
            // Удаляем старые ошибки для этого свойства
            if (_errors.ContainsKey(nameof(Email)))
                _errors.Remove(nameof(Email));

            // Проверка: не пустое поле
            if (string.IsNullOrWhiteSpace(email))
            {
                AddError(nameof(Email), "Email обязателен для заполнения");
            }
            // Проверка формата email
            else if (!Regex.IsMatch(email, @"^[\w-\.]+@([\w-]+\.)+[\w-]{2,4}$"))
            {
                AddError(nameof(Email), "Неверный формат email (пример: user@mail.com)");
            }

            OnErrorsChanged(nameof(Email));
        }

        private void AddError(string propertyName, string error)
        {
            if (!_errors.ContainsKey(propertyName))
                _errors[propertyName] = new List<string>();

            if (!_errors[propertyName].Contains(error))
                _errors[propertyName].Add(error);
        }

        private void OnErrorsChanged(string propertyName)
        {
            ErrorsChanged?.Invoke(this, new DataErrorsChangedEventArgs(propertyName));
        }

        public IEnumerable GetErrors(string propertyName)
        {
            if (string.IsNullOrEmpty(propertyName))
                return _errors.SelectMany(x => x.Value);

            return _errors.ContainsKey(propertyName) ? _errors[propertyName] : null;
        }

        // Метод для проверки пароля с жесткими требованиями
        public bool ValidatePassword(string password, out string errorMessage)
        {
            errorMessage = string.Empty;

            if (string.IsNullOrWhiteSpace(password))
            {
                errorMessage = "Пароль обязателен для заполнения";
                return false;
            }

            if (password.Length < 8)
            {
                errorMessage = "Пароль должен содержать минимум 8 символов";
                return false;
            }

            if (!Regex.IsMatch(password, @"[A-Z]"))
            {
                errorMessage = "Пароль должен содержать хотя бы одну заглавную букву";
                return false;
            }

            if (!Regex.IsMatch(password, @"[a-z]"))
            {
                errorMessage = "Пароль должен содержать хотя бы одну строчную букву";
                return false;
            }

            if (!Regex.IsMatch(password, @"[0-9]"))
            {
                errorMessage = "Пароль должен содержать хотя бы одну цифру";
                return false;
            }

            if (!Regex.IsMatch(password, @"[!@#$%^&*(),.?"":{}|<>]"))
            {
                errorMessage = "Пароль должен содержать хотя бы один специальный символ (!@#$%^&* и т.д.)";
                return false;
            }

            if (!Regex.IsMatch(password, @"^[a-zA-Z0-9!@#$%^&*(),.?"":{}|<>]+$"))
            {
                errorMessage = "Пароль должен содержать только латинские буквы, цифры и спецсимволы";
                return false;
            }

            return true;
        }
    }
}