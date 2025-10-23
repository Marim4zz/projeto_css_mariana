using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using MySql.Data.MySqlClient;
using projeto_css_mariana.Models;

namespace projeto_css_mariana.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        public IActionResult Registrar()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Registrar(string modelo, string marca, int ano, double preco)
        {
            if (string.IsNullOrEmpty(modelo) || string.IsNullOrEmpty(marca))
            {
                ViewData["Message"] = "O modelo, a marca, o ano e o preço não podem estar vazios.";
                return View();
            }

            string connectionString = "Server=localhost;Database=cad_concessionaria;Uid=root;Pwd=123456;";
            string query = "INSERT INTO registro (modelo, marca, ano, preco) VALUES (@modelo, @marca, @ano, @preco);";

            try
            {
                using var connection = new MySqlConnection(connectionString);
                using var command = new MySqlCommand(query, connection);

                command.Parameters.AddWithValue("@modelo", modelo);
                command.Parameters.AddWithValue("@marca", marca);
                command.Parameters.AddWithValue("@ano", ano);
                command.Parameters.AddWithValue("@preco", preco);

                connection.Open();
                int linhasAfetadas = command.ExecuteNonQuery();

                ViewData["Message"] = linhasAfetadas > 0
                    ? "Veículo cadastrado com sucesso!"
                    : "Ocorreu um erro e o veículo não foi cadastrado.";
            }
            catch (MySqlException ex)
            {
                ViewData["Message"] = $"ERRO de banco de dados: {ex.Message}";
            }
            return View();
        }
        public IActionResult Atualizar()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Atualizar(int idregistro, string modelo, string marca, int ano, double preco)
        {
            if (string.IsNullOrEmpty(modelo) || string.IsNullOrEmpty(marca))
            {
                ViewData["Message"] = "O modelo, a marca, o ano e o preço não podem estar vazios.";
                return View();
            }

            string connectionString = "Server=localhost;Database=cad_concessionaria;Uid=root;Pwd=123456;";
            string query = "UPDATE registro SET modelo = @modelo, marca = @marca, ano = @ano, preco = @preco WHERE idregistro = @idregistro";

            try
            {
                using var connection = new MySqlConnection(connectionString);
                using var command = new MySqlCommand(query, connection);

                command.Parameters.AddWithValue("@modelo", modelo);
                command.Parameters.AddWithValue("@marca", marca);
                command.Parameters.AddWithValue("@ano", ano);
                command.Parameters.AddWithValue("@preco", preco);
                command.Parameters.AddWithValue("@idregistro", idregistro);

                connection.Open();
                int linhasAfetadas = command.ExecuteNonQuery();

                ViewData["Message"] = linhasAfetadas > 0
                    ? "Veículo atualizado com sucesso!"
                    : "Ocorreu um erro e o veículo não foi atualizado.";
            }
            catch (MySqlException ex)
            {
                ViewData["Message"] = $"ERRO de banco de dados: {ex.Message}";
            }
            return View();
        }
        public IActionResult Excluir()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Excluir(int idregistro)
        {
            string connectionString = "Server=localhost;Database=cad_concessionaria;Uid=root;Pwd=123456;";
            string query = "DELETE from registro WHERE idregistro = @idregistro";

            try
            {
                using var connection = new MySqlConnection(connectionString);
                using var command = new MySqlCommand(query, connection);

                command.Parameters.AddWithValue("@idregistro", idregistro);

                connection.Open();
                int linhasAfetadas = command.ExecuteNonQuery();
                ViewData["Message"] = linhasAfetadas > 0
                   ? "Veículo excluido com sucesso!"
                   : "Ocorreu um erro e o veículo não foi excluido.";
            }
            catch (MySqlException ex)
            {
                ViewData["Message"] = $"ERRO de banco de dados: {ex.Message}";
            }
            return View();
        }
        public IActionResult Consultar()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Consultar(int idregistro)
        {
            string connectionString = "Server=localhost;Database=cad_concessionaria;Uid=root;Pwd=123456;";
            string query = "Select * from registro WHERE idregistro = @idregistro";
            try
            {
                using var connection = new MySqlConnection(connectionString);
                using var command = new MySqlCommand(query, connection);

                command.Parameters.AddWithValue("@idregistro", idregistro);
                connection.Open();

                using var reader = command.ExecuteReader();

                if (reader.Read())
                {
                    ViewData["Massage"] = "Veículo encontrado!";
                    ViewData["ModeloEncontrado"] = reader["modelo"].ToString();
                    ViewData["MarcaEncontrado"] = reader["marca"].ToString();
                    ViewData["AnoEncontrado"] = reader["ano"].ToString();
                    ViewData["PrecoEncontrado"] = reader["preco"].ToString();
                }
                else
                {
                    ViewData["Message"] = "Veículo não encontrado.";
                }
            }
            catch (MySqlException ex)
            {
                ViewData["Message"] = $"ERRO de banco de dados: {ex.Message}";
            }
            return View();
        }
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
