using System.ComponentModel.DataAnnotations;

namespace ServiceBus.DTO
{
    public class RegisterWFDTO
    {
        [Required(ErrorMessage = "Dll is required")]
        public IFormFile DLL { get; set; }
    }
}
