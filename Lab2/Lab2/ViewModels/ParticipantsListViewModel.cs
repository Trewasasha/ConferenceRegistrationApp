using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using Lab2.Models;
using Lab2.Services;
using Xamarin.Forms;

namespace Lab2.ViewModels
{
    public class ParticipantsListViewModel : INotifyPropertyChanged
    {
        private ObservableCollection<Participant> _participants;
        private bool _isListEmpty;
        private string _emptyMessage;

        public ObservableCollection<Participant> Participants
        {
            get => _participants;
            set
            {
                _participants = value;
                OnPropertyChanged();
            }
        }

        public bool IsListEmpty
        {
            get => _isListEmpty;
            set
            {
                _isListEmpty = value;
                OnPropertyChanged();
            }
        }

        public string EmptyMessage
        {
            get => _emptyMessage;
            set
            {
                _emptyMessage = value;
                OnPropertyChanged();
            }
        }

        public ICommand DeleteParticipantCommand { get; }
        public ICommand ClearAllCommand { get; }
        public ICommand BackToRegistrationCommand { get; }

        public ParticipantsListViewModel()
        {
            Participants = ParticipantService.Participants;
            Participants.CollectionChanged += (s, e) => UpdateEmptyState();
            
            DeleteParticipantCommand = new Command<Participant>(OnDeleteParticipant);
            ClearAllCommand = new Command(OnClearAll, () => Participants.Count > 0);
            BackToRegistrationCommand = new Command(OnBackToRegistration);

            UpdateEmptyState();
        }

        private void UpdateEmptyState()
        {
            IsListEmpty = Participants.Count == 0;
            EmptyMessage = "Список зарегистрированных участников пуст";
            ((Command)ClearAllCommand).ChangeCanExecute();
        }

        private async void OnDeleteParticipant(Participant participant)
        {
            if (participant == null) return;

            bool confirm = await Application.Current.MainPage.DisplayAlert(
                "Подтверждение",
                $"Удалить участника {participant.FullName}?",
                "Да",
                "Нет");

            if (confirm)
            {
                ParticipantService.RemoveParticipant(participant);
            }
        }

        private async void OnClearAll()
        {
            bool confirm = await Application.Current.MainPage.DisplayAlert(
                "Подтверждение",
                "Удалить всех зарегистрированных участников?",
                "Да",
                "Нет");

            if (confirm)
            {
                ParticipantService.ClearParticipants();
            }
        }

        private async void OnBackToRegistration()
        {
            await Application.Current.MainPage.Navigation.PopAsync();
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
