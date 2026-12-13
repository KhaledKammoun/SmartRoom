using System;
using System.Collections.Generic;
using System.Data.Entity;
using SmartRoom.Domain.Entities;
using SmartRoom.Domain.Enums;
using SmartRoom.Domain.Security;

namespace SmartRoom.Data
{
    public class SmartRoomInitializer : DropCreateDatabaseIfModelChanges<SmartRoomContext>
    {
        protected override void Seed(SmartRoomContext context)
        {
            Department informatique = new Department { Name = "Informatique" };
            Department multimedia = new Department { Name = "Multimédia" };
            Department mathematiques = new Department { Name = "Mathématiques" };
            context.Departments.AddRange(new[] { informatique, multimedia, mathematiques });

            Equipment videoprojecteur = new Equipment { Name = "Vidéoprojecteur" };
            Equipment tableauInteractif = new Equipment { Name = "Tableau interactif" };
            Equipment ordinateurs = new Equipment { Name = "Ordinateurs" };
            Equipment climatisation = new Equipment { Name = "Climatisation" };
            Equipment sonorisation = new Equipment { Name = "Sonorisation" };
            context.Equipments.AddRange(new[]
            {
                videoprojecteur,
                tableauInteractif,
                ordinateurs,
                climatisation,
                sonorisation
            });

            Administrator administrator = new Administrator
            {
                FirstName = "Administrateur",
                LastName = "ISIMS",
                Email = "admin@isims.tn",
                Password = PasswordHasher.Hash("Admin@123"),
                Matricule = "ADM-001"
            };
            context.Users.Add(administrator);

            List<Teacher> teachers = new List<Teacher>
            {
                CreateTeacher("Amine", "Ben Salem", "amine.bensalem@isims.tn", "ENS-001", informatique),
                CreateTeacher("Nour", "Trabelsi", "nour.trabelsi@isims.tn", "ENS-002", multimedia),
                CreateTeacher("Yassine", "Jlassi", "yassine.jlassi@isims.tn", "ENS-003", mathematiques),
                CreateTeacher("Sarra", "Gharbi", "sarra.gharbi@isims.tn", "ENS-004", informatique)
            };
            foreach (Teacher teacher in teachers)
            {
                context.Users.Add(teacher);
            }

            LectureRoom amphiA = new LectureRoom
            {
                Name = "Amphi A",
                Building = "Bloc A",
                Capacity = 200,
                IsActive = true,
                IsAmphitheatre = true
            };
            LectureRoom amphiB = new LectureRoom
            {
                Name = "Amphi B",
                Building = "Bloc A",
                Capacity = 150,
                IsActive = true,
                IsAmphitheatre = true
            };
            LectureRoom s11 = CreateLectureRoom("S11", "Bloc A", 40);
            LectureRoom s12 = CreateLectureRoom("S12", "Bloc A", 35);
            LectureRoom s21 = CreateLectureRoom("S21", "Bloc B", 30);

            Laboratory laboInfo1 = new Laboratory
            {
                Name = "Labo Info 1",
                Building = "Bloc B",
                Capacity = 25,
                IsActive = true,
                NbComputers = 25,
                Specialty = "Développement"
            };
            Laboratory laboInfo2 = new Laboratory
            {
                Name = "Labo Info 2",
                Building = "Bloc B",
                Capacity = 20,
                IsActive = true,
                NbComputers = 20,
                Specialty = "Réseaux"
            };
            Laboratory laboMultimedia = new Laboratory
            {
                Name = "Labo Multimédia",
                Building = "Bloc C",
                Capacity = 18,
                IsActive = true,
                NbComputers = 18,
                Specialty = "Multimédia"
            };
            LectureRoom s99 = CreateLectureRoom("S99", "Bloc C", 20);
            s99.IsActive = false;

            AddEquipments(amphiA, videoprojecteur, tableauInteractif, climatisation, sonorisation);
            AddEquipments(amphiB, videoprojecteur, tableauInteractif, climatisation, sonorisation);
            AddEquipments(s11, videoprojecteur, tableauInteractif, climatisation);
            AddEquipments(s12, videoprojecteur, tableauInteractif);
            AddEquipments(s21, videoprojecteur, climatisation);
            AddEquipments(laboInfo1, ordinateurs, videoprojecteur, climatisation);
            AddEquipments(laboInfo2, ordinateurs, tableauInteractif, climatisation);
            AddEquipments(laboMultimedia, ordinateurs, videoprojecteur, sonorisation);
            AddEquipments(s99, videoprojecteur);

            List<Room> rooms = new List<Room>
            {
                amphiA,
                amphiB,
                s11,
                s12,
                s21,
                laboInfo1,
                laboInfo2,
                laboMultimedia,
                s99
            };
            context.Rooms.AddRange(rooms);

            StudentGroup ditwm = new StudentGroup { Name = "D-ITWM", Size = 28 };
            StudentGroup ing2Gl = new StudentGroup { Name = "ING2-GL", Size = 35 };
            StudentGroup lsi3 = new StudentGroup { Name = "LSI3", Size = 40 };
            StudentGroup mpwm1 = new StudentGroup { Name = "MPWM1", Size = 22 };
            context.StudentGroups.AddRange(new[] { ditwm, ing2Gl, lsi3, mpwm1 });

            DateTime monday = GetMonday(DateTime.Today);
            List<Reservation> reservations = new List<Reservation>
            {
                CreateReservation(monday, 8, 10, teachers[0], amphiA, ditwm, 28, ReservationPurpose.Lecture, ReservationStatus.Confirmed),
                CreateReservation(monday, 10, 12, teachers[1], s11, ing2Gl, 35, ReservationPurpose.Practical, ReservationStatus.Confirmed),
                CreateReservation(monday, 14, 16, teachers[2], laboInfo1, mpwm1, 22, ReservationPurpose.Practical, ReservationStatus.Confirmed),

                CreateReservation(monday.AddDays(1), 8, 10, teachers[1], amphiB, lsi3, 40, ReservationPurpose.Lecture, ReservationStatus.Confirmed),
                CreateReservation(monday.AddDays(1), 10, 12, teachers[2], s12, mpwm1, 22, ReservationPurpose.Exam, ReservationStatus.Confirmed),
                CreateReservation(monday.AddDays(1), 14, 16, teachers[3], laboMultimedia, null, 18, ReservationPurpose.Practical, ReservationStatus.Confirmed),

                CreateReservation(monday.AddDays(2), 8, 10, teachers[0], s21, ditwm, 28, ReservationPurpose.Lecture, ReservationStatus.Confirmed),
                CreateReservation(monday.AddDays(2), 10, 12, teachers[3], laboInfo2, null, 20, ReservationPurpose.Practical, ReservationStatus.Confirmed),
                CreateReservation(monday.AddDays(2), 14, 16, teachers[2], amphiA, ing2Gl, 35, ReservationPurpose.Exam, ReservationStatus.Confirmed),

                CreateReservation(monday.AddDays(3), 8, 10, teachers[1], s11, lsi3, 40, ReservationPurpose.Lecture, ReservationStatus.Confirmed),
                CreateReservation(monday.AddDays(3), 10, 12, teachers[0], laboMultimedia, null, 18, ReservationPurpose.Practical, ReservationStatus.Confirmed),
                CreateReservation(monday.AddDays(3), 14, 16, teachers[3], s12, mpwm1, 22, ReservationPurpose.Meeting, ReservationStatus.Confirmed),

                CreateReservation(monday.AddDays(4), 8, 10, teachers[2], amphiB, ing2Gl, 35, ReservationPurpose.Lecture, ReservationStatus.Confirmed),
                CreateReservation(monday.AddDays(4), 10, 12, teachers[0], s21, mpwm1, 22, ReservationPurpose.Exam, ReservationStatus.Confirmed),

                CreateReservation(monday.AddDays(5), 8, 10, teachers[1], laboInfo1, mpwm1, 22, ReservationPurpose.Practical, ReservationStatus.Confirmed),

                CreateReservation(monday.AddDays(4), 14, 16, teachers[1], s12, ing2Gl, 35, ReservationPurpose.Lecture, ReservationStatus.Cancelled),
                CreateReservation(monday.AddDays(5), 10, 12, teachers[2], s21, mpwm1, 22, ReservationPurpose.Practical, ReservationStatus.Cancelled)
            };
            context.Reservations.AddRange(reservations);

            base.Seed(context);
        }

