using DomainLayer.Entity;
using DomainLayer.Interface;
using DataSourceLayer.Data;

namespace DataSourceLayer.Gateway
{
    public class AdministratorTDG : IAdministratorTDG
    {
        private readonly DataContext _context;

        public AdministratorTDG(DataContext context)
        {
            _context = context;
        }

        public Administrator FetchAdministratorByIdentifier(string identifier)
        {
            var administrators = _context.Administrators.ToList(); // Materialize the query results
            return administrators.SingleOrDefault(a => (string)a.GetAdministratorDetails()["Identifier"] == identifier);
        }

        public List<Administrator> FetchAllAdministrators()
        {
            return _context.Administrators.ToList();
        }

        public void AddAdministrator(Administrator newAdministrator)
        {
            _context.Administrators.Add(newAdministrator);
            _context.SaveChanges();
        }

        public void UpdateAdministrator(Administrator existingAdministrator)
        {
            _context.Administrators.Update(existingAdministrator);
            _context.SaveChanges();
        }

        public void DeleteAdministrator(string identifier)
        {
            var existingAdministrator = _context.Administrators.FirstOrDefault(e => e.Identifier == identifier);
            if (existingAdministrator != null)
            {
                _context.Administrators.Remove(existingAdministrator);
                _context.SaveChanges();
            }
        }
    }
}
