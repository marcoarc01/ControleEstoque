using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CRUDApi.Models;

namespace CRUD_Produtos.Controllers
{
    [Route("api/CRUDItems")]
    [ApiController]
    public class CRUDItemsController : ControllerBase
    {
        private readonly CRUDContext _context;

        public CRUDItemsController(CRUDContext context)
        {
            _context = context;
        }

        // GET: api/CRUDItems
        [HttpGet]
        public async Task<ActionResult<IEnumerable<CRUDItemDTO>>> GetCRUDItems()
        {
            return await _context.CRUDItems.Select(x => ItemToDTO(x)).ToListAsync();
        }

        // GET: api/CRUDItems/5
        [HttpGet("{id}")]
        public async Task<ActionResult<CRUDItemDTO>> GetCRUDItem(long id)
        {
            var cRUDItem = await _context.CRUDItems.FindAsync(id);

            if (cRUDItem == null)
            {
                return NotFound();
            }

            return ItemToDTO(cRUDItem);
        }

        // PUT: api/CRUDItems/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutCRUDItem(long id, CRUDItemAdminDTO cRUDItemAdminDTO)
        {
            var itemExistente = await _context.CRUDItems.FindAsync(id);
            if (itemExistente == null)
            {
                return NotFound();
            }
            itemExistente.Nome = cRUDItemAdminDTO.Nome;
            itemExistente.Descricao = cRUDItemAdminDTO.Descricao;
            itemExistente.Preco = cRUDItemAdminDTO.Preco;
            itemExistente.Disponivel = cRUDItemAdminDTO.Disponivel;
            itemExistente.Custo = cRUDItemAdminDTO.Custo;
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!CRUDItemExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // POST: api/CRUDItems
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<CRUDItemAdminDTO>> PostCRUDItem(CRUDItemAdminDTO cRUDItemAdminDTO)
        {
            var newItem = new CRUDItem
            {
                Nome = cRUDItemAdminDTO.Nome,
                Descricao = cRUDItemAdminDTO.Descricao,
                Preco = cRUDItemAdminDTO.Preco,
                Disponivel = cRUDItemAdminDTO.Disponivel,
                Custo = cRUDItemAdminDTO.Custo,
            };
            _context.CRUDItems.Add(newItem);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetCRUDItemAdmin), new { id = newItem.Id }, ItemToAdminDTO(newItem));
        }

        // DELETE: api/CRUDItems/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCRUDItem(long id)
        {
            var cRUDItem = await _context.CRUDItems.FindAsync(id);
            if (cRUDItem == null)
            {
                return NotFound();
            }

            _context.CRUDItems.Remove(cRUDItem);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool CRUDItemExists(long id)
        {
            return _context.CRUDItems.Any(e => e.Id == id);
        }

        private static CRUDItemDTO ItemToDTO(CRUDItem cRUDItem) =>
            new CRUDItemDTO
            {
            Id = cRUDItem.Id,
            Nome = cRUDItem.Nome,
            Descricao = cRUDItem.Descricao,
            Preco = cRUDItem.Preco,
            Disponivel = cRUDItem.Disponivel
            };

        private static CRUDItemAdminDTO ItemToAdminDTO(CRUDItem cRUDItem) =>
            new CRUDItemAdminDTO
            {
                Id = cRUDItem.Id,
                Nome = cRUDItem.Nome,
                Descricao = cRUDItem.Descricao,
                Preco = cRUDItem.Preco,
                Disponivel = cRUDItem.Disponivel,
                Custo = cRUDItem.Custo
            };
        
        [HttpGet("admin/")]
        public async Task<ActionResult<IEnumerable<CRUDItemAdminDTO>>> GetCRUDItemsAdmin()
        {
            return await _context.CRUDItems.Select(x => ItemToAdminDTO(x)).ToListAsync();
        }

        [HttpGet("admin/{id}")]
        public async Task<ActionResult<CRUDItemAdminDTO>> GetCRUDItemAdmin(long id)
        {
            var cRUDItem = await _context.CRUDItems.FindAsync(id);

            if (cRUDItem == null)
            {
                return NotFound();
            }

            return ItemToAdminDTO(cRUDItem);
        }
    }
}

