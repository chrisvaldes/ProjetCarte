namespace Use_Case_Carte.Models
{
    public class InputBilling
    {
        public DateTime Debut = DateTime.UtcNow;
        public DateTime Fin = DateTime.UtcNow;
        public string? NumeroCompte;
    }
}