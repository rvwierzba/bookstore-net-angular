using System.Data.Entity;
using livrariaAPIs.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace livrariaAPIs.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class livrariaController : ControllerBase
    {
        private readonly ToDoContext _context;


        public livrariaController(ToDoContext context)
        {
            _context = context;

            _context.todoProducts.Add(new Produto { ID = "1", Nome = "Book1", Preco = 24.0, Quant = 1, Categoria = "Ação", Img = "img1" });
            _context.todoProducts.Add(new Produto { ID = "2", Nome = "Book2", Preco = 37.0, Quant = 5, Categoria = "Ação", Img = "img2" });
            _context.todoProducts.Add(new Produto { ID = "3", Nome = "Book3", Preco = 24.0, Quant = 1, Categoria = "Ação", Img = "img3" });
            _context.todoProducts.Add(new Produto { ID = "4", Nome = "Book4", Preco = 48.0, Quant = 30, Categoria = "Ação", Img = "img4" });
            _context.todoProducts.Add(new Produto { ID = "5", Nome = "Book5", Preco = 21.0, Quant = 12, Categoria = "Ação", Img = "img5" });

            _context.SaveChanges();
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Produto>>> GetProdutos()
        {
            return await _context.todoProducts.ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Produto>> GetProduto(int id)
        {
            var item = await _context.todoProducts.FindAsync(id.ToString());
            if(item == null)
            {
                return NotFound();
            }
            
            return item;
                
        }

        [HttpPost]
        public async Task<ActionResult<Produto>> PostProduto(Produto produto)
        {
            _context.todoProducts.Add(produto);
            await _context.SaveChangesAsync();
            return Ok(produto);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutProduto(int id, Produto produto)
        {
            if(id.ToString() != produto.ID)
            {
                return BadRequest();
            }
            _context.Entry(produto).State = Microsoft.EntityFrameworkCore.EntityState.Modified;
            await _context.SaveChangesAsync();
            return Ok(produto);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProduto(int id)
        {
            var produto = await _context.todoProducts.FindAsync(id.ToString());
            if(produto == null)
            {
                return NotFound();
            }
            _context.todoProducts.Remove(produto);
            await _context.SaveChangesAsync();
            return Ok(produto);
        }


    }
}
