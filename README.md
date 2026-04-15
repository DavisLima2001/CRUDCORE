CRUD de Contactos - ASP.NET Core MVC

Este es un proyecto CRUD (Crear, Leer, Actualizar, Eliminar) desarrollado con ASP.NET Core MVC y SQL Server, utilizando procedimientos almacenados y una arquitectura por capas.

Tecnologías utilizadas

ASP.NET Core MVC
C#
SQL Server
ADO.NET (Microsoft.Data.SqlClient)
HTML, CSS

Arquitectura

El proyecto está organizado en capas:

Models → Representación de datos

Datos → Acceso a base de datos

Controllers → Lógica de aplicación

Views → Interfaz de usuario

Funcionalidades

✔ Listar contactos

✔ Crear nuevos contactos

✔ Editar contactos

✔ Eliminar contactos

✔ Uso de procedimientos almacenados

✔ Conexión a SQL Server

Base de datos

Tabla principal:

CREATE TABLE Contacto (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Nombre VARCHAR(100),
    Telefono VARCHAR(20),
    Correo VARCHAR(100)
);

Configuración

Editar el archivo appsettings.json:

"ConnectionStrings": {
  "CadenaSQL": "Data Source=TU_SERVIDOR;Initial Catalog=DBCRUDCORE;Integrated Security=true;TrustServerCertificate=True"
}

Cómo ejecutar el proyecto

Clonar el repositorio:

git clone https://github.com/TU-USUARIO/TU-REPO.git

Abrir en Visual 

Configurar la cadena de conexión

Ejecutar el proyecto

Autor

Desarrollado por Davis Lima

Apasionado por el desarrollo de software y aprendizaje autodidacta 🚀

Notas

Este proyecto fue desarrollado con fines educativos para reforzar conocimientos en desarrollo web con .NET.
