using DemostraciónAPI.Entities;
using DemostraciónAPI.Services;
using DemostraciónAPI.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace DemostraciónAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriaController : ControllerBase
    {
        private readonly IService<Categoria, CategoriaDto> _service;

        public CategoriaController(IService<Categoria, CategoriaDto> service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Categoria>>> Get()
        {
            var categorias = await _service.Get();
            return Ok(categorias);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Categoria>> GetById(int id)
        {
            var categoria = await _service.GetById(id);
            if (categoria == null)
                return NotFound();
            return Ok(categoria);
        }

        [HttpPost]
        public async Task<ActionResult<Categoria>> Add([FromBody] CategoriaDto categoriaDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var nuevaCategoria = await _service.Add(categoriaDto);
            if (nuevaCategoria == null)
                return BadRequest();
            return CreatedAtAction(nameof(GetById), new { id = nuevaCategoria.Id }, nuevaCategoria);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<Categoria>> Update(int id, [FromBody] CategoriaDto categoriaDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var categoriaActualizada = await _service.Update(id, categoriaDto);
            if (categoriaActualizada == null)
                return NotFound();
            return Ok(categoriaActualizada);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<Categoria>> Delete(int id)
        {
            var categoriaEliminada = await _service.Delete(id);
            if (categoriaEliminada == null)
                return NotFound();
            return Ok(categoriaEliminada);
        }
    }
}
