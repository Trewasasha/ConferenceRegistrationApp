using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using System.Windows.Input;
using Lab2.Models;
using Lab2.Services;
using Xamarin.Forms;

namespace Lab2.ViewModels
{
    public class RegistrationViewModel : INotifyPropertyChanged
    {
        private string _lastName;
        private string _firstName;
        private string _middleName;
        private DateTime _birthDate = DateTime.Now.AddYears(-20);
        private string _email;
        private string _phone;
        private string _organization;
        private string _position;
        private bool _consentToDataProcessing;
        private string _errorMessage;
        private bool _isErrorVisible;

        // get и set для каждого свойства
        public string LastName
        {
            get => _lastName;
            set
            {
                _lastName = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(IsFormValid));
                ValidateForm();
            }
        }

        public string FirstName
        {
            get => _firstName;
            set
            {
                _firstName = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(IsFormValid));
                ValidateForm();
            }
        }

        public string MiddleName
        {
            get => _middleName;
            set
            {
                _middleName = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(IsFormValid));
                ValidateForm();
            }
        }

        public DateTime BirthDate
        {
            get => _birthDate;
            set
            {
                _birthDate = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(IsFormValid));
                ValidateForm();
            }
        }

        public string Email
        {
            get => _email;
            set
            {
                _email = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(IsFormValid));
                ValidateForm();
            }
        }

        public string Phone
        {
            get => _phone;
            set
            {
                _phone = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(IsFormValid));
                ValidateForm();
            }
        }

        public string Organization
        {
            get => _organization;
            set
            {
                _organization = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(IsFormValid));
                ValidateForm();
            }
        }

        public string Position
        {
            get => _position;
            set
            {
                _position = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(IsFormValid));
                ValidateForm();
            }
        }

        public bool ConsentToDataProcessing
        {
            get => _consentToDataProcessing;
            set
            {
                _consentToDataProcessing = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(IsFormValid));
                ValidateForm();
            }
        }

        public string ErrorMessage
        {
            get => _errorMessage;
            set
            {
                _errorMessage = value;
                OnPropertyChanged();
            }
        }

        public bool IsErrorVisible
        {
            get => _isErrorVisible;
            set
            {
                _isErrorVisible = value;
                OnPropertyChanged();
            }
        }

        public bool IsFormValid => string.IsNullOrEmpty(ValidateAll()) && ConsentToDataProcessing;

        public ICommand RegisterCommand { get; }
        public ICommand ViewParticipantsCommand { get; }

        public RegistrationViewModel()
        {
            RegisterCommand = new Command(OnRegister, () => IsFormValid);
            ViewParticipantsCommand = new Command(OnViewParticipants);
        }

        private void ValidateForm()
        {
            var error = ValidateAll();
            if (!string.IsNullOrEmpty(error))
            {
                ErrorMessage = error;
                IsErrorVisible = true;
            }
            else
            {
                IsErrorVisible = false;
            }
            ((Command)RegisterCommand).ChangeCanExecute();
        }

        private string ValidateAll()
        {
            // Проверка фамилии
            if (string.IsNullOrWhiteSpace(LastName))
                return "Фамилия обязательна для заполнения";
            if (LastName.Length < 2)
                return "Фамилия должна содержать минимум 2 символа";
            if (ContainsDigits(LastName))
                return "Фамилия не должна содержать цифры";

            // Проверка имени
            if (string.IsNullOrWhiteSpace(FirstName))
                return "Имя обязательно для заполнения";
            if (FirstName.Length < 2)
                return "Имя должно содержать минимум 2 символа";
            if (ContainsDigits(FirstName))
                return "Имя не должно содержать цифры";

            // Проверка отчества (если заполнено)
            if (!string.IsNullOrWhiteSpace(MiddleName) && ContainsDigits(MiddleName))
                return "Отчество не должно содержать цифры";

            // Проверка даты рождения
            var today = DateTime.Today;
            var minDate = today.AddYears(-100);
            
            if (BirthDate > today)
                return "Дата рождения не может быть в будущем";
            if (BirthDate < minDate)
                return "Дата рождения не может быть более чем 100 лет назад";

            // Проверка email
            if (string.IsNullOrWhiteSpace(Email))
                return "Email обязателен для заполнения";
            if (!IsValidEmail(Email))
                return "Некорректный формат email";

            // Проверка телефона
            if (string.IsNullOrWhiteSpace(Phone))
                return "Телефон обязателен для заполнения";
            if (!IsValidPhone(Phone))
                return "Некорректный формат телефона. Используйте формат: +7 (XXX) XXX-XX-XX";

            // Проверка организации
            if (string.IsNullOrWhiteSpace(Organization))
                return "Организация обязательна для заполнения";
            if (Organization.Length < 2)
                return "Название организации должно содержать минимум 2 символа";

            // Проверка должности
            if (string.IsNullOrWhiteSpace(Position))
                return "Должность обязательна для заполнения";
            if (Position.Length < 2)
                return "Должность должна содержать минимум 2 символа";

            // Проверка согласия
            if (!ConsentToDataProcessing)
                return "Необходимо дать согласие на обработку персональных данных";

            return string.Empty;
        }

        private bool ContainsDigits(string text)
        {
            return Regex.IsMatch(text, @"\d");
        }

        private bool IsValidEmail(string email)
        {
            var pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
            return Regex.IsMatch(email, pattern);
        }

        private bool IsValidPhone(string phone)
        {
            var pattern = @"^[\+]?[\d\s\-\(\)]+$";
            return Regex.IsMatch(phone, pattern) && phone.Replace(" ", "").Replace("-", "").Replace("(", "").Replace(")", "").Replace("+", "").Length >= 10;
        }

        private async void OnRegister()
        {
            var participant = new Participant
            {
                LastName = LastName.Trim(),
                FirstName = FirstName.Trim(),
                MiddleName = MiddleName?.Trim() ?? string.Empty,
                BirthDate = BirthDate,
                Email = Email.Trim(),
                Phone = Phone.Trim(),
                Organization = Organization.Trim(),
                Position = Position.Trim(),
                ConsentToDataProcessing = ConsentToDataProcessing
            };

            ParticipantService.AddParticipant(participant);

            await Application.Current.MainPage.DisplayAlert(
                "Успех",
                $"Участник {participant.FullName} успешно зарегистрирован!",
                "OK");

            // Очистка формы
            ClearForm();

            // Переход к списку участников
            await Application.Current.MainPage.Navigation.PushAsync(new ParticipantsListPage());
        }

        private async void OnViewParticipants()
        {
            await Application.Current.MainPage.Navigation.PushAsync(new ParticipantsListPage());
        }

        private void ClearForm()
        {
            LastName = string.Empty;
            FirstName = string.Empty;
            MiddleName = string.Empty;
            BirthDate = DateTime.Now.AddYears(-20);
            Email = string.Empty;
            Phone = string.Empty;
            Organization = string.Empty;
            Position = string.Empty;
            ConsentToDataProcessing = false;
            ErrorMessage = string.Empty;
            IsErrorVisible = false;
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
