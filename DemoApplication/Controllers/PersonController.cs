using DemoApplication.ApplicationService;
using Microsoft.AspNetCore.Mvc;

namespace DemoApplication.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PersonController : ControllerBase
    {
        private readonly IPersonApplicationService _personApplicationService;

        public PersonController(IPersonApplicationService personApplicationService)
        {
            _personApplicationService = personApplicationService;
        }

        // GET: api/Person
        [HttpGet]
        public IActionResult GetAllPersons()
        {
            var persons = _personApplicationService.GetAll();
            return Ok(persons);
        }

        // GET: api/Person/5
        [HttpGet("{id}")]
        public IActionResult GetPersonById(int id)
        {
            var person = _personApplicationService.GetById(id);
            if (person == null)
            {
                return NotFound(); // 404 Not Found statusu
            }
            return Ok(person);
        }

        // POST: api/Person
        [HttpPost]
        public IActionResult AddPerson([FromBody] PersonDto personDto)
        {
            if (personDto == null)
            {
                return BadRequest("Person data is null."); // 400 Bad Request statusu
            }

            var createdPerson = _personApplicationService.Add(personDto);

            // HTTP 201 Created statusu ilə yeni yaradılan obyekti qaytar
            return CreatedAtAction(nameof(GetPersonById), new { id = createdPerson.PersonId }, createdPerson);
        }

        // PUT: api/Person/5
        [HttpPut("{id}")]
        public IActionResult UpdatePerson(int id, [FromBody] PersonDto personDto)
        {
            if (personDto == null)
            {
                return BadRequest();
            }

            // Mövcud olub-olmadığını yoxlayaq
            var existingPerson = _personApplicationService.GetById(id);
            if (existingPerson == null)
            {
                return NotFound();
            }

            _personApplicationService.Update(id, personDto);
            return NoContent(); // 204 No Content statusu (uğurlu, amma cavab body-si yoxdur)
        }

        // DELETE: api/Person/5
        [HttpDelete("{id}")]
        public IActionResult DeletePerson(int id)
        {
            var existingPerson = _personApplicationService.GetById(id);
            if (existingPerson == null)
            {
                return NotFound();
            }

            _personApplicationService.Delete(id);
            return NoContent();
        }
    }
}
