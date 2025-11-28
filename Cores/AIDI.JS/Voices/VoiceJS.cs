using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace AIDI.JS.Voices
{
    public class VoiceJS
    {
        [Required]
        public IFormFile File { get; set; }
    }
}
