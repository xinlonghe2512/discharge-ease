using DomainLayer.Entity;

namespace DomainLayer.Interface
{
    public interface INurseTDG
    {
        public List<Nurse> FetchAllNurses();

        public Nurse FetchNurseByIdentifier(string identifier);

        public void AddNurse(Nurse newNurse);

        public void UpdateNurse(Nurse existingNurse);

        public void DeleteNurse(string identifier);
    }
}
