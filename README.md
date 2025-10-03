
# prjAPI4

API de ASP.NET Core para la gestión de empleados.

## Descripción

Este proyecto implementa una API RESTful para realizar operaciones CRUD (Crear, Leer, Actualizar, Eliminar) sobre una entidad de Empleados.

## Funcionalidades Principales

La API expone los siguientes puntos finales para interactuar con los datos de los empleados:

### Endpoints de la API

- **`GET /api/empleado`**
  - **Descripción:** Obtiene un listado de todos los empleados.
  - **Respuesta Exitosa (Código 200):** Un arreglo de objetos de empleado.

- **`GET /api/empleado/{IdEmpleado}`**
  - **Descripción:** Obtiene un empleado específico por su `IdEmpleado`.
  - **Parámetros de URL:**
    - `IdEmpleado` (entero): El ID del empleado a obtener.
  - **Respuesta Exitosa (Código 200):** Un objeto de empleado.
  - **Respuesta de Error (Código 404):** Si no se encuentra el empleado.

- **`POST /api/empleado`**
  - **Descripción:** Crea un nuevo empleado.
  - **Cuerpo de la Solicitud:** Un objeto de empleado en formato JSON.
  - **Respuesta Exitosa (Código 201):** Un mensaje de confirmación.
  - **Respuesta de Error (Código 400):** Si el modelo de la solicitud no es válido.
  - **Respuesta de Error (Código 500):** Si ocurre un error en el servidor.

- **`PUT /api/empleado`**
  - **Descripción:** Actualiza un empleado existente.
  - **Cuerpo de la Solicitud:** Un objeto de empleado en formato JSON con los datos a actualizar.
  - **Respuesta Exitosa (Código 200):** Un mensaje de confirmación.
  - **Respuesta de Error (Código 404):** Si no se encuentra el empleado a editar.

- **`DELETE /api/empleado/{IdEmpleado}`**
  - **Descripción:** Elimina un empleado por su `IdEmpleado`.
  - **Parámetros de URL:**
    - `IdEmpleado` (entero): El ID del empleado a eliminar.
  - **Respuesta Exitosa (Código 200):** Un mensaje de confirmación.
  - **Respuesta de Error (Código 404):** Si no se encuentra el empleado a eliminar.

### Modelo `clsCatEmpleados`

El objeto de empleado tiene la siguiente estructura:

```json
{
  "intIdEmpleado": 0,
  "strNombreCompleto": "string",
  "strCorreo": "string",
  "dblSueldo": 0,
  "strFechaContratacion": "string",
  "strEstatus": "string"
}
```

## Cómo Empezar

1.  Clona este repositorio.
2.  Abre la solución `prjAPI4.sln` con Visual Studio.
3.  Configura la cadena de conexión a la base de datos en `appsettings.json`.
4.  Ejecuta el proyecto.
