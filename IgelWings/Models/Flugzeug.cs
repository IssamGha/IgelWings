namespace IgelWings.Models
{
    public class Flugzeug
    {
        public int FlugzeugID { get; set; }

        public string? Modell { get; set; }

        public string Hersteller { get; set; }
       //public string  Kennzeichen { get; set; }
        
        public int Baujahr { get; set; }

        public int Kapazitaet { get; set; }

        // Navigation zu Flug
        public virtual ICollection<Flug> Fluege { get; set; } = new List<Flug>();
    }
}
