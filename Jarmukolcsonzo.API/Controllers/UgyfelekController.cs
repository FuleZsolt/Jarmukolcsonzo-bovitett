using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Jarmukolcsonzo.API.Data;
using Jarmukolcsonzo.Shared.Models;
using Jarmukolcsonzo.Shared.DTOs;

namespace Jarmukolcsonzo.API.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class UgyfelekController : ControllerBase
	{
		private readonly JKContext _context;

		public UgyfelekController(JKContext context)
		{
			_context = context;
		}

		// GET: api/Ugyfelek
		[HttpGet]
		public async Task<ActionResult<TableDto<Ugyfel>>> GetUgyfelek(
		
			int page = 1,
			int itemsPerPage = 25,
			string? searchKey = null,
			string? sortKey = null,
			bool ascending = true)

		{
				var query = _context.ugyfelek
					.OrderBy(x => x.vezeteknev)
					.ThenBy(x => x.keresztnev)
					.AsQueryable();

            // Összes elem számolása
            int totalItems = await query.CountAsync();

			// Keresés
			if (!string.IsNullOrWhiteSpace(searchKey))
			{
				searchKey = searchKey.ToLower();
				int.TryParse(searchKey, out int searchNumber); // szám esetén
                decimal.TryParse(searchKey, out decimal searchDecimal); // tizedes tört esetén

				query = query.Where(x =>
					x.vezeteknev.ToLower().Contains(searchKey) ||
					x.keresztnev.ToLower().Contains(searchKey) ||
					x.varos.ToLower().Contains(searchKey) ||
					x.cim.ToLower().Contains(searchKey) ||
					x.telefonszam.ToLower().Contains(searchKey) ||
					x.email.ToLower().Contains(searchKey) ||
					x.iranyitoszam == searchNumber ||
					x.pont == searchDecimal
				);

                totalItems = await query.CountAsync(); // Számolja újra keresés után
			}

			// Rendezés
			if (!string.IsNullOrWhiteSpace(sortKey))
			{
				switch (sortKey)
				{
                    case "vezeteknev":
                        query = ascending
                        ? query.OrderBy(x => x.vezeteknev).ThenBy(x => x.keresztnev)
                        : query.OrderByDescending(x => x.vezeteknev).ThenByDescending(x => x.keresztnev);
                        break;
                    case "keresztnev":
                        query = ascending
                        ? query.OrderBy(x => x.keresztnev).ThenByDescending(x => x.vezeteknev)
                        : query.OrderByDescending(x => x.keresztnev).ThenByDescending(x => x.vezeteknev);
                        break;
                    case "varos":
                        query = ascending
                        ? query.OrderBy(x => x.varos)
                        : query.OrderByDescending(x => x.varos);
                        break;
                    case "iranyitoszam":
                        query = ascending
                        ? query.OrderBy(x => x.iranyitoszam)
                        : query.OrderByDescending(x => x.iranyitoszam);
                        break;
                    case "cim":
                        query = ascending
                        ? query.OrderBy(x => x.cim)
                        : query.OrderByDescending(x => x.cim);
                        break;
                    case "telefonszam":
                        query = ascending
                        ? query.OrderBy(x => x.telefonszam)
                        : query.OrderByDescending(x => x.telefonszam);
                        break;
                    case "email":
                        query = ascending
                        ? query.OrderBy(x => x.email)
                        : query.OrderByDescending(x => x.email);
                        break;
                    case "pont":
                        query = ascending
                        ? query.OrderBy(x => x.pont)
                        : query.OrderByDescending(x => x.pont);
                        break;
                }
			}

            // Oldaltördelés
            if (page + itemsPerPage > 0)
            {
                query = query.Skip((page - 1) * itemsPerPage).Take(itemsPerPage);
            }


            var data = await query.ToListAsync(); // SQL parancs lefuttatása
			return new TableDto<Ugyfel>(data, totalItems);
		}

		// GET: api/Ugyfelek/5
		[HttpGet("{id}")]
		public async Task<ActionResult<Ugyfel>> GetUgyfel(int id)
		{
			var ugyfel = await _context.ugyfelek.FindAsync(id);

			if (ugyfel == null)
				return NotFound();

			return ugyfel;
		}

		// POST
		[HttpPost]
		public async Task<ActionResult<Ugyfel>> PostUgyfel(Ugyfel ugyfel)
		{
			_context.ugyfelek.Add(ugyfel);
			await _context.SaveChangesAsync();

			return CreatedAtAction(nameof(GetUgyfel), new { id = ugyfel.id }, ugyfel);
		}

		// PUT
		[HttpPut("{id}")]
		public async Task<IActionResult> PutUgyfel(int id, Ugyfel ugyfel)
		{
			if (id != ugyfel.id)
				return BadRequest();

			_context.Entry(ugyfel).State = EntityState.Modified;
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!UgyfelExists(id))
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

		// DELETE
		[HttpDelete("{id}")]
		public async Task<IActionResult> DeleteUgyfel(int id)
		{
			var ugyfel = await _context.ugyfelek.FindAsync(id);

			if (ugyfel == null)
				return NotFound();

			_context.ugyfelek.Remove(ugyfel);
			await _context.SaveChangesAsync();

			return NoContent();
		}

        private bool UgyfelExists(int id)
        {
            return _context.ugyfelek.Any(e => e.id == id);
        }
    }
}