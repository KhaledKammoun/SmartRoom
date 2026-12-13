using System;
using System.Collections.Generic;
using System.Linq;
using SmartRoom.Data.Infrastructure;
using SmartRoom.Domain.Entities;

namespace SmartRoom.Services
{
    public class RoomService : Service<Room>
    {
        public RoomService()
        {
        }

        public RoomService(IUnitOfWork unitOfWork)
            : base(unitOfWork)
        {
        }

        public int AddLectureRoom(
            string name,
            string building,
            int capacity,
            bool isActive,
            bool isAmphitheatre)
        {
            string normalizedName = ServiceValidation.RequiredText(name, "Le nom de la salle est obligatoire.");
            EnsureUniqueName(normalizedName, null);
            EnsureValidCapacity(capacity);

            LectureRoom room = new LectureRoom
            {
                Name = normalizedName,
                Building = building,
                Capacity = capacity,
                IsActive = isActive,
                IsAmphitheatre = isAmphitheatre
            };

            UnitOfWork.GetRepository<LectureRoom>().Add(room);
            Commit();
            return room.RoomId;
        }

        public int AddLaboratory(
            string name,
            string building,
            int capacity,
            bool isActive,
            int numberOfComputers,
            string specialty)
        {
            string normalizedName = ServiceValidation.RequiredText(name, "Le nom de la salle est obligatoire.");
            EnsureUniqueName(normalizedName, null);
            EnsureValidCapacity(capacity);
            EnsureValidComputerCount(numberOfComputers);

            Laboratory room = new Laboratory
            {
                Name = normalizedName,
                Building = building,
                Capacity = capacity,
                IsActive = isActive,
                NbComputers = numberOfComputers,
                Specialty = specialty
            };

            UnitOfWork.GetRepository<Laboratory>().Add(room);
            Commit();
            return room.RoomId;
        }

        public void UpdateLectureRoom(
            int roomId,
            string name,
            string building,
            int capacity,
            bool isActive,
            bool isAmphitheatre)
        {
            LectureRoom room = GetLectureRoom(roomId);
            string normalizedName = ServiceValidation.RequiredText(name, "Le nom de la salle est obligatoire.");
            EnsureUniqueName(normalizedName, roomId);
            EnsureValidCapacity(capacity);

            room.Name = normalizedName;
            room.Building = building;
            room.Capacity = capacity;
            room.IsActive = isActive;
            room.IsAmphitheatre = isAmphitheatre;

            UnitOfWork.GetRepository<LectureRoom>().Update(room);
            Commit();
        }

        public void UpdateLaboratory(
            int roomId,
            string name,
            string building,
            int capacity,
            bool isActive,
            int numberOfComputers,
            string specialty)
        {
            Laboratory room = GetLaboratory(roomId);
            string normalizedName = ServiceValidation.RequiredText(name, "Le nom de la salle est obligatoire.");
            EnsureUniqueName(normalizedName, roomId);
            EnsureValidCapacity(capacity);
            EnsureValidComputerCount(numberOfComputers);

            room.Name = normalizedName;
            room.Building = building;
            room.Capacity = capacity;
            room.IsActive = isActive;
            room.NbComputers = numberOfComputers;
            room.Specialty = specialty;

            UnitOfWork.GetRepository<Laboratory>().Update(room);
            Commit();
        }

        public override void Delete(int id)
        {
            Room room = Repository.GetById(id);
            if (room == null)
            {
                throw new BusinessException("La salle demandée est introuvable.");
            }

            bool hasReservations = UnitOfWork.GetRepository<Reservation>()
                .Query()
                .Any(reservation => reservation.RoomId == id);

            if (hasReservations)
            {
                throw new BusinessException(
                    "Cette salle possède des réservations. Désactivez-la au lieu de la supprimer.");
            }

            Repository.Delete(room);
            Commit();
        }

        public IEnumerable<Room> GetActive()
        {
            return Repository.Query()
                .Where(room => room.IsActive)
                .ToList();
        }

        public IEnumerable<Room> Search(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                return GetAll();
            }

            string searchText = text.Trim();
            return Repository.Query()
                .Where(room => room.Name.Contains(searchText) || room.Building.Contains(searchText))
                .ToList();
        }

        public void SetEquipments(int roomId, IEnumerable<int> equipmentIds)
        {
            Room room = Repository.GetById(roomId);
            if (room == null)
            {
                throw new BusinessException("La salle demandée est introuvable.");
            }

            List<int> requestedIds = equipmentIds == null
                ? new List<int>()
                : equipmentIds.Distinct().ToList();

            List<Equipment> equipments = UnitOfWork.GetRepository<Equipment>()
                .Query()
                .Where(equipment => requestedIds.Contains(equipment.EquipmentId))
                .ToList();

            if (equipments.Count != requestedIds.Count)
            {
                throw new BusinessException("Un ou plusieurs équipements sélectionnés sont introuvables.");
            }

            room.Equipments.Clear();
            foreach (Equipment equipment in equipments)
            {
                room.Equipments.Add(equipment);
            }

            Repository.Update(room);
            Commit();
        }

        public void Deactivate(int roomId)
        {
            Room room = GetRoom(roomId);
            room.IsActive = false;
            Repository.Update(room);
            Commit();
        }

        public void Activate(int roomId)
        {
            Room room = GetRoom(roomId);
            room.IsActive = true;
            Repository.Update(room);
            Commit();
        }

        private Room GetRoom(int roomId)
        {
            Room room = Repository.GetById(roomId);
            if (room == null)
            {
                throw new BusinessException("La salle demandée est introuvable.");
            }

            return room;
        }

        private LectureRoom GetLectureRoom(int roomId)
        {
            LectureRoom room = UnitOfWork.GetRepository<LectureRoom>().GetById(roomId);
            if (room == null)
            {
                throw new BusinessException("La salle de cours demandée est introuvable.");
            }

            return room;
        }

        private Laboratory GetLaboratory(int roomId)
        {
            Laboratory room = UnitOfWork.GetRepository<Laboratory>().GetById(roomId);
            if (room == null)
            {
                throw new BusinessException("Le laboratoire demandé est introuvable.");
            }

            return room;
        }

        private void EnsureUniqueName(string name, int? exceptRoomId)
        {
            bool exists = Repository.Query()
                .Any(room => room.Name.ToLower() == name.ToLower()
                    && (!exceptRoomId.HasValue || room.RoomId != exceptRoomId.Value));

            if (exists)
            {
                throw new BusinessException("Une salle portant ce nom existe déjà.");
            }
        }

        private static void EnsureValidCapacity(int capacity)
        {
            if (capacity < 1 || capacity > 500)
            {
                throw new BusinessException("La capacité doit être comprise entre 1 et 500.");
            }
        }

        private static void EnsureValidComputerCount(int numberOfComputers)
        {
            if (numberOfComputers < 0 || numberOfComputers > 200)
            {
                throw new BusinessException("Le nombre d'ordinateurs doit être compris entre 0 et 200.");
            }
        }
    }
}
