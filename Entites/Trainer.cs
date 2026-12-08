using GYM_Project.Enums;

namespace GYM_Project.Entites
{
    public class Trainer : GymUser
    {
        public DateTime HireDate { get; set; }
        public TrainerSpeciality Speciality { get; set; }

        public ICollection<Session> TrainerSessions { get; set; } = new HashSet<Session>();
    }
}
