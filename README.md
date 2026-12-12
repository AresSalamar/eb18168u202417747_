# Campus · práctica de GET y POST

Una universidad ofrece dos cursos. El estudiante consulta el catálogo y usa el id elegido para matricularse. El catálogo sigue mostrando los mismos cursos después de guardar una matrícula.

## Guía de commits

Esta práctica tiene dos bounded contexts de negocio. Lee cada cambio en orden para ver qué archivos necesita cada operación.

1. [Base de la API](https://github.com/AresSalamar/eb18168u202417747_/commit/7085120) · solución, dependencias y documentación interactiva.
2. [Catalog](https://github.com/AresSalamar/eb18168u202417747_/commit/e3d8eb5) · GET, consulta y datos iniciales.
3. [Enrollments](https://github.com/AresSalamar/eb18168u202417747_/commit/9a9e8f7) · POST, validaciones y comunicación con Catalog.
4. [Integración de Shared](https://github.com/AresSalamar/eb18168u202417747_/commit/50f8906) · infraestructura común y persistencia con UnitOfWork.

Shared proviene de [Learning Center Platform](https://github.com/upc-pre-202620-1asi0730-ahsp/learning-center-platform/tree/04211ef3d92bd98cc50738aff411801a978f5046/Acme.Center.Platform/Shared) bajo [licencia MIT](LICENSE-LearningCenter.md). Se adaptaron los namespaces, AppDbContext y la declaración de Result.Failure. Solo se registran los servicios necesarios para esta práctica. Para probar el caso completo ejecuta la versión final de main con una base vacía.

## Ejecutar en Rider

1. Abre `CampusRepaso.sln` y espera a que NuGet restaure los paquetes. Necesitas el SDK de .NET 10. Si Rider detecta otro, busca «.NET CLI executable path» en Settings.
2. Selecciona el perfil Campus.Api y pulsa Run. También puedes ejecutar `dotnet run --project Campus.Api` desde la carpeta de la solución.
3. Abre [Scalar](http://localhost:5278/scalar/v1) o [el documento OpenAPI](http://localhost:5278/openapi/v1.json) mientras corre el perfil de desarrollo.
4. Abre [Practica.http](Campus.Api/Practica.http) y pulsa el triángulo junto a cada petición en orden. Repite la segunda para comprobar el duplicado.

## GET /api/v1/courses

Este GET consulta todos los cursos sin enviar cuerpo. Devuelve 200 y una lista.

```json
[{"id":1,"name":"Aplicaciones Web"},{"id":2,"name":"Base de Datos"}]
```

Sigue el código en Rider con doble Shift para buscar cada clase. Pon un punto de interrupción dentro de GetAllCourses y ejecuta en Debug.

1. [CoursesController](Campus.Api/Catalog/Interfaces/Rest/CoursesController.cs) combina Route con HttpGet y construye GetAllCoursesQuery.
2. [CourseQueryService](Campus.Api/Catalog/Application/CourseQueryService.cs) recibe la consulta en Handle.
3. [CourseRepository](Campus.Api/Catalog/Infrastructure/CourseRepository.cs) lee con AsNoTracking y ordena por id.
4. De vuelta en el controlador, Select convierte cada entidad en CourseResource. Ok devuelve la lista.

## POST /api/v1/enrollments

Envía el cuerpo con Content-Type application/json. Elige un courseId del GET.

```json
{"courseId":1,"studentCode":"u202612345"}
```

Al crear la primera matrícula en una base vacía se obtiene 201 Created.

```json
{"id":1,"courseId":1,"studentCode":"u202612345"}
```

1. [EnrollmentsController](Campus.Api/Enrollments/Interfaces/Rest/EnrollmentsController.cs) recibe el JSON en CreateEnrollmentResource. El assembler lo convierte a CreateEnrollmentCommand.
2. [EnrollmentCommandService](Campus.Api/Enrollments/Application/EnrollmentCommandService.cs) crea la [entidad](Campus.Api/Enrollments/Domain/Enrollment.cs), que valida el id positivo y el código de estudiante.
3. Enrollments pregunta a Catalog si el curso existe. [CatalogAdapter](Campus.Api/Enrollments/Infrastructure/CatalogAdapter.cs) conecta ICourseLookup con la [fachada pública de Catalog](Campus.Api/Catalog/Interfaces/CatalogFacade.cs). Es una llamada interna entre contextos dentro del mismo proceso.
4. [EnrollmentRepository](Campus.Api/Enrollments/Infrastructure/EnrollmentRepository.cs) usa Add y UnitOfWork.CompleteAsync. Allí se genera el id. En esta práctica el DbContext cumple la función de unidad de trabajo.
5. El controlador convierte la entidad guardada en EnrollmentResource y devuelve 201. No se genera un enlace a una consulta por id porque solo hay dos operaciones.

| Prueba | Resultado |
|---|---|
| Código abc o curso 0 | 400 por datos inválidos |
| Curso 999 con código válido | 404 por curso inexistente |
| Mismo curso y código, incluso cambiando u por U | 409 por matrícula duplicada |
| Mismo estudiante en otro curso disponible | 201 con un nuevo id |

El índice único impide duplicados. En esa prueba EF Core puede registrar el fallo de inserción en consola antes de que el repositorio lo maneje y la API responda 409.

## Persistencia y configuración

[Program.cs](Campus.Api/Program.cs) registra las dependencias. [AppDbContext](Campus.Api/Shared/Infrastructure/Persistence/EntityFrameworkCore/Configuration/AppDbContext.cs) define tablas, índice y datos iniciales. Shared es infraestructura común a los dos contextos. Se agruparon contratos y clases pequeñas por operación para facilitar el repaso.

SQLite crea campus.db en el directorio de ejecución y conserva los registros entre sesiones. Puedes abrir la base en Rider y comprobar la matrícula con esta consulta.

```sql
SELECT id, course_id, student_code FROM enrollments ORDER BY id;
```

Para practicar con MySQL, configura en el perfil local de Rider la variable de entorno `ConnectionStrings__MySql` con el formato `Server=localhost;Port=3306;Database=campus_practica;User=TU_USUARIO;Password=TU_CLAVE`. Usa un esquema vacío dedicado a la práctica y una cuenta con permisos para crear tablas. Reinicia la API. El inicio usa EnsureCreated, que no actualiza tablas existentes. No guardes credenciales en el repositorio.

## Reto de repaso

Antes de enviar el POST, predice el resultado si cambias courseId por 999. Luego pon un punto de interrupción en UnitOfWork.CompleteAsync. ¿Por qué no se alcanza? Sigue el retorno de CourseExistsAsync en el servicio de comandos y comprueba dónde se produce el 404.

