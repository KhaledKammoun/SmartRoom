using System;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using SmartRoom.Data.Infrastructure;
using SmartRoom.Domain.Entities;
using SmartRoom.Domain.Enums;
using SmartRoom.Domain.Security;

namespace SmartRoom.Services
{
    public class TeacherService : Service<Teacher>
    {
        public TeacherService()
        {
        }

        public TeacherService(IUnitOfWork unitOfWork)
            : base(unitOfWork)
        {
        }

        public int Add(
            string firstName,
            string lastName,
            string email,
            string plainPassword,
            string phone,
            int departmentId)
        {
            string normalizedFirstName = ServiceValidation.RequiredText(firstName, "Le prénom est obligatoire.");
            string normalizedLastName = ServiceValidation.RequiredText(lastName, "Le nom est obligatoire.");
            string normalizedEmail = NormalizeEmail(email);

            if (string.IsNullOrWhiteSpace(plainPassword))
            {
                throw new BusinessException("Le mot de passe est obligatoire.");
            }

            EnsureUniqueEmail(normalizedEmail, null);
            Department department = GetDepartment(departmentId);

            Teacher teacher = new Teacher
            {
                FirstName = normalizedFirstName,
                LastName = normalizedLastName,
                Email = normalizedEmail,
                Password = PasswordHasher.Hash(plainPassword),
                Phone = phone,
                DepartmentId = department.DepartmentId,
                Department = department
            };

            Repository.Add(teacher);
            Commit();
            return teacher.UserId;
        }

        public void Update(
            int teacherId,
            string firstName,
            string lastName,
            string email,
            string phone,
            int departmentId,
            string newPassword = null)
        {
            Teacher teacher = GetTeacher(teacherId);
            string normalizedFirstName = ServiceValidation.RequiredText(firstName, "Le prénom est obligatoire.");
            string normalizedLastName = ServiceValidation.RequiredText(lastName, "Le nom est obligatoire.");
            string normalizedEmail = NormalizeEmail(email);

            EnsureUniqueEmail(normalizedEmail, teacherId);
            Department department = GetDepartment(departmentId);

            teacher.FirstName = normalizedFirstName;
            teacher.LastName = normalizedLastName;
            teacher.Email = normalizedEmail;
            teacher.Phone = phone;
            teacher.DepartmentId = department.DepartmentId;
            teacher.Department = department;

            if (!string.IsNullOrWhiteSpace(newPassword))
            {
                teacher.Password = PasswordHasher.Hash(newPassword);
            }

            Repository.Update(teacher);
            Commit();
        }

        public override void Delete(int teacherId)
        {
            Teacher teacher = GetTeacher(teacherId);
            DateTime now = DateTime.Now;

            bool hasFutureConfirmedReservations = UnitOfWork.GetRepository<Reservation>()
                .Query()
                .Any(reservation =>
                    reservation.TeacherId == teacherId
                    && reservation.Status == ReservationStatus.Confirmed
                    && (reservation.Date > now.Date
                        || (reservation.Date == now.Date && reservation.EndTime > now.TimeOfDay)));

            if (hasFutureConfirmedReservations)
            {
                throw new BusinessException(
                    "Cet enseignant possède des réservations confirmées à venir et ne peut pas être supprimé.");
            }

            IRepositoryBase<Reservation> reservationRepository = UnitOfWork.GetRepository<Reservation>();
            foreach (Reservation reservation in reservationRepository.Query()
                .Where(item => item.TeacherId == teacherId)
                .ToList())
            {
                reservationRepository.Delete(reservation);
            }

            Repository.Delete(teacher);
            Commit();
        }

        private Teacher GetTeacher(int teacherId)
        {
            Teacher teacher = Repository.GetById(teacherId);
            if (teacher == null)
            {
                throw new BusinessException("L'enseignant demandé est introuvable.");
            }

            return teacher;
        }

        private Department GetDepartment(int departmentId)
        {
            Department department = UnitOfWork.GetRepository<Department>().GetById(departmentId);
            if (department == null)
            {
                throw new BusinessException("Le département demandé est introuvable.");
            }

            return department;
        }

        private void EnsureUniqueEmail(string email, int? exceptUserId)
        {
            string normalizedEmail = email.ToLowerInvariant();
            bool exists = UnitOfWork.GetRepository<User>()
                .Query()
                .Any(user => user.Email.ToLower() == normalizedEmail
                    && (!exceptUserId.HasValue || user.UserId != exceptUserId.Value));

            if (exists)
            {
                throw new BusinessException("Cette adresse e-mail est déjà utilisée.");
            }
        }

        private static string NormalizeEmail(string email)
        {
            string normalizedEmail = ServiceValidation.RequiredText(email, "L'adresse e-mail est obligatoire.");
            if (!new EmailAddressAttribute().IsValid(normalizedEmail))
            {
                throw new BusinessException("L'adresse e-mail n'est pas valide.");
            }

            return normalizedEmail;
        }
    }
}
