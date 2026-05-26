using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Razor3_19881837.Pages.Clientes
{
    public class IndexModel : PageModel
    {
       
            public string[] ListaClientes { get; set; }
        public void OnGet()
        {
            ListaClientes = new string[]
            {
         "Aurora Valeia",
         "Carlos Lopez",
         "Juan Mecanico",
         "Mary Uñas",
         "Luis Miguel"
            };
        }

    }
}

