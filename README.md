# SistemaInventario

Aplicación de escritorio para administrar el inventario de un pequeño comercio. Está desarrollada en C# con Windows Forms y utiliza SQLite para guardar la información.

## Funcionalidades

- Alta, consulta, edición y eliminación de productos, categorías y proveedores.
- Registro de movimientos de entrada y salida que actualizan el stock.
- Búsqueda en las tablas de los formularios.
- Informes de productos con stock en cero, stock negativo, stock alto y menor cantidad de movimientos en un período.
- Inicio de sesión con dos roles: Administrador y Consulta.
- Cada usuario tiene un correo electrónico, administrable desde la sección Usuarios.
- Administración de usuarios de consulta: crear cuentas, cambiar contraseñas y desactivarlas.
- Copias de seguridad de la base de datos desde el menú del Administrador.
- Recuperación de la contraseña del Administrador con un código temporal enviado por correo electrónico.
- El administrador puede crear usuarios de consulta; estos pueden ver la información, pero no modificarla desde la aplicación.

## Tecnologías

- C# y Windows Forms sobre .NET Framework 4.7.2.
- SQLite mediante Microsoft.Data.Sqlite 6.0.36.
- Visual Studio y NuGet.

## Requisitos

- Windows.
- Visual Studio con la carga de trabajo **Desarrollo de escritorio de .NET**.
- .NET Framework 4.7.2 Developer Pack o una versión compatible instalada.

## Cómo ejecutar el proyecto

1. Clona este repositorio o descarga sus archivos.
2. Abre `SistemaInventario.slnx` en Visual Studio.
3. Espera a que Visual Studio restaure los paquetes NuGet. Si no lo hace automáticamente, usa **Compilar > Restaurar paquetes NuGet**.
4. Comprueba que `SistemaInventario.bd.db` esté presente en la raíz del proyecto. El proyecto la copia a la carpeta de salida durante la compilación.
5. Ejecuta el proyecto con **F5** o **Depurar > Iniciar depuración**.

La aplicación busca el archivo `SistemaInventario.bd.db` junto al ejecutable. Si se mueve el ejecutable fuera de Visual Studio, hay que copiar la base de datos a esa misma carpeta. La cadena de conexión se configura en `App.config`.

## Primer inicio y usuarios

Al iniciar por primera vez, la aplicación solicita crear el usuario Administrador con nombre de usuario, correo electrónico y contraseña. El usuario debe tener al menos 3 caracteres y la contraseña 8; no hay credenciales predeterminadas. Desde **Usuarios**, el Administrador puede crear cuentas de Consulta con su email, cambiar sus contraseñas, desactivarlas y actualizar correos existentes.

Para recuperar la contraseña del Administrador, configura primero el envío SMTP (ver abajo). En **Olvidé contraseña**, escribe el nombre de usuario y solicita un código. Se envía al correo asociado, vence en 15 minutos y solo se puede usar una vez. Luego se ingresa el código y la nueva contraseña dos veces. Una cuenta anterior que no tenga correo registrado necesita que el Administrador actualice su email desde **Usuarios** mientras pueda iniciar sesión. Si se perdió el acceso antes de registrar un correo, se requiere el procedimiento de emergencia: cerrar el programa, respaldar el archivo `.db` correcto y eliminar las filas de la tabla `Usuarios` con DB Browser para crear de nuevo la cuenta Administradora. Esto elimina usuarios, pero conserva productos, categorías y movimientos; no borres el archivo de base de datos.

### Configurar el envío de correo

El programa está configurado para Gmail con SMTP seguro: servidor `smtp.gmail.com` y puerto `587`. El servidor y el puerto son los valores predeterminados; no hace falta definir variables para ellos. Para autenticar el envío, configura estas variables de entorno de Windows en el equipo que ejecuta la aplicación; luego cierra y vuelve a abrir Visual Studio:

- `SISTEMA_INVENTARIO_SMTP_USER`: dirección Gmail que enviará los mensajes.
- `SISTEMA_INVENTARIO_SMTP_PASSWORD`: contraseña de aplicación de Google, no la contraseña normal de Gmail.
- `SISTEMA_INVENTARIO_SMTP_FROM`: opcional, dirección remitente si difiere de la cuenta autenticada.
- `SISTEMA_INVENTARIO_SMTP_HOST`: opcional, servidor SMTP; por defecto `smtp.gmail.com`.
- `SISTEMA_INVENTARIO_SMTP_PORT`: opcional, puerto SMTP; por defecto `587`.

Para obtener una contraseña de aplicación, la cuenta de Google debe tener activada la verificación en dos pasos. En la configuración de la Cuenta de Google, busca **Contraseñas de aplicaciones**, crea una para este programa y guarda el valor en la variable `SISTEMA_INVENTARIO_SMTP_PASSWORD`. Si esa opción no aparece, Google puede no permitirla para esa cuenta o configuración.

En Windows puedes abrir **Editar las variables de entorno de la cuenta**, crear las variables de usuario indicadas y reiniciar Visual Studio. No escribas la contraseña de aplicación en `App.config`, el código o GitHub, y no la compartas por el chat.

Las contraseñas y códigos se guardan como hashes con sal, no como texto legible. Las copias creadas desde **Crear copia de seguridad** contienen la base completa, incluidos datos, emails y hashes de credenciales; guardalas en un lugar privado. Los permisos de Consulta se aplican dentro de la aplicación y no protegen el archivo SQLite si alguien puede abrirlo directamente con otra herramienta.

## Estructura del proyecto

El proyecto mantiene una estructura sencilla dentro de una sola aplicación:

- `Entidades`: clases que representan los datos, como Producto, Categoría, Proveedor y MovimientoStock.
- `Dao`: acceso a SQLite y operaciones de datos.
- `Formularios`: ventanas de la aplicación y sus pantallas.
- `Utilidades`: conexión a la base, sesión y funciones auxiliares.
- `Program.cs`: punto de entrada de la aplicación.
- `App.config`: configuración de la conexión SQLite.

## Estado

Proyecto personal en desarrollo. Las funciones principales de gestión, movimientos, informes y roles de usuario están implementadas; se continúa probando y mejorando la aplicación.
