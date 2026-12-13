using DataSourceLayer.Data;
using DomainLayer.Entity;
using DomainLayer.Interface;

namespace DataSourceLayer.Gateway
{
    public class NurseTDG : INurseTDG
    {
        private readonly DataContext _context;

        public NurseTDG(DataContext context)
        {
            _context = context;
        }

        public List<Nurse> FetchAllNurses()
        {
            return _context.Nurses.ToList();
        }

        public Nurse FetchNurseByIdentifier(string identifier)
        {
            var nurse = _context.Nurses.ToList();
            return nurse.SingleOrDefault(a => (string)a.GetNurseDetails()["Identifier"] == identifier);
        }

        public void AddNurse(Nurse newNurse)
        {
            _context.Nurses.Add(newNurse);
            _context.SaveChanges();
        }

        public void UpdateNurse(Nurse existingNurse)
        {
            _context.Nurses.Update(existingNurse);
            _context.SaveChanges();
        }

        public void DeleteNurse(string identifier)
        {
            var existingNurse = _context.Nurses.FirstOrDefault(e => e.Identifier == identifier);
            if (existingNurse != null)
            {
                _context.Nurses.Remove(existingNurse);
                _context.SaveChanges();
            }
        }
    }
}
