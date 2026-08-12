using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore; // Súper importante para los métodos Async
using ProductService.Data;
using ProductService.Models;

namespace ProductService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductosController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        // Inyección de dependencias: .NET nos pasa automáticamente el puente a la BD
        public ProductosController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/productos
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Producto>>> GetProductos()
        {
            // Ahora lee de la base de datos de forma asíncrona
            return Ok(await _context.Productos.ToListAsync());
        }

        // POST: api/productos
        [HttpPost]
        public async Task<ActionResult<Producto>> CrearProducto([FromBody] Producto nuevoProducto)
        {
            // SQLite se encarga de asignar el ID automático, ya no lo calculamos nosotros
            _context.Productos.Add(nuevoProducto);
            await _context.SaveChangesAsync(); // Guarda los cambios físicamente en el archivo .db

            return CreatedAtAction(nameof(GetProductos), new { id = nuevoProducto.Id }, nuevoProducto);
        }

        // GET: api/productos/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<Producto>> GetProducto(int id)
        {
            // Usamos FindAsync para buscar directamente por la llave primaria (ID)
            var producto = await _context.Productos.FindAsync(id);

            if (producto == null)
            {
                // Si la base de datos no lo encuentra, devolvemos un error 404
                return NotFound(new { Mensaje = $"El producto con ID {id} no fue encontrado en la base de datos." });
            }

            return Ok(producto);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<Producto>>DeleteProducto(int id)
        {
            var producto = await _context.Productos.FindAsync(id);

            if (producto == null){
                return NotFound(new{ Mensaje = $"El producto con ID {id} no fue encontrado en la base de datos."});
            }

            _context.Productos.Remove(producto);
            await _context.SaveChangesAsync();

            return Ok();
        }

        [HttpPatch("{id}")]
        public async Task<ActionResult<Producto>> ActualizarProducto(
            int id,
            [FromBody] ProductoPatch cambios)
        {
            var producto = await _context.Productos.FindAsync(id);

            if (producto == null)
            {
                return NotFound(new
                {
                    Mensaje = $"El producto con ID {id} no fue encontrado en la base de datos."
                });
            }

            if (cambios.Nombre != null)
                producto.Nombre = cambios.Nombre;

            if (cambios.Precio.HasValue)
                producto.Precio = cambios.Precio.Value;

            if (cambios.Stock.HasValue)
                producto.Stock = cambios.Stock.Value;

            await _context.SaveChangesAsync();

            return Ok(producto);
        }

        [HttpPost]
        public async Task<ActionResult<Producto>> CrearProducto([FromBody] Producto nuevoProducto)
        {
            // SQLite se encarga de asignar el ID automático, ya no lo calculamos nosotros
            _context.Productos.Add(nuevoProducto);
            await _context.SaveChangesAsync(); // Guarda los cambios físicamente en el archivo .db

            return CreatedAtAction(nameof(GetProductos), new { id = nuevoProducto.Id }, nuevoProducto);
        }
    }
}