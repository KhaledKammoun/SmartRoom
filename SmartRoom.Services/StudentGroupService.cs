using System.Linq;
using SmartRoom.Data.Infrastructure;
using SmartRoom.Domain.Entities;

namespace SmartRoom.Services
{
    public class StudentGroupService : Service<StudentGroup>
    {
        public StudentGroupService()
        {
        }

        public StudentGroupService(IUnitOfWork unitOfWork)
            : base(unitOfWork)
        {
        }

        public int Add(string name, int size)
        {
            string normalizedName = ServiceValidation.RequiredText(name, "Le nom du groupe est obligatoire.");
            EnsureUniqueName(normalizedName, null);
            EnsureValidSize(size);

            StudentGroup studentGroup = new StudentGroup
            {
                Name = normalizedName,
                Size = size
            };

            Repository.Add(studentGroup);
            Commit();
            return studentGroup.GroupId;
        }

        public void Update(int groupId, string name, int size)
        {
            StudentGroup studentGroup = GetStudentGroup(groupId);
            string normalizedName = ServiceValidation.RequiredText(name, "Le nom du groupe est obligatoire.");
            EnsureUniqueName(normalizedName, groupId);
            EnsureValidSize(size);

            studentGroup.Name = normalizedName;
            studentGroup.Size = size;
            Repository.Update(studentGroup);
            Commit();
        }

        public override void Delete(int groupId)
        {
            StudentGroup studentGroup = GetStudentGroup(groupId);
            foreach (Reservation reservation in UnitOfWork.GetRepository<Reservation>()
                .Query()
                .Where(item => item.GroupId == groupId)
                .ToList())
            {
                reservation.Group = null;
                reservation.GroupId = null;
            }

            Repository.Delete(studentGroup);
            Commit();
        }

        private StudentGroup GetStudentGroup(int groupId)
        {
            StudentGroup studentGroup = Repository.GetById(groupId);
            if (studentGroup == null)
            {
                throw new BusinessException("Le groupe demandé est introuvable.");
            }

            return studentGroup;
        }

        private void EnsureUniqueName(string name, int? exceptGroupId)
        {
            bool exists = Repository.Query()
                .Any(studentGroup => studentGroup.Name.ToLower() == name.ToLower()
                    && (!exceptGroupId.HasValue || studentGroup.GroupId != exceptGroupId.Value));

            if (exists)
            {
                throw new BusinessException("Un groupe portant ce nom existe déjà.");
            }
        }

        private static void EnsureValidSize(int size)
        {
            if (size < 1 || size > 500)
            {
                throw new BusinessException("L'effectif doit être compris entre 1 et 500.");
            }
        }
    }
}
