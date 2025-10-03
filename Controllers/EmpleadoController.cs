using Microsoft.AspNetCore.Mvc;
using prjAPI4.Data;
using prjAPI4.Models.catEmpleados;
using System.Net; // Se agrega para usar HttpStatusCode

namespace prjAPI4.Controllers
{
    // 1. CORRECCIÓN CLAVE: Se añade el atributo [ApiController] y [Route]
    // Esto es crucial para que ASP.NET Core lo reconozca y mapee las rutas.
    [ApiController]
    [Route("api/[controller]")] // Define la ruta base como /api/empleado
    public class EmpleadoController : ControllerBase
    {
        private readonly clsCatEmpleadosData _objEmpleadoData;

        public EmpleadoController(clsCatEmpleadosData empleadoData)
        {
            _objEmpleadoData = empleadoData;
        }

        // GET: /api/empleado
        [HttpGet]
        public async Task<IActionResult> Listar()
        {
            List<clsCatEmpleados> lista = await _objEmpleadoData.listaEmpleados();

            // Retorno usando Ok() que es el equivalente a StatusCode(200)
            return Ok(lista);
        }

        // GET: /api/empleado/5
        [HttpGet("{IdEmpleado}")]
        public async Task<IActionResult> ObtenerEmpleado(int IdEmpleado)
        {
            clsCatEmpleados objeEmpleado = await _objEmpleadoData.ObtenerEmpleado(IdEmpleado);

            // 2. MEJORA: Validar si el objeto fue encontrado
            if (objeEmpleado == null || objeEmpleado.intIdEmpleado == 0)
            {
                return NotFound(new { mensaje = $"Empleado con Id {IdEmpleado} no encontrado." });
            }

            return Ok(objeEmpleado);
        }

        // POST: /api/empleado
        [HttpPost]
        public async Task<IActionResult> Crear([FromBody] clsCatEmpleados objeEmpleado)
        {
            // Se recomienda usar el chequeo de ModelState para validar el objeto
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            bool respuesta = await _objEmpleadoData.CrearEmpleado(objeEmpleado);
            
            // 3. MEJORA: Usar StatusCode(201) Created para una creación exitosa
            if (respuesta)
            {
                // Devuelve el estado 201 y un mensaje de éxito
                return StatusCode((int)HttpStatusCode.Created, new { isSuccess = true, mensaje = "Empleado creado correctamente." });
            }
            // 4. MEJORA: Usar StatusCode(500) para un error en la base de datos
            return StatusCode((int)HttpStatusCode.InternalServerError, new { isSuccess = false, mensaje = "Error al crear el empleado en la base de datos." });
        }

        // PUT: /api/empleado
        [HttpPut]
        public async Task<IActionResult> Editar([FromBody] clsCatEmpleados objeEmpleado)
        {
            // 5. ERROR DE COMPILACIÓN: El método 'EditarEmpleado' debe existir en clsCatEmpleadosData.
            // Asumiendo que existe en tu capa de datos:
            bool respuesta = await _objEmpleadoData.EditarEmpleado(objeEmpleado);
            
            if (respuesta)
            {
                return Ok(new { isSuccess = true, mensaje = "Empleado editado correctamente." });
            }

            return NotFound(new { isSuccess = false, mensaje = "Empleado no encontrado o error al editar." });
        }

        // DELETE: /api/empleado/5
        [HttpDelete("{IdEmpleado}")]
        public async Task<IActionResult> Eliminar(int IdEmpleado)
        {
            // 6. ERROR DE COMPILACIÓN: El método 'EliminarEmpleado' debe existir en clsCatEmpleadosData.
            // Asumiendo que existe en tu capa de datos:
            bool respuesta = await _objEmpleadoData.EliminarEmpleado(IdEmpleado);
            
            if (respuesta)
            {
                return Ok(new { isSuccess = true, mensaje = $"Empleado con Id {IdEmpleado} eliminado." });
            }
            
            return NotFound(new { isSuccess = false, mensaje = "Empleado no encontrado o error al eliminar." });
        }
    }
}