using DemostraciónAPI.Entities;
using DemostraciónAPI.Services;
using DemostraciónAPI.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace DemostraciónAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductoController : ControllerBase
    {
        private readonly IService<Producto, ProductoDto> _service;

        public ProductoController(IService<Producto, ProductoDto> service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Producto>>> Get()
        {
            var productos = await _service.Get();
            return Ok(productos);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Producto>> GetById(int id)
        {
            var producto = await _service.GetById(id);
            if (producto == null)
                return NotFound();
            return Ok(producto);
        }

        [HttpPost]
        public async Task<ActionResult<Producto>> Add([FromBody] ProductoDto productoDto)
        {
            var nuevoProducto = await _service.Add(productoDto);
            if (nuevoProducto == null)
                return BadRequest();
            return CreatedAtAction(nameof(GetById), new { id = nuevoProducto.Id }, nuevoProducto);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<Producto>> Update(int id, [FromBody] ProductoDto productoDto)
        {
            var productoActualizado = await _service.Update(id, productoDto);
            if (productoActualizado == null)
                return NotFound();
            return Ok(productoActualizado);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<Producto>> Delete(int id)
        {
            var productoEliminado = await _service.Delete(id);
            if (productoEliminado == null)
                return NotFound();
            return Ok(productoEliminado);
        }
    }
}
