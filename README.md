# Plataforma de exámenes (Banco)

Examen Final de Programación. Sistema en capas con ASP.NET WebForms (.NET Framework 4.7.2) + C# + SQL Server, donde un usuario inicia sesión, realiza un examen con preguntas guardadas en la base de datos y obtiene una nota que queda registrada.

Integrante: Santiago Vega Camacho

---

## 1. Cómo ejecutar

Requisitos: Visual Studio 2022 (con la carga de trabajo "Desarrollo de ASP.NET y web" y .NET Framework 4.7.2) y SQL Server (el proyecto usa `.\SQLEXPRESS`).

1. Abrir `basedatos/ExamenDB.sql` (carpeta `Banco/basedatos`) en SQL Server Management Studio y ejecutarlo completo. Es un script único: elimina y vuelve a crear la base `ExamenDB`, con tablas, datos iniciales, procedimientos almacenados y las 20 preguntas.
2. Si su servidor no es `.\SQLEXPRESS`, cambiar la cadena `ExamenDB` en `Banco/Web.config`.
3. Abrir `Banco.slnx` en Visual Studio y presionar F5 (IIS Express).
4. Iniciar sesión con un usuario de prueba:

| Rol | Correo | Contraseña |

| Administrador | admin@examen.com | Admin123! |
| Estudiante | estudiante@examen.com | Estudiante123! |

Las contraseñas de prueba deben cambiarse en un entorno real. Se guardan como hash, nunca en texto plano.

## 2. Qué hace el sistema

- Login y sesión: inicio y cierre de sesión; el usuario queda en la sesión de ASP.NET. Las páginas internas exigen sesión y las de `Admin/` solo las abre el rol Administrador. El mensaje de error no revela si falló el correo o la clave.
- CRUD (solo administrador): Roles, Tipos, Personas, Usuarios y Preguntas con sus Respuestas en la misma pantalla. Validaciones: campos obligatorios, correo único, una sola respuesta correcta por pregunta, y no se borra lo que está en uso.
- Examen: el estudiante recorre las preguntas con Anterior / Siguiente, la respuesta se guarda y reaparece marcada al volver, y puede cambiarla. Al finalizar se calcula la nota de 0 a 100, se guarda y se muestra el resultado (nota, aprobado/reprobado, aciertos y preguntas falladas).
- Historial: cada estudiante ve sus intentos; el administrador ve todos.
- Interfaz: una página maestra (`Sitio.Master`) con menú según el rol y una hoja de estilos externa (`css/sitio.css`) que se adapta a pantallas de celular.

## 3. Arquitectura en capas

| `Presentacion` | Páginas, controles, estilos, sesión y menú. Muestra datos y recoge lo que escribe el usuario. | No calcula notas ni abre conexiones. Solo llama a `Logica`. |
| `Logica` | Reglas: autenticar, validar datos, calificar, decidir si aprueba, quién ve qué historial. | No conoce páginas, sesión ni SQL. |
| `Datos` | Ejecuta procedimientos almacenados con parámetros y convierte filas en entidades (`Db.cs` es interna a esta capa). | No decide reglas de negocio. |
| `Entidades` | Clases que representan tablas y resultados (`Usuario`, `Pregunta`, `Intento`...), más las excepciones `ValidacionException` y `DatosException`. | No tiene lógica de acceso ni de pantalla. |

Por qué `Entidades` es compartida: las tres capas necesitan hablar el mismo "idioma" de objetos. Si cada capa tuviera sus propias clases habría que copiar datos entre ellas sin ganar nada. Por eso se ubica en un lugar neutral que no depende de nadie, y las demás capas dependen de ella.

Dependencias: `Presentacion` solo llama a `Logica`, y `Logica` solo llama a `Datos`. `Presentacion` no usa `Banco.Datos` ni `System.Data.SqlClient`, y `Logica` no usa `System.Web`.

Todo está en un solo proyecto, organizado en carpetas y namespaces. El compilador no impide saltarse una capa; la separación se mantiene por convención y por revisión.

## 4. Base de datos

Todas las operaciones se hacen con procedimientos almacenados y parámetros (`SqlCommand` con `CommandType.StoredProcedure`); nunca se concatena texto SQL.

Tablas principales: `Rol`, `Tipo`, `Persona`, `Usuario`, `Pregunta`, `Respuesta`, `Intento` e `IntentoRespuesta`.

- `Intento` guarda quién hizo el examen, cuándo, el estado (`EnCurso` o `Finalizado`) y la nota.
- `IntentoRespuesta` guarda una fila por pregunta del intento, con su orden fijo y la respuesta elegida.

Los errores de negocio se lanzan desde los procedimientos con `THROW` (números desde 50010) y se muestran en pantalla como mensajes en español.

## 5. Cinco decisiones de diseño

1. La respuesta elegida se guarda en la base de datos, no en variables estáticas ni en la sesión. Cada intento tiene sus filas en `IntentoRespuesta`, así que dos usuarios haciendo el examen al mismo tiempo no comparten estado, y si recarga la página o regresa a una pregunta, su respuesta sigue marcada.
2. La nota se calcula en la capa de lógica con datos de la base, nunca con lo que envía el navegador. `ExamenLogica.Finalizar` pide a la base lo elegido y lo correcto, calcula `aciertos × 100 / total` y guarda el resultado. El procedimiento `usp_Intento_Finalizar` solo funciona si el intento sigue `EnCurso`, así que no se puede repetir la acción para cambiar la nota.
3. Las claves se guardan con hash PBKDF2 y una sal distinta por usuario. Si alguien ve la tabla `Usuario`, no obtiene las claves. La comparación se hace en tiempo constante, y si el correo no existe igual se calcula un hash para que el tiempo de respuesta no delate qué correos existen.
4. Las reglas de integridad viven también en la base de datos. Un índice único filtrado garantiza una sola respuesta correcta por pregunta, y una llave foránea compuesta impide guardar una opción que pertenezca a otra pregunta. Así la regla se cumple aunque alguien llame al procedimiento sin pasar por la pantalla.
5. Lo que ya se usó en un examen se desactiva, no se borra ni se cambia. Una pregunta con intentos no se elimina, y en ella no se puede cambiar cuál es la correcta ni borrar respuestas. Así la nota guardada y el detalle del resultado nunca se contradicen. Un usuario con intentos tampoco se elimina: se desactiva.

Medidas de seguridad adicionales: el ViewState se liga a la sesión del usuario (`ViewStateUserKey`, defensa contra CSRF), las cookies son `HttpOnly` y `SameSite=Lax`, y se envían encabezados `X-Frame-Options` y `X-Content-Type-Options`. Todo texto que viene de la base se codifica antes de mostrarse en pantalla.

## 6. Limitaciones conocidas

- No se regenera el identificador de sesión al iniciar sesión (fijación de sesión).
- Las capas están separadas por carpetas y namespaces, no por proyectos.
- Al empezar un examen quedan registradas todas las preguntas válidas, así que desde el primer intento ya no se puede cambiar la respuesta correcta de ninguna. Es una decisión estricta a propósito.
- El examen incluye todas las preguntas válidas en orden fijo; la nota mínima para aprobar es 70 (constante `NotaMinimaAprobacion` en `ExamenLogica`).

## 7. Informe de hallazgos

Ver `Hallazgos.pdf`

## 8. Declaración de uso de IA

Se utilizó IA para resolver errores, revisar y corregir código. También se le consulto a como utilizar ciertas herramientas y comandos de progarmación, revisando que todo esté en su lugar.