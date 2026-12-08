namespace ExamenAppsMoviles.Models
{
    public class Caja
    {
        public int Id { get; set; }
        public string Cliente { get; set; } = string.Empty;
        public string TipoCaja { get; set; } = "QB"; // QB o HB
        public string CodigoEtiqueta { get; set; } = string.Empty;
        public string Estado { get; set; } = "Armando"; // Armando o Cerrada
        public string? FechaCierre { get; set; }
        public string? MotivoReapertura { get; set; }

        public bool EstaCerrada => Estado == "Cerrada";
        public int CapacidadMaxima => TipoCaja == "HB" ? 8 : 4;
    }
}
