using Microsoft.AspNetCore.Mvc;
using SwiftMT103Api2.Services.Interfaces;

namespace SwiftMT103Api2.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MT103Controller : ControllerBase
    {
        private readonly IMT103Service _service;
        private readonly ILogger<MT103Controller> _logger;

        public MT103Controller(IMT103Service service, ILogger<MT103Controller> logger)
        {
            _service = service;
            _logger = logger;
        }

        // POST api/mt103/upload
        [HttpPost("upload")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Upload(IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                _logger.LogWarning("Upload called with empty file");
                return BadRequest("No file was provided");
            }

            string rawMessage;
            using (var reader = new StreamReader(file.OpenReadStream()))
            {
                rawMessage = await reader.ReadToEndAsync();
            }

            if (string.IsNullOrWhiteSpace(rawMessage))
            {
                _logger.LogWarning("Upload called with empty file content");
                return BadRequest("File is empty");
            }

            var result = await _service.ProcessMessageAsync(rawMessage);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }

        // GET api/mt103
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAll()
        {
            var messages = await _service.GetAllAsync();
            return Ok(messages);
        }

        // GET api/mt103/5
        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetById(int id)
        {
            var message = await _service.GetByIdAsync(id);
            if (message == null) return NotFound($"Message with id {id} was not found");
            return Ok(message);
        }
    }
}