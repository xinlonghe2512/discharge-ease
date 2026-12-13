using DomainLayer.Entity;

namespace DomainLayer.Interface
{
    public interface IDoctorTDG
    {
        public List<Doctor> FetchAllDoctors();

        public Doctor FetchDoctorByIdentifier(string identifier);

        public void AddDoctor(Doctor newDoctor);

        public void UpdateDoctor(Doctor existingdoctor);

        public void DeleteDoctor(string identifier);
    }
}
