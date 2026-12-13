using System;
using SmartRoom.Domain.Enums;

namespace SmartRoom.Domain.Extensions
{
    public static class EnumLabels
    {
        public static string ToFrenchLabel(this ReservationPurpose purpose)
        {
            switch (purpose)
            {
                case ReservationPurpose.Lecture:
                    return "Cours";
                case ReservationPurpose.Practical:
                    return "TP";
                case ReservationPurpose.Exam:
                    return "Examen";
                case ReservationPurpose.Meeting:
                    return "Réunion";
                default:
                    throw new ArgumentOutOfRangeException("purpose", purpose, "Le type de réservation n'est pas reconnu.");
            }
        }

        public static string ToFrenchLabel(this ReservationStatus status)
        {
            switch (status)
            {
                case ReservationStatus.Confirmed:
                    return "Confirmée";
                case ReservationStatus.Cancelled:
                    return "Annulée";
                default:
                    throw new ArgumentOutOfRangeException("status", status, "Le statut de réservation n'est pas reconnu.");
            }
        }
    }
}
