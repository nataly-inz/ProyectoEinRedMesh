using AutoMapper;
using Ein.Dtos;
using Ein.Entidades;
using EinRedMesh.API.Models;
using EinRedMesh.Data.DataContext;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EinRedMesh.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AlumnoController : ControllerBase
    {
        private readonly EinDataContext _context;
        private readonly IMapper _mapper;

        public AlumnoController(EinDataContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }


        [HttpGet]
        public async Task<ActionResult<RespuestaModel>> Get()
        {
            try
            {
                var lista = await _context.Alumnos
                    .Include(x => x.Grupo)
                    .Where(x => x.EstaActivo)
                    .Select(x => _mapper.Map<AlumnoGetDto>(x))
                    .ToListAsync();

                if (lista.Count == 0)
                    return new RespuestaModel(StatusCodes.Status204NoContent,
                        "No existen alumnos");

                return new RespuestaModel(StatusCodes.Status200OK,
                    "Se ejecuto correctamente", lista);
            }
            catch (Exception ex)
            {
                return new RespuestaModel(StatusCodes.Status400BadRequest,
                    ex.Message);
            }
        }


        [HttpGet("{id}")]
        public async Task<ActionResult<RespuestaModel>> GetById(int id)
        {
            try
            {
                var alumno = await _context.Alumnos
                    .Include(x => x.Grupo)
                    .Where(x => x.EstaActivo && x.Id == id)
                    .FirstOrDefaultAsync();

                if (alumno == null)
                    return new RespuestaModel(StatusCodes.Status204NoContent,
                        "No existe el alumno");

                var obj = _mapper.Map<AlumnoGetDto>(alumno);

                return new RespuestaModel(StatusCodes.Status200OK,
                    "Se ejecuto correctamente", obj);
            }
            catch (Exception ex)
            {
                return new RespuestaModel(StatusCodes.Status400BadRequest,
                    ex.Message);
            }
        }


        [HttpPost]
        public async Task<ActionResult<RespuestaModel>> Post([FromBody] AlumnoSetDto alumno)

        //public async Task<ActionResult<RespuestaModel>> Post(AlumnoSetDto newObj)

        {
            try
            {
                if (!ModelState.IsValid)
                    return new RespuestaModel(StatusCodes.Status400BadRequest,
                        "El modelo no es valido");

                var obj = _mapper.Map<AlumnoEntity>(alumno);

                obj.EstaActivo = true;

                await _context.Alumnos.AddAsync(obj);
                await _context.SaveChangesAsync();

                return new RespuestaModel(StatusCodes.Status200OK,
                    "Se ejecuto correctamente", obj);
            }
            catch (Exception ex)
            {
                return new RespuestaModel(StatusCodes.Status400BadRequest,
                    ex.Message);
            }
        }


        [HttpPut]
        public async Task<IActionResult> Put(int id, AlumnoSetDto dto)
        {
            try
            {
                var alumno = await _context.Alumnos.FindAsync(id);

                if (alumno == null)
                    return NotFound();

                alumno.NumeroCuenta = dto.NumeroCuenta;
                alumno.Nombre = dto.Nombre;
                alumno.ApellidoPaterno = dto.ApellidoPaterno;
                alumno.ApellidoMaterno = dto.ApellidoMaterno;
                alumno.FechaNacimiento = dto.FechaNacimiento;
                alumno.Sexo = dto.Sexo;
                alumno.IdGrupo = dto.IdGrupo;

                _context.Alumnos.Update(alumno);
                await _context.SaveChangesAsync();

                return Ok(alumno);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }


        [HttpDelete]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var alumno = await _context.Alumnos
                    .Where(x => x.EstaActivo && x.Id == id)
                    .FirstOrDefaultAsync();

                if (alumno == null)
                    return NotFound();

                alumno.EstaActivo = false;

                _context.Alumnos.Update(alumno);
                await _context.SaveChangesAsync();

                return Ok($"Se elimino correctamente Id {id}");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
