using DomainLayer.Entity;

namespace DomainLayer.Interface
{
    public interface IPatientCaregiverTDG
    {
        public List<PatientCaregiver> FetchAllPatientCaregivers();

        public PatientCaregiver FetchPatientCaregiverByIdentifier(string identifier);

        public void AddPatientCaregiver(PatientCaregiver newPatientCaregiver);

        public void UpdatePatientCaregiver(PatientCaregiver existingPatientCaregiver);

        public void DeletePatientCaregiver(string identifier);
    }
}
