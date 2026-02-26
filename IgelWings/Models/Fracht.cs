namespace IgelWings.Models
{
    public class Fracht
    {
        public int FrachtID { get; set; }
        public decimal Gewicht { get; set; }
        public decimal Wert { get; set; }
        public string? Beschreibung { get; set; }
        public string? Zielort { get; set; }
        //Fremdschlüssel zu Kunde
        public int KundeID { get; set; }
        public Kunde? Kunde { get; set; }
        //Beziehung zu Fracht_Flug
        public virtual ICollection<FrachtFlug>? FrachtFluege { get; set; }
    }
}
