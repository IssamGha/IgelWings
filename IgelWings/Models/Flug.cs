namespace IgelWings.Models
{
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    public class Flug
    {
        [Key]
        public int FlugID { get; set; }
        public DateTime AbflugDatum { get; set; }

        public string AbflugOrt { get; set; }

        public string ZielOrt { get; set; }

        public int FlugDauer { get; set; }

        // FK Flugzeug
        public int FlugzeugID { get; set; }
        public Flugzeug? Flugzeug { get; set; }

        // Kapitän
        public int KapitaenID { get; set; }

        [ForeignKey("KapitaenID")]
        public Pilot? Kapitaen { get; set; }

        // CoPilot
        public int CoPilotID { get; set; }

        [ForeignKey("CoPilotID")]
        public Pilot? CoPilot { get; set; }

        // m:n
        public virtual ICollection<FrachtFlug> FrachtFluege { get; set; } = new List<FrachtFlug>();
    }
}
