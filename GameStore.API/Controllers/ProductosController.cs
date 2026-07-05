using GameStore.API.Data;
using GameStore.API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GameStore.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductosController : ControllerBase
    {
        private readonly GameStoreContext _baseDatos;

        public ProductosController(GameStoreContext baseDatos)
        {
            _baseDatos = baseDatos;
        }

        [HttpGet]
        [Route("ListaProductos")]
        public async Task<IActionResult> Lista()
        {
            var listaProductos = await _baseDatos.Productos
                .Include(p => p.Categoria)
                .ToListAsync();

            return Ok(listaProductos);
        }


        [HttpGet]
        [Route("ObtenerProducto/{id:int}")]
        public async Task<IActionResult> ObtenerProducto(int id)
        {
            var producto = await _baseDatos.Productos
                .Include(p => p.Categoria)
                .FirstOrDefaultAsync(p => p.IdProducto == id);

            if (producto == null)
            {
                return BadRequest("No existe el producto con id " + id);
            }

            return Ok(producto);
        }

        [HttpPost]
        [Route("AgregarProducto")]
        public async Task<IActionResult> Agregar([FromBody] Producto request)
        {
            var categoriaExiste = await _baseDatos.Categorias.FindAsync(request.IdCategoria);

            if (categoriaExiste == null)
            {
                return BadRequest("No existe la categoría con id " + request.IdCategoria);
            }

            await _baseDatos.Productos.AddAsync(request);
            await _baseDatos.SaveChangesAsync();

            return Ok(request);
        }

        [HttpPut]
        [Route("ModificarProducto/{id:int}")]
        public async Task<IActionResult> Modificar(int id, [FromBody] Producto request)
        {
            var productoModificar = await _baseDatos.Productos.FindAsync(id);

            if (productoModificar == null)
            {
                return BadRequest("No existe el producto con id " + id);
            }

            var categoriaExiste = await _baseDatos.Categorias.FindAsync(request.IdCategoria);

            if (categoriaExiste == null)
            {
                return BadRequest("No existe la categoría con id " + request.IdCategoria);
            }

            productoModificar.Nombre = request.Nombre;
            productoModificar.Descripcion = request.Descripcion;
            productoModificar.Precio = request.Precio;
            productoModificar.Imagen = request.Imagen;
            productoModificar.IdCategoria = request.IdCategoria;

            await _baseDatos.SaveChangesAsync();

            return Ok("El producto se modificó correctamente.");
        }

        [HttpDelete]
        [Route("EliminarProducto/{id:int}")]
        public async Task<IActionResult> Eliminar(int id)
        {
            var productoEliminar = await _baseDatos.Productos.FindAsync(id);

            if (productoEliminar == null)
            {
                return BadRequest("No existe el producto con id " + id);
            }

            _baseDatos.Productos.Remove(productoEliminar);
            await _baseDatos.SaveChangesAsync();

            return Ok("El producto se eliminó correctamente.");
        }
    }
}