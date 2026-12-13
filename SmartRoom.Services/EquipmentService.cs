using System.Linq;
using SmartRoom.Data.Infrastructure;
using SmartRoom.Domain.Entities;

namespace SmartRoom.Services
{
    public class EquipmentService : Service<Equipment>
    {
        public EquipmentService()
        {
        }

        public EquipmentService(IUnitOfWork unitOfWork)
            : base(unitOfWork)
        {
        }

        public int Add(string name)
        {
            string normalizedName = ServiceValidation.RequiredText(name, "Le nom de l'équipement est obligatoire.");
            EnsureUniqueName(normalizedName, null);

            Equipment equipment = new Equipment { Name = normalizedName };
            Repository.Add(equipment);
            Commit();
            return equipment.EquipmentId;
        }

        public void Update(int equipmentId, string name)
        {
            Equipment equipment = GetEquipment(equipmentId);
            string normalizedName = ServiceValidation.RequiredText(name, "Le nom de l'équipement est obligatoire.");
            EnsureUniqueName(normalizedName, equipmentId);

            equipment.Name = normalizedName;
            Repository.Update(equipment);
            Commit();
        }

        public override void Delete(int equipmentId)
        {
            Repository.Delete(GetEquipment(equipmentId));
            Commit();
        }

        public bool Exists(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                return false;
            }

            string normalizedName = name.Trim().ToLowerInvariant();
            return Repository.Query()
                .Any(equipment => equipment.Name.ToLower() == normalizedName);
        }

        private Equipment GetEquipment(int equipmentId)
        {
            Equipment equipment = Repository.GetById(equipmentId);
            if (equipment == null)
            {
                throw new BusinessException("L'équipement demandé est introuvable.");
            }

            return equipment;
        }

        private void EnsureUniqueName(string name, int? exceptEquipmentId)
        {
            bool exists = Repository.Query()
                .Any(equipment => equipment.Name.ToLower() == name.ToLower()
                    && (!exceptEquipmentId.HasValue
                        || equipment.EquipmentId != exceptEquipmentId.Value));

            if (exists)
            {
                throw new BusinessException("Un équipement portant ce nom existe déjà.");
            }
        }
    }
}
