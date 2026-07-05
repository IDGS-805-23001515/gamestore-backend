using GameStore.API.Data;
using GameStore.API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GameStore.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriasController : ControllerBase
    {
        private readonly GameStoreContext _baseDatos;

        public CategoriasController(GameStoreContext baseDatos)
        {
            _baseDatos = baseDatos;
        }

        [HttpGet]
        [Route("ListaCategorias")]
        public async Task<IActionResult> Lista()
        {
            var listaCategorias = await _baseDatos.Categorias.ToListAsync();
            return Ok(listaCategorias);
        }

        [HttpPost]
        [Route("AgregarCategoria")]
        public async Task<IActionResult> Agregar([FromBody] Categoria request)
        {
            await _baseDatos.Categorias.AddAsync(request);
            await _baseDatos.SaveChangesAsync();

            return Ok(request);
        }

        [HttpPut]
        [Route("ModificarCategoria/{id:int}")]
        public async Task<IActionResult> Modificar(int id, [FromBody] Categoria request)
        {
            var categoriaModificar = await _baseDatos.Categorias.FindAsync(id);

            if (categoriaModificar == null)
            {
                return BadRequest("No existe la categoría con id " + id);
            }

            categoriaModificar.Nombre = request.Nombre;

            await _baseDatos.SaveChangesAsync();

            return Ok();
        }

        [HttpDelete]
        [Route("EliminarCategoria/{id:int}")]
        public async Task<IActionResult> Eliminar(int id)
        {
            var categoriaEliminar = await _baseDatos.Categorias.FindAsync(id);

            if (categoriaEliminar == null)
            {
                return BadRequest("No existe la categoría con id " + id);
            }

            _baseDatos.Categorias.Remove(categoriaEliminar);
            await _baseDatos.SaveChangesAsync();

            return Ok("La categoría se eliminó correctamente.");
        }
    }
}