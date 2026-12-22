using ClaudeSupportAssistant.API.DTOs.Curves;
using ClaudeSupportAssistant.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace ClaudeSupportAssistant.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CurveGeneratorController(ICurveGeneratorService curveGeneratorService) : ControllerBase
{
    /// <summary>Generira PNG sliko s sinusno in/ali kosinusno krivuljo.</summary>
    [HttpPost("generate")]
    [ProducesResponseType<FileContentResult>(StatusCodes.Status200OK, "image/png")]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public IActionResult GenerateCurve(CurveGeneratorRequest request) => CurveImage(request);

    /// <summary>Generira PNG sliko s privzetimi parametri.</summary>
    [HttpGet("generate-default")]
    [ProducesResponseType<FileContentResult>(StatusCodes.Status200OK, "image/png")]
    public IActionResult GenerateDefaultCurve() => CurveImage(new CurveGeneratorRequest());

    private FileContentResult CurveImage(CurveGeneratorRequest request) =>
        File(curveGeneratorService.GenerateCurveImage(request), "image/png", "curves.png");
}
