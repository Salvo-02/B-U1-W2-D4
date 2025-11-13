using B_U1_W2_D4.Models;
using Microsoft.AspNetCore.Mvc;

namespace B_U1_W2_D4.Controllers
{
    public class CinemaController : Controller
    {
        public IActionResult Index()
        {
            ViewBag.Errore = TempData["Errore"] as string;
            return View();
        }
        [HttpPost]
        public IActionResult Aggiungi(Biglietto nuovo)
        {

            if (nuovo.Età <= 12)
                nuovo.Tipo = "Ridotto";
            else
            {
                nuovo.Tipo = "Intero";
            }
            if (DatiCinema.GetTotaleSala(nuovo.Sala) >= 120)
            {
                TempData["Errore"] = "La sala è piena!";

            }
            else
            {
                DatiCinema.BigliettiVenduti.Add(nuovo);
            }
            return RedirectToAction("Index");
        }
    }
}

