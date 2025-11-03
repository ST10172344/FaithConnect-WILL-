using Microsoft.AspNetCore.Mvc;
using Firebase.Database;
using Firebase.Database.Query;
using Newtonsoft.Json;

namespace FaithConnect.Web.Controllers
{
    public class DatabaseController : Controller
    {
        private readonly IConfiguration _configuration;

        public DatabaseController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task<IActionResult> Inspect()
        {
            var databaseUrl = _configuration["Firebase:DatabaseURL"];
            var firebase = new FirebaseClient(databaseUrl);

            try
            {
                // Get the entire database structure
                var rootData = await firebase
                    .Child("")
                    .OnceAsJsonAsync();

                return Content($"<pre>{JsonConvert.SerializeObject(JsonConvert.DeserializeObject(rootData), Formatting.Indented)}</pre>", "text/html");
            }
            catch (Exception ex)
            {
                return Content($"<pre>Error: {ex.Message}\n\n{ex.StackTrace}</pre>", "text/html");
            }
        }

        public async Task<IActionResult> Users()
        {
            var databaseUrl = _configuration["Firebase:DatabaseURL"];
            var firebase = new FirebaseClient(databaseUrl);

            try
            {
                var usersData = await firebase
                    .Child("users")
                    .OnceAsJsonAsync();

                var usersObject = string.IsNullOrEmpty(usersData) || usersData == "null"
                    ? new { message = "No users found" }
                    : JsonConvert.DeserializeObject(usersData);

                return Content($"<pre>Users in database:\n{JsonConvert.SerializeObject(usersObject, Formatting.Indented)}</pre>", "text/html");
            }
            catch (Exception ex)
            {
                return Content($"<pre>Error: {ex.Message}</pre>", "text/html");
            }
        }
    }
}