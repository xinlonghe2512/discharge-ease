using DataSourceLayer.Data;
using DomainLayer.Entity;
using DomainLayer.Interface;

namespace DataSourceLayer.Gateway
{
    public class PatientTDG : IPatientTDG
    {
        private readonly DataContext _context;

        public PatientTDG(DataContext context)
        {
            _context = context;
        }

        public List<Patient> FetchAllPatients()
        {
            return _context.Patients.ToList();
        }

        public Patient FetchPatientByIdentifier(string identifier)
        {
            var patient = _context.Patients.ToList();
            return patient.SingleOrDefault(a => (string)a.GetPatientDetails()["Identifier"] == identifier);
        }

        public void AddPatient(Patient newPatient)
        {
            _context.Patients.Add(newPatient);
            _context.SaveChanges();
        }

        public void UpdatePatient(Patient existingNurse)
        {
            _context.Patients.Update(existingNurse);
            _context.SaveChanges();
        }

        public void DeletePatient(string identifier)
        {
            var existingPatient = _context.Patients.FirstOrDefault(e => e.Identifier == identifier);
            if (existingPatient != null)
            {
                _context.Patients.Remove(existingPatient);
                _context.SaveChanges();
            }
        }
    }
}
