using AutoMapper;
using Ein.Dtos;
using Ein.Entidades;
using EinRedMesh.API.Models;
using EinRedMesh.Data.DataContext;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;


namespace EinRedMesh.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GeneracionesController : ControllerBase
    {

        private readonly EinDataContext _context;
        private readonly IMapper _mapper;

        public GeneracionesController(EinDataContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }






        [HttpGet]//CONSULTAR INFORMACION
        public async Task<ActionResult<RespuestaModel>> Get()

        {
            try
            {
                var lista = await _context.Generacion.Where(x=> x.EstaActivo==true)
               .Select(x => _mapper.Map<GeneracionGetDto>(x))
               .ToListAsync();
                if (lista.Count == 0)
                    return new RespuestaModel(StatusCodes.Status204NoContent,"No existe contenido en las generaciones");
                return new RespuestaModel(StatusCodes.Status200OK,"Se ejecuto correctamente",lista);
              
            }
            catch (Exception ex)
            {
                return new RespuestaModel(StatusCodes.Status400BadRequest,ex.Message);
            }
            
        }
       
        
        [HttpGet("{id}")]//CONSULTAR INFORMACION POR Id
        public async Task<ActionResult<RespuestaModel>> GetById(int id)
        {
            try
            {
                var generacion = await _context.Generacion.Where(x=> x.EstaActivo && x.Id==id).FirstOrDefaultAsync() ;

                if (generacion == null)
                    return new RespuestaModel(StatusCodes.Status204NoContent, "No existe el recurso");

                var obj = _mapper.Map< GeneracionGetDto>(generacion);
                return new RespuestaModel(StatusCodes.Status200OK, "Se ejecuto correctamente", obj);

            }

            catch(Exception ex)
            {
                return new RespuestaModel(StatusCodes.Status400BadRequest, ex.Message);
            }
     

        }


        [HttpPost ]//AGREGAR INFORMACION
        public async Task<ActionResult<RespuestaModel>> post(GeneracionSetDto newObj)
        {
            try 
            {
                if (!ModelState.IsValid)
                    return new RespuestaModel(StatusCodes.Status400BadRequest, "El modelo no es valido");

                //var generacion =await _context.Generacion.Where(x => x.EstaActivo && x.Id == id).FirstOrDefaultAsync();
                //if (generacion == null)
                //    return NotFound();





                var obj = _mapper.Map< GeneracionEntity>(newObj);

               await _context.Generacion.AddAsync(obj);
               await _context.SaveChangesAsync();
                return new RespuestaModel(200, "Se ejecuto correctamente", obj);
            }
            catch(Exception ex)
            {
                return new RespuestaModel(StatusCodes.Status400BadRequest, ex.Message);
            }

            
        }


        [HttpDelete] //ELIMINAR INFORMACION
        public async Task< IActionResult> Delete(int id)
        {
            try
            {
                var generacion = await _context.Generacion.Where(x=> x.EstaActivo && x.Id==id).FirstOrDefaultAsync();
                if (generacion == null)
                    return NotFound();

              //  _context.Generacion.Remove(generacion);

                    generacion.EstaActivo = false;
                _context.Generacion.Update(generacion);
              await  _context.SaveChangesAsync();

                return Ok($"Se elimino correctamente Id {id}");
            }
            catch(Exception ex)
            {
                return BadRequest(ex.Message);
            }

        }




        [HttpPut]//sirve para modificar datos

        public async Task< IActionResult> Edit(int id, GeneracionSetDto obj)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest();

                var generacion = await _context.Generacion.FindAsync(id);

                if (generacion == null)
                    return NotFound();

                generacion.Nombre = obj.Nombre;

                _context.Generacion.Update(generacion);
              await  _context.SaveChangesAsync();

                return Ok(new { Mensaje = $"Se modifico correctamente el Id:{id}", Data = obj });
            }
            catch(Exception ex)
            {
                return BadRequest(ex.Message);
            }




            
        }




    } 

}

