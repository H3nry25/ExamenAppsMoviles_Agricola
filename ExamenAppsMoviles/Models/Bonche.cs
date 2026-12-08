namespace ExamenAppsMoviles.Models
{
    public class Bonche
    {
        public int Id { get; set; }
        public int CajaId { get; set; }
        public int VariedadId { get; set; }
        public string Bloque { get; set; } = string.Empty;
        public string Cosechador { get; set; } = string.Empty;
        public int Tallos { get; set; }
        public int LongitudCm { get; set; }
        public bool Rechazado { get; set; }
        public string? CausaRechazo { get; set; }

        // Propiedades auxiliares
        public string VariedadNombre { get; set; } = string.Empty;
        public string? Cliente { get; set; }
        public string? CodigoEtiqueta { get; set; }

        public string EstadoTexto => Rechazado ? $"RECHAZADO: {CausaRechazo}" : "Válido";
    }
}
