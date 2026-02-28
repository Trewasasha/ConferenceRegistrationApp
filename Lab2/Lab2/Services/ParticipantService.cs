using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Lab2.Models;

namespace Lab2.Services
{
    public static class ParticipantService
    {
        private static ObservableCollection<Participant> _participants = new ObservableCollection<Participant>();

        public static ObservableCollection<Participant> Participants => _participants;

        public static void AddParticipant(Participant participant)
        {
            participant.RegistrationDate = DateTime.Now;
            _participants.Add(participant);
        }

        public static void RemoveParticipant(Participant participant)
        {
            _participants.Remove(participant);
        }

        public static void ClearParticipants()
        {
            _participants.Clear();
        }
    }
}
