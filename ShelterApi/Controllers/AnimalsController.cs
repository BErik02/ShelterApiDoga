using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShelterApi.Controllers.Dtos;
using ShelterApi.Models;

namespace ShelterApi.Controllers
{
    [Route("/animals")]
    [ApiController]
    public class AnimalsController : ControllerBase
    {
        private readonly AnimalshelterContext _context;

        public AnimalsController(AnimalshelterContext context)
        {
            _context = context;
        }

        [HttpPost("newAnimal")]
        public async Task<IActionResult> NewAnimal([FromBody] NewAnimalDto dto)
        {
            try
            {
                var shelter = await _context.Shelters
                    .Include(s => s.Animals)
                    .FirstOrDefaultAsync(s => s.Id == dto.ShelterId);

                if (shelter == null)
                {
                    return StatusCode(404, new { message = "A menhely nem található !" });
                }

                if (shelter.Animals.Count >= shelter.Capacity)
                {
                    return StatusCode(409, new { message = "A menhely megtelt"});
                }

                var newAnimal = new Animal
                {
                    Id = Guid.NewGuid(),
                    Name = dto.Name,
                    Species = dto.Species,
                    Age = dto.Age,
                    Weight = dto.Weight,
                    RegTime = DateTime.Now,
                    ShelterId = dto.ShelterId
                };

                _context.Animals.Add(newAnimal);
                await _context.SaveChangesAsync();

                return StatusCode(201, new { message = "Az állat sikeresen feltöltve!", result = newAnimal });
            }
            catch (Exception ex)
            {
                return StatusCode(400, new { message = $"Hiba: {ex.Message}"});
            }
        }

        [HttpGet("allAnimal")]
        public async Task<IActionResult> AllAnimal()
        {
            try
            {
                var animals = await _context.Animals.ToListAsync();

                if (animals.Count == 0)
                {
                    return StatusCode(404, new { message = "Nincs állat az adatbázisban!"});
                }

                return StatusCode(200, new { message = "Sikeres lekérdezés!", result = animals });
            }
            catch (Exception ex)
            {
                return StatusCode(400, new { message = $"Hiba: {ex.Message}"});
            }
        }

        [HttpGet("byId")]
        public async Task<IActionResult> ById([FromQuery] Guid id)
        {
            try
            {
                var animal = await _context.Animals.FirstOrDefaultAsync(a => a.Id == id);

                if (animal == null)
                {
                    return StatusCode(404, new { message = "Nincs ilyen id vel allat!"});
                }

                return StatusCode(200, new { message = "Sikeres lekérdezés!", result = animal });
            }
            catch (Exception ex)
            {
                return StatusCode(400, new { message = $"Hiba: {ex.Message}"});
            }
        }

        [HttpPut("Animalupdate")]
        public async Task<IActionResult> Update([FromQuery] Guid id, [FromBody] UpdateAnimalDto dto)
        {
            try
            {
                var animal = await _context.Animals.FirstOrDefaultAsync(a => a.Id == id);
                if (animal == null)
                {
                    return StatusCode(404, new { message = "Az állat nem található!"});
                }

                var shelter = await _context.Shelters
                    .Include(s => s.Animals)
                    .FirstOrDefaultAsync(s => s.Id == dto.ShelterId);

                if (shelter == null)
                {
                    return StatusCode(404, new { message = "A menhely nem található!"});
                }

                if (animal.ShelterId != dto.ShelterId && shelter.Animals.Count >= shelter.Capacity)
                {
                    return StatusCode(409, new { message = "A menhely megtelt,ezert nem helyezheto at" });
                }

                animal.Name = dto.Name;
                animal.Species = dto.Species;
                animal.Age = dto.Age;
                animal.Weight = dto.Weight;
                animal.ShelterId = dto.ShelterId;

                await _context.SaveChangesAsync();

                return StatusCode(200, new { message = "Az állat adatai sikeresen módosítva!", result = animal });
            }
            catch (Exception ex)
            {
                return StatusCode(400, new { message = $"Hiba: {ex.Message}"});
            }
        }

        [HttpDelete("delete")]
        public async Task<IActionResult> DeleteAnimal([FromQuery] Guid id)
        {
            try
            {
                var animal = await _context.Animals.FirstOrDefaultAsync(a => a.Id == id);
                if (animal == null)
                {
                    return StatusCode(404, new { message = "Az állat nem található!"});
                }

                _context.Animals.Remove(animal);
                await _context.SaveChangesAsync();

                return StatusCode(200, new { message = "Az állat sikeresen törölve!", result = animal });
            }
            catch (Exception ex)
            {
                return StatusCode(400, new { message = $"Hiba van: {ex.Message}" });
            }
        }
    }
}