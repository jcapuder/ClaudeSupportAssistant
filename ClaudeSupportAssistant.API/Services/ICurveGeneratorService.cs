using ClaudeSupportAssistant.API.DTOs.Curves;

namespace ClaudeSupportAssistant.API.Services;

public interface ICurveGeneratorService
{
    byte[] GenerateCurveImage(CurveGeneratorRequest request);
}