        private static Teacher CreateTeacher(
            string firstName,
            string lastName,
            string email,
            string phone,
            Department department)
        {
            return new Teacher
            {
                FirstName = firstName,
                LastName = lastName,
                Email = email,
                Password = PasswordHasher.Hash("Teacher@123"),
                Phone = phone,
                Department = department
            };
        }

        private static LectureRoom CreateLectureRoom(string name, string building, int capacity)
        {
            return new LectureRoom
            {
                Name = name,
                Building = building,
                Capacity = capacity,
                IsActive = true,
                IsAmphitheatre = false
            };
        }

        private static void AddEquipments(Room room, params Equipment[] equipments)
        {
            foreach (Equipment equipment in equipments)
            {
                room.Equipments.Add(equipment);
            }
        }

        private static Reservation CreateReservation(
            DateTime date,
            int startHour,
            int endHour,
            Teacher teacher,
            Room room,
            StudentGroup group,
            int numberOfStudents,
            ReservationPurpose purpose,
            ReservationStatus status)
        {
            return new Reservation
            {
                Date = date.Date,
                StartTime = TimeSpan.FromHours(startHour),
                EndTime = TimeSpan.FromHours(endHour),
                NumberOfStudents = numberOfStudents,
                Purpose = purpose,
                Status = status,
                CreatedAt = DateTime.Now,
                Teacher = teacher,
                Room = room,
                Group = group
            };
        }

        private static DateTime GetMonday(DateTime date)
        {
            int daysSinceMonday = ((int)date.DayOfWeek + 6) % 7;
            return date.Date.AddDays(-daysSinceMonday);
        }
    }
}
