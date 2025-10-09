using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using NoticiasEnTiempoReal.Models;

namespace NoticiasEnTiempoReal.Controllers;

public class NoticiaController : Controller
{

public IActionResult Index()
    {
        return View(new List<Noticia>());
    }

    public async Task<IActionResult> TraerNoticia(string Category)
    {
        try
        {
            string api = $"https://newsapi.org/v2/top-headlines?category={Category}&apiKey=7a6c538a33f84d0dba2e0e1c88480f91";
            HttpClient client = new HttpClient();
            var respuesta = await client.GetStringAsync(api);

            var deserealizar = JsonSerializer.Deserialize<ApiResponse>(respuesta,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            List<Noticia> noticias = deserealizar.Articles;
            Console.WriteLine(deserealizar.Articles.Count);
            return View("Index",  noticias);
        }
        catch (HttpRequestException e)
        {
            Console.WriteLine(e.Message);
            Console.WriteLine("Error al conectar con la api: " + e.Message);
            return RedirectToAction(nameof(Index));
        }
        catch (Exception e)
        {
            Console.WriteLine("Error no encontrado: " + e.Message);
            Console.WriteLine(e);
            return RedirectToAction(nameof(Index));
        }
    }

}