using AIDI.Core.Authorize;
using AIDI.Core.Extensions;
using AIDI.Core.Languages;
using AIDI.Define;
using AIDI.Email.Controllers.CMSs;
using AIDI.JS.Voices;
using AIDI.Model.Config;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using System.Text;

namespace AIDI.Voice.Controllers.VoiceControllers
{
    public class VoiceController : CMSController
    {
        private IAppSettings _iAppsettings;
        public VoiceController(IHttpContextAccessor accessor, IAppSettings iAppsettings) : base(accessor)
        {
            _iAppsettings = iAppsettings;
        }

        [HttpPost("Upload")]
        [Authorize]
        public async Task<IActionResult> UploadAudio([FromForm] VoiceJS voice)
        {
            if (voice.File == null || voice.File.Length == 0)
                return BadRequest("No file uploaded.");

            var extension = Path.GetExtension(voice.File.FileName).ToLowerInvariant();
            var allowedExtensions = new[] { ".mp3", ".wav", ".m4a" };

            if (!allowedExtensions.Contains(extension))
                return BadRequest("Unsupported file type.");

            var filePath = Path.Combine(Path.GetTempPath(), Guid.NewGuid() + extension);
            using (var stream = System.IO.File.Create(filePath))
            {
                await voice.File.CopyToAsync(stream);
            }

            var scriptPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "voice-parser.py");

            var psi = new ProcessStartInfo
            {
                FileName = _iAppsettings.PathPython,
                Arguments = $"\"{scriptPath}\" \"{filePath}\"",
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true,
                StandardOutputEncoding = Encoding.UTF8,
                StandardErrorEncoding = Encoding.UTF8,
                WorkingDirectory = Directory.GetCurrentDirectory()
            };

            psi.EnvironmentVariables["PATH"] += $"{_iAppsettings.PathFFmpegVoice}";

            try
            {
                var process = Process.Start(psi);
                if (process == null)
                    return ResponseServerExtension.Failure(this, message: "Failed to start Python process.");

                string output = await process.StandardOutput.ReadToEndAsync();
                string error = await process.StandardError.ReadToEndAsync();
                process.WaitForExit();

                if (process.ExitCode != 0)
                    return ResponseServerExtension.Failure(this, message: "Hệ thống chưa đọc được file");

                if (string.IsNullOrWhiteSpace(output) || (!output.TrimStart().StartsWith("{") && !output.TrimStart().StartsWith("[")))
                    return ResponseServerExtension.Failure(this, message: "Câu không đúng định dạng. Vui lòng thử lại theo cú pháp mẫu!");
                else
                {

                    var json = System.Text.Json.JsonDocument.Parse(output).RootElement;
                    return ResponseServerExtension.Success(this, message: "", data: json);
                }
            }
            catch (Exception ex)
            {
                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        [HttpPost("UploadVoiceEmails")]
        [Authorize]
        public async Task<IActionResult> UploadAudioEmail([FromForm] VoiceJS voice)
        {
            if (voice.File == null || voice.File.Length == 0)
                return BadRequest("No file uploaded.");

            var extension = Path.GetExtension(voice.File.FileName).ToLowerInvariant();
            var allowedExtensions = new[] { ".mp3", ".wav", ".m4a" };

            if (!allowedExtensions.Contains(extension))
                return BadRequest("Unsupported file type.");

            var filePath = Path.Combine(Path.GetTempPath(), Guid.NewGuid() + extension);
            using (var stream = System.IO.File.Create(filePath))
            {
                await voice.File.CopyToAsync(stream);
            }

            var scriptPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "voice-mail.py");

            var psi = new ProcessStartInfo
            {
                FileName = _iAppsettings.PathPython,
                Arguments = $"\"{scriptPath}\" \"{filePath}\"",
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true,
                StandardOutputEncoding = Encoding.UTF8,
                StandardErrorEncoding = Encoding.UTF8,
                WorkingDirectory = Directory.GetCurrentDirectory()
            };

            psi.EnvironmentVariables["PATH"] += $"{_iAppsettings.PathFFmpegVoice}";

            try
            {
                var process = Process.Start(psi);
                if (process == null)
                    return ResponseServerExtension.Failure(this, message: "Failed to start Python process.");

                string output = await process.StandardOutput.ReadToEndAsync();
                string error = await process.StandardError.ReadToEndAsync();
                process.WaitForExit();

                if (process.ExitCode != 0)
                    return ResponseServerExtension.Failure(this, message: error);

                if (string.IsNullOrWhiteSpace(output) || (!output.TrimStart().StartsWith("{") && !output.TrimStart().StartsWith("[")))
                    return ResponseServerExtension.Failure(this, message: "Câu không đúng định dạng. Vui lòng thử lại theo cú pháp mẫu!");
                else
                {

                    var json = System.Text.Json.JsonDocument.Parse(output).RootElement;
                    return ResponseServerExtension.Success(this, message: "", data: json);
                }
            }
            catch (Exception ex)
            {
                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

    }
}
