using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Data;
using System.Data.SqlClient;
using BCrypt.Net;

namespace TicketManagment.Controllers   // Use ONLY this
{
    [Route("users")]
    [ApiController]
    [Authorize(Roles = "MANAGER")]
    public class UsersController : ControllerBase
    {
        private readonly IConfiguration _configuration;

        public UsersController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        // ================================
        // POST /users  (Create User)
        // ================================
        [HttpPost]
        public IActionResult CreateUser(CreateUserDTO model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                string connectionString =
                    _configuration.GetConnectionString("DefaultConnection");

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    SqlCommand command =
                        new SqlCommand("PR_User_INSERT", connection);
                    command.CommandType = CommandType.StoredProcedure;

                    // 🔐 HASH PASSWORD
                    string hashedPassword =
                        BCrypt.Net.BCrypt.HashPassword(model.Password);

                    command.Parameters.AddWithValue("@Name", model.Name);
                    command.Parameters.AddWithValue("@Email", model.Email);
                    command.Parameters.AddWithValue("@Password", hashedPassword);
                    command.Parameters.AddWithValue("@RoleId", model.RoleId);

                    command.ExecuteNonQuery();
                }

                return StatusCode(201,
                    new { message = "User created successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        // ================================
        // GET /users
        // ================================
        [HttpGet]
        public IActionResult GetUsers()
        {
            try
            {
                string connectionString =
                    _configuration.GetConnectionString("DefaultConnection");

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    SqlCommand command =
                        new SqlCommand("PR_User_SELECTALL", connection);
                    command.CommandType = CommandType.StoredProcedure;

                    SqlDataReader reader = command.ExecuteReader();
                    DataTable table = new DataTable();
                    table.Load(reader);

                    return Ok(table);
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
    }
}