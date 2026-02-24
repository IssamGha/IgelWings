namespace IgelWings.Models
{
    public class Kunde
    {
        // [key]
        public int KundeID { get; set; }
        public string Straße { get; set; }
        public string PLZ { get; set; }
        public string Ort { get; set; }
        public int Telefonnummer { get; set; }
        public string Email { get; set; }
        //Navigation
        public virtual ICollection<Fracht>? Frachten { get; set; }
    }
}
