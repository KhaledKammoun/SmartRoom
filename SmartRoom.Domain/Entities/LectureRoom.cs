namespace SmartRoom.Domain.Entities
{
    public class LectureRoom : Room
    {
        public bool IsAmphitheatre { get; set; }

        public override string TypeLabel
        {
            get { return IsAmphitheatre ? "Amphithéâtre" : "Salle de cours"; }
        }
    }
}
