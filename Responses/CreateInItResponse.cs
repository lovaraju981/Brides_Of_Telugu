using Brides_Of_Telugu.DTOs;

namespace Brides_Of_Telugu.Responses
{
    public class CreateInItResponse
    {
        public List<CommonResponseDTO> Categories { get; set; } = new();
        public List<CommonResponseDTO> Locations { get; set; } = new();
        public List<CommonResponseDTO> Services { get; set; } = new();
    }
}
