# ApiPatients
API en **.NET 8** para gestionar pacientes, incluyendo creación, actualización, eliminación, filtros y exportación a CSV.

---

## 📝 Descripción

Esta API permite:

- Crear, actualizar y eliminar pacientes.  
- Filtrar la lista de pacientes según criterios.  
- Exportar la información a un archivo CSV.  
- Manejar concurrencia mediante `RowVersion` en operaciones `DELETE` y `PATCH`.

Versión de la API: **v1**  
Tecnología: **.NET 8**, **SQL Server**, **Entity Framework Core**

---

## ⚙️ Requisitos previos

- .NET 8.0
- SQL Server (local o remoto, se recomienda SQLEXPRESS)  
- Visual Studio 2022 (o cualquier editor compatible con .NET 8)

---

## 🗄️ Configuración de la base de datos

1. Asegúrate de tener SQL Server en ejecución.  
2. Configura la cadena de conexión en `appsettings.Development.json`:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=NAIVER\\SQLEXPRESS;Database=PatientsDb;Integrated Security=True;TrustServerCertificate=True"
}
```
Reemplaza NAIVER\\SQLEXPRESS si tu servidor tiene otro nombre o instancia.

---

**a) Usando terminal o CMD/PowerShell/Git Bash**
1. cd RUTA_DE_TU_PROYECTO
2. dotnet ef database update

**b) Usando Visual Studio (Consola del Administrador de Paquetes NuGet)**
- Update-Database

---

**Configuración de la API**

La API correrá en los puertos por defecto asignados por .NET:

- HTTP: http://localhost:5000
- HTTPS: https://localhost:5001
- 
El entorno por defecto es Development.

---

**Endpoints de la API**
La API está versionada bajo /api/v1/patients.

**Método	Ruta	Descripción**
- POST	/api/v1/patients	Crear un nuevo paciente
- GET	/api/v1/patients	Listar todos los pacientes con filtros opcionales
- GET	/api/v1/patients/{id}	Obtener un paciente específico por su ID
- GET	/api/v1/patients/export	Exportar la lista de pacientes a un archivo CSV
- DELETE	/api/v1/patients/{id}	Eliminar un paciente usando su ID y RowVersion (control de concurrencia)
- PATCH	/api/v1/patients/{id}	Actualizar parcialmente un paciente usando su ID y RowVersion

**Nota:** Para los endpoints de DELETE y PATCH, se requiere enviar la propiedad RowVersion para garantizar la concurrencia.

---

**Notas importantes**
- Para cambiar puertos o configuraciones, se puede modificar launchSettings.json o usar variables de entorno.

---

## Estructura y organización

El backend está diseñado de manera modular y clara, para que sea fácil de mantener y entender:

- **Controllers:** Manejan las solicitudes del cliente y devuelven respuestas.
- **DbContext:** Gestionan la conexión y el manejo de la base de datos.
- **DTOs:** Permiten enviar y recibir datos sin exponer directamente las entidades internas.
- **Entities:** Representan las tablas y relaciones de la base de datos.
- **Migrations:** Guardan el historial de cambios de la base de datos para su versionamiento.

## Decisiones de diseño

- Se usan **DTOs** para controlar los datos que se envían al cliente y aplicar validaciones específicas.
- Se implementó un sistema de **auditoría y logs** que registra operaciones importantes (crear, actualizar, eliminar).
- Todas las respuestas de la API son **consistentes** (`Succeeded`, `Message`, `Data`, `Errors`) para simplificar el manejo de errores en el cliente.
