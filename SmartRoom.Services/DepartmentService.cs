using System.Linq;
using SmartRoom.Data.Infrastructure;
using SmartRoom.Domain.Entities;

namespace SmartRoom.Services
{
    public class DepartmentService : Service<Department>
    {
        public DepartmentService()
        {
        }

        public DepartmentService(IUnitOfWork unitOfWork)
            : base(unitOfWork)
        {
        }

        public int Add(string name)
        {
            string normalizedName = ServiceValidation.RequiredText(name, "Le nom du département est obligatoire.");
            EnsureUniqueName(normalizedName, null);

            Department department = new Department { Name = normalizedName };
            Repository.Add(department);
            Commit();
            return department.DepartmentId;
        }

        public void Update(int departmentId, string name)
        {
            Department department = GetDepartment(departmentId);
            string normalizedName = ServiceValidation.RequiredText(name, "Le nom du département est obligatoire.");
            EnsureUniqueName(normalizedName, departmentId);

            department.Name = normalizedName;
            Repository.Update(department);
            Commit();
        }

        public override void Delete(int departmentId)
        {
            Department department = GetDepartment(departmentId);
            bool hasTeachers = UnitOfWork.GetRepository<Teacher>()
                .Query()
                .Any(teacher => teacher.DepartmentId == departmentId);

            if (hasTeachers)
            {
                throw new BusinessException(
                    "Ce département contient encore des enseignants et ne peut pas être supprimé.");
            }

            Repository.Delete(department);
            Commit();
        }

        private Department GetDepartment(int departmentId)
        {
            Department department = Repository.GetById(departmentId);
            if (department == null)
            {
                throw new BusinessException("Le département demandé est introuvable.");
            }

            return department;
        }

        private void EnsureUniqueName(string name, int? exceptDepartmentId)
        {
            bool exists = Repository.Query()
                .Any(department => department.Name.ToLower() == name.ToLower()
                    && (!exceptDepartmentId.HasValue
                        || department.DepartmentId != exceptDepartmentId.Value));

            if (exists)
            {
                throw new BusinessException("Un département portant ce nom existe déjà.");
            }
        }
    }
}
