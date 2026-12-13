using DomainLayer.Entity;
using DomainLayer.Interface;
using DataSourceLayer.Data;

namespace DataSourceLayer.Gateway
{
    public class DoctorTDG : IDoctorTDG
    {
        private readonly DataContext _context;

        public DoctorTDG(DataContext context)
        {
            _context = context;
        }

        public List<Doctor> FetchAllDoctors()
        {
            return _context.Doctors.ToList();
        }

        public Doctor FetchDoctorByIdentifier(string identifier)
        {
            var doctor = _context.Doctors.ToList();
            return doctor.SingleOrDefault(a => (string)a.GetDoctorDetails()["Identifier"] == identifier);
        }

        public void AddDoctor(Doctor newDoctor)
        {
            _context.Doctors.Add(newDoctor);
            _context.SaveChanges();
        }

        public void UpdateDoctor(Doctor existingDoctor)
        {
            _context.Doctors.Update(existingDoctor);
            _context.SaveChanges();
        }

        public void DeleteDoctor(string identifier)
        {
            var existingDoctor = _context.Doctors.FirstOrDefault(e => e.Identifier == identifier);
            if (existingDoctor != null)
            {
                _context.Doctors.Remove(existingDoctor);
                _context.SaveChanges();
            }
        }
    }
}
