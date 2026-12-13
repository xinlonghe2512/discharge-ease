using DomainLayer.Entity;

namespace DomainLayer.Interface
{
    public interface IPatientTDG
    {
        public List<Patient> FetchAllPatients();

        public Patient FetchPatientByIdentifier(string identifier);

        public void AddPatient(Patient newPatient);

        public void UpdatePatient(Patient existingPatient);

        public void DeletePatient(string identifier);
    }
}
