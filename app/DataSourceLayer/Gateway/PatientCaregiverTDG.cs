using DataSourceLayer.Data;
using DomainLayer.Entity;
using DomainLayer.Interface;

namespace DataSourceLayer.Gateway
{
    public class PatientCaregiverTDG : IPatientCaregiverTDG
    {
        private readonly DataContext _context;

        public PatientCaregiverTDG(DataContext context)
        {
            _context = context;
        }

        public List<PatientCaregiver> FetchAllPatientCaregivers()
        {
            return _context.PatientCaregivers.ToList();
        }

        public PatientCaregiver FetchPatientCaregiverByIdentifier(string identifier)
        {
            var patient = _context.PatientCaregivers.ToList();
            return patient.SingleOrDefault(a => (string)a.GetPatientCaregiverDetails()["Identifier"] == identifier);
        }

        public void AddPatientCaregiver(PatientCaregiver newPatientCaregiver)
        {
            _context.PatientCaregivers.Add(newPatientCaregiver);
            _context.SaveChanges();
        }

        public void UpdatePatientCaregiver(PatientCaregiver existingPatientCaregiver)
        {
            _context.PatientCaregivers.Update(existingPatientCaregiver);
            _context.SaveChanges();
        }

        public void DeletePatientCaregiver(string identifier)
        {
            var existingPatientCaregiver = _context.PatientCaregivers.FirstOrDefault(e => e.Identifier == identifier);
            if (existingPatientCaregiver != null)
            {
                _context.PatientCaregivers.Remove(existingPatientCaregiver);
                _context.SaveChanges();
            }
        }
    }
}
