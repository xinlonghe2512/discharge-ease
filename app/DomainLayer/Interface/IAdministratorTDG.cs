using DomainLayer.Entity;

namespace DomainLayer.Interface
{
    public interface IAdministratorTDG
    {
        public List<Administrator> FetchAllAdministrators();

        public Administrator FetchAdministratorByIdentifier(string identifier);

        public void AddAdministrator(Administrator newAdministrator);

        public void UpdateAdministrator(Administrator existingAdministrator);

        public void DeleteAdministrator(string identifier);
    }
}
