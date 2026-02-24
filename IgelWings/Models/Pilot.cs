namespace IgelWings.Models
{
    public class Pilot
    {
        public int PilotID { get; set; }
        public string Vorname { get; set; }
        public string Nachname { get; set; }
        public DateOnly Geburtsdatum { get; set; }
        public decimal Gehalt { get; set; }
        // Navigation für Kapitän
        public ICollection<Flug>? FluegeAlsKapitaen { get; set; }

        // Navigation für CoPilot
        public  virtual ICollection<Flug>? FluegeAlsCoPilot { get; set; }
    }
}
