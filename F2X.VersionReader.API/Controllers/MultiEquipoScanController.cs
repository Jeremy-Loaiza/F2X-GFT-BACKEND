using Microsoft.AspNetCore.Mvc;
using F2X.VersionReader.API.Models;
using F2X.VersionReader.API.Services;

namespace F2X.VersionReader.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MultiEquipoScanController : ControllerBase
    {
        private readonly FileVersionService _fileVersionService;
        private readonly ILogger<MultiEquipoScanController> _logger;

        public MultiEquipoScanController(
            FileVersionService fileVersionService,
            ILogger<MultiEquipoScanController> logger)
        {
            _fileVersionService = fileVersionService;
            _logger = logger;
        }

        [HttpPost("scan")]
        public async Task<ActionResult> ScanMultiEquipo([FromBody] MultiEquipoScanRequest request)
        {
            try
            {
                var archivosConsolidados = new List<ExeFileInfo>();

                // Escaneo local
                if (!string.IsNullOrEmpty(request.DirectoryPath))
                {
                    var scanLocal = await _fileVersionService.ScanDirectoryAsync(new ScanRequest
                    {
                        Directory = request.DirectoryPath,
                        IncludeSubdirectories = request.IncludeSubdirectories,
                        SearchPattern = request.SearchPattern
                    });

                    if (scanLocal.Success)
                    {
                        foreach (var f in scanLocal.Files)
                        {
                            f.SourceIp = request.IpLocal;
                            f.EquiposIps = new List<string> { request.IpLocal ?? "local" };
                        }
                        archivosConsolidados.AddRange(scanLocal.Files);
                    }
                }

                // Escaneo remotos
                if (request.EquiposRemotos != null)
                {
                    foreach (var equipo in request.EquiposRemotos)
                    {
                        var scanRemoto = await _fileVersionService.ScanDirectoryRemoteAsync(
                            equipo.IpEquipo,
                            equipo.Usuario,
                            equipo.Password,
                            equipo.RutaRemota,
                            request.IncludeSubdirectories,
                            request.SearchPattern
                        );

                        if (scanRemoto.Success)
                        {
                            foreach (var f in scanRemoto.Files)
                            {
                                f.SourceIp = equipo.IpEquipo;
                                f.EquiposIps = new List<string> { equipo.IpEquipo };
                            }
                            archivosConsolidados.AddRange(scanRemoto.Files);
                        }
                    }
                }

                return Ok(new
                {
                    success = true,
                    archivosConsolidados,
                    totalArchivos = archivosConsolidados.Count
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error en escaneo multi-equipo");
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }
    }

    public class MultiEquipoScanRequest
    {
        public string? DirectoryPath { get; set; }
        public string? IpLocal { get; set; }
        public bool IncludeSubdirectories { get; set; } = true;
        public string SearchPattern { get; set; } = "*.exe";
        public List<EquipoRemotoScan>? EquiposRemotos { get; set; }
    }

    public class EquipoRemotoScan
    {
        public string IpEquipo { get; set; } = string.Empty;
        public string Usuario { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string RutaRemota { get; set; } = string.Empty;
    }
}