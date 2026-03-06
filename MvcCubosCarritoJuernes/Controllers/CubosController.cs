using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using MvcCubosCarritoJuernes.Extensions;
using MvcCubosCarritoJuernes.Helpers;
using MvcCubosCarritoJuernes.Models;
using MvcCubosCarritoJuernes.Repositories;

namespace MvcCubosCarritoJuernes.Controllers
{
    public class CubosController : Controller
    {
        private RepositoryCubos repo;
        private HelperPathProvider helper;
        private IMemoryCache memoryCache;

        public CubosController(RepositoryCubos repo, IMemoryCache memoryCache)
        {
            this.repo = repo;
            this.memoryCache = memoryCache;
        }

        public async Task<IActionResult> Index(int? idcubo, int? idfavorito)
        {
            if (idfavorito != null)
            {
                List<Cubo> cubosFavoritos;
                if (this.memoryCache.Get("FAVORITOS") == null)
                {
                    cubosFavoritos = new List<Cubo>();
                }
                else
                {
                    cubosFavoritos = this.memoryCache.Get<List<Cubo>>("FAVORITOS");
                }
                Cubo cuboFavorito = await this.repo.FindCuboAsync(idfavorito.Value);
                cubosFavoritos.Add(cuboFavorito);
                this.memoryCache.Set("FAVORITOS", cubosFavoritos);
            }


            if (idcubo != null)
            {
                //ALMACENAMOS LO MINIMO...
                List<int> idsCubosList;
                if (HttpContext.Session.GetObject<List<int>>
                    ("IDSCUBOS") != null)
                {
                    //RECUPERAMOS LA COLECCION
                    idsCubosList =
                        HttpContext.Session.GetObject<List<int>>("IDSCUBOS");
                }
                else
                {
                    //CREAMOS LA COLECCION
                    idsCubosList = new List<int>();
                }
                //ALMACENAMOS EL ID DEL EMPLEADO
                idsCubosList.Add(idcubo.Value);
                //ALMACENAMOS EN SESSION LOS DATOS
                HttpContext.Session.SetObject("IDSCUBOS", idsCubosList);
                ViewData["MENSAJE"] = "Cubos almacenados: "
                    + idsCubosList.Count;
            }
            List<Cubo> cubos = await this.repo.GetCubosAsync();
            return View(cubos);
        }

        public async Task<IActionResult> Details(int idcubo)
        {
            Cubo cubo = await this.repo.FindCuboAsync(idcubo);
            return View(cubo);
        }

        public async Task<IActionResult> Edit(int idcubo)
        {
            Cubo cubo = await this.repo.FindCuboAsync(idcubo);
            return View(cubo);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Cubo cubo)
        {
            await this.repo.EditCuboAsync(cubo);
            return RedirectToAction("Index");
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Cubo cubo)
        {
            await this.repo.CreateCuboAsync(cubo);
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> SubirFile(IFormFile fichero)
        {
            string fileName = fichero.FileName;
            string path =
            this.helper.MapPath(fileName, Folders.Images);
            string urlPath =
            this.helper.MapUrlPath(fileName, Folders.Images);
            //PARA SUBIR FICHEROS UTILIZAMOS Stream 
            using (Stream stream = new FileStream(path, FileMode.Create))
            {
                await fichero.CopyToAsync(stream);
            }
            ViewData["MENSAJE"] = "Fichero subido a "
            + path;
            ViewData["URLPATH"] = urlPath;
            return View();
        }

        public IActionResult CubosFavoritos(int? ideliminar)
        {
            if (ideliminar != null)
            {
                List<Cubo> empFavoritos = this.memoryCache.Get<List<Cubo>>("FAVORITOS");
                Cubo delete = empFavoritos.Find(z => z.idCubo == ideliminar.Value);
                empFavoritos.Remove(delete);
                if (empFavoritos.Count == 0)
                {
                    this.memoryCache.Remove("FAVORITOS");
                }
                else
                {
                    this.memoryCache.Set("FAVORITOS", empFavoritos);
                }
            }
            return View();
        }

        public async Task<IActionResult> Carrito(int? ideliminar)
        {
            //RECUPERAMOS LA COLECCION DE SESSION
            List<int> idsCubos =
                HttpContext.Session.GetObject<List<int>>("IDSCUBOS");
            if (idsCubos == null)
            {
                ViewData["MENSAJE"] = "No existen cubos en Session";
                return View();
            }
            else
            {
                if (ideliminar != null)
                {
                    idsCubos.Remove(ideliminar.Value);
                    if (idsCubos.Count == 0)
                    {
                        HttpContext.Session.Remove("IDSCUBOS");
                        return View();
                    }
                    else
                    {
                        HttpContext.Session.SetObject("IDSCUBOS", idsCubos);
                    }
                }
                List<Cubo> cubos =
                    await this.repo.GetCubosSessionAsync(idsCubos);
                return View(cubos);
            }
        }

        public async Task<IActionResult> Comprar()
        {
            List<int> idsCubos = HttpContext.Session.GetObject<List<int>>("IDSCUBOS");
            List<Cubo> cubos = await this.repo.GetCubosSessionAsync(idsCubos);
            int idCompra = this.repo.GetMaxIDCompra() + 1;
            foreach (var cubo in cubos)
            {
                Compra compra = new Compra(idCompra, cubo.idCubo, 1, cubo.precio, DateTime.Now);
                await this.repo.CreateCompraAsync(compra);
            }
            HttpContext.Session.Remove("IDSCUBOS");
            return RedirectToAction("Index");
        }
    }
}
