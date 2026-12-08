namespace GYM_Project.Entites
{
    public class Session:BaseEntity
    {
        public int Capacity { get; set; }
        public string Desctiption { get; set; } = string.Empty;

        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }



        public int TrainerId { get; set; }
        public Trainer Trainer { get; set; }
    }
}
