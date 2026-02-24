namespace IgelWings.Models
{
    public class FrachtFlug
    {
        public int FrachtID { get; set; }
        public Fracht Fracht { get; set; }

        public int FlugID { get; set; }
        public Flug Flug { get; set; }
    }
}
