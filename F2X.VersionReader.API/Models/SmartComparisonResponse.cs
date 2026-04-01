namespace F2X.VersionReader.API.Models
{
    public class SmartComparisonResponse
    {
        public bool Success { get; set; }
        public string? Message { get; set; }
        public List<ExeFileInfo>? ArchivosVersionActual { get; set; }
        public List<ExeFileInfo>? ArchivosVersionFutura { get; set; }
        public int CarpetasCoincidentes { get; set; }
    }
}