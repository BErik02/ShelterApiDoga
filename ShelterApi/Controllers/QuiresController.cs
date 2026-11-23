using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShelterApi.Models;

namespace ShelterApi.Controllers;

[Route("queries")]
[ApiController]
public class QueriesController : ControllerBase
{
    private readonly AnimalshelterContext _context;

    public QueriesController(AnimalshelterContext context)
    {
        _context = context;
    }

    [HttpGet("allSheltersWithAnimals")]
    public async Task<IActionResult> AllSheltersWithAnimals()
    {
        try
        {
            var result = await _context.Shelters
                .Include(s => s.Animals)
                .Select(s => new
                {
                    s.Id,
                    s.Name,
                    s.City,
                    s.Capacity,
                    s.RegTime,
                    Animals = s.Animals
                })
                .ToListAsync();

            return StatusCode(200, new { message = "Sikeres lekérdezés!", result });
        }
        catch (Exception ex)
        {
            return StatusCode(400, new { message = $"Hiba történt a lekérdezés során: {ex.Message}"});
        }
    }

    [HttpGet("allAnimalsWithShelter")]
    public async Task<IActionResult> AllAnimalsWithShelter()
    {
        try
        {
            var result = await _context.Animals
                .Join(
                    _context.Shelters,
                    animal => animal.ShelterId,
                    shelter => shelter.Id,
                    (animal, shelter) => new
                    {
                        animal.Id,
                        animal.Name,
                        animal.Species,
                        animal.Age,
                        animal.Weight,
                        animal.RegTime,
                        ShelterName = shelter.Name
                    })
                .ToListAsync();

            return StatusCode(200, new { message = "Sikeres lekérdezés!", result });
        }
        catch (Exception ex)
        {
            return StatusCode(400, new { message = $"Hiba történt a lekérdezés során: {ex.Message}"});
        }
    }

    [HttpGet("animalsOfShelter")]
    public async Task<IActionResult> AnimalsOfShelter([FromQuery] Guid shelterId)
    {
        try
        {
            var shelter = await _context.Shelters
                .Include(s => s.Animals)
                .Where(s => s.Id == shelterId)
                .Select(s => new
                {
                    s.Id,
                    s.Name,
                    s.City,
                    s.Capacity,
                    s.RegTime,
                    Animals = s.Animals
                })
                .FirstOrDefaultAsync();

            if (shelter == null)
            {
                return StatusCode(404, new { message = "Nincs ilyen azonositoval menhely!"});
            }

            return StatusCode(200, new { message = "Sikeres lekérdezés!", result = shelter });
        }
        catch (Exception ex)
        {
            return StatusCode(400, new { message = $"Hiba történt a lekérdezés során: {ex.Message}" });
        }
    }

    [HttpGet("animalCountByShelter")]
    public async Task<IActionResult> AnimalCountByShelter()
    {
        try
        {
            var result = await _context.Shelters
                .Select(s => new
                {
                    ShelterId = s.Id,
                    ShelterName = s.Name,
                    AnimalCount = s.Animals.Count()
                })
                .OrderByDescending(x => x.AnimalCount)
                .ToListAsync();

            return StatusCode(200, new { message = "Sikeres lekérdezés!", result });
        }
        catch (Exception ex)
        {
            return StatusCode(400, new { message = $"Hiba történt a lekérdezés során: {ex.Message}"});
        }
    }
}