namespace ExamenAppsMoviles.Models
{
    public class Variedad
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Color { get; set; } = string.Empty;
        public int LongitudMinCm { get; set; }
        public int LongitudMaxCm { get; set; }

        public string DescripcionRango => $"{Nombre} ({Color}) [{LongitudMinCm}-{LongitudMaxCm} cm]";
    }
}
