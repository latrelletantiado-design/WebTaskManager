using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Text;

namespace UserLoginAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly string firebaseUrl = "https://webtaskmanager-8f2cd-default-rtdb.asia-southeast1.firebasedatabase.app";


        public AuthController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequest request)
        {
            if (string.IsNullOrEmpty(request.Username) || string.IsNullOrEmpty(request.StudentID))
                return BadRequest(new { message = "Invalid data." });

            var client = _httpClientFactory.CreateClient();

            // Convert user to JSON
            var json = JsonConvert.SerializeObject(request);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            // Send to Firebase under /users/{studentID}.json
            var response = await client.PutAsync($"{firebaseUrl}/users/{request.StudentID}.json", content);

            if (response.IsSuccessStatusCode)
                return Ok(new { message = "Registration saved to Firebase!" });

            return StatusCode(500, new { message = "Error saving to Firebase." });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            if (string.IsNullOrEmpty(request.StudentID))
                return BadRequest(new { message = "StudentID required." });

            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync($"{firebaseUrl}/users/{request.StudentID}.json");

            if (!response.IsSuccessStatusCode)
                return StatusCode(500, new { message = "Error checking Firebase." });

            var data = await response.Content.ReadAsStringAsync();

            if (data == "null")
                return Unauthorized(new { message = "Invalid Student ID." });

            return Ok(new { message = "Login successful!", data });
        }
    }

    public class RegisterRequest
    {
        public string Username { get; set; }
        public string StudentID { get; set; }
    }

    public class LoginRequest
    {
        public string StudentID { get; set; }
    }
}
