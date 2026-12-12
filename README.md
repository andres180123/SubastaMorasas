# 🔨 SubastaMorasas

### Sistema web de gestión de subastas y ofertas en línea

**SubastaMorasas** es una aplicación web desarrollada para administrar productos, usuarios, subastas y ofertas en línea. Su propósito es facilitar la organización de procesos de subasta mediante una plataforma web intuitiva y funcional.

## 📌 Descripción del proyecto

El sistema permite gestionar productos disponibles para subasta, consultar información de las subastas y registrar ofertas realizadas por los usuarios.

Este proyecto forma parte del desarrollo académico de un sistema web utilizando tecnologías de desarrollo modernas y una base de datos relacional.

## 🎯 Objetivo general

Desarrollar una plataforma web que permita administrar de manera organizada los productos, usuarios y procesos de subastas, facilitando la participación y consulta de ofertas.

## 🛠️ Tecnologías utilizadas

- **Lenguaje:** C#
- **Framework:** ASP.NET Core MVC
- **Plataforma:** .NET 10
- **Base de datos:** MariaDB
- **ORM:** Entity Framework Core
- **Proveedor de base de datos:** Pomelo
- **Frontend:** HTML5, CSS3, Bootstrap y JavaScript
- **Comunicación en tiempo real:** SignalR

## ⚙️ Módulos del sistema

- Gestión de usuarios y acceso al sistema.
- Gestión y administración de productos.
- Administración y consulta de subastas.
- Registro y consulta de ofertas.
- Visualización de información de productos y subastas.

## 💻 Requisitos para ejecutar el proyecto

- Windows 10 o superior.
- Visual Studio Code o Visual Studio.
- .NET SDK 10.
- XAMPP con MariaDB.
- Git (opcional, para clonar el repositorio).
- Navegador web actualizado.

## 📥 Instalación

### 1. Descargar el proyecto

Clonar el repositorio desde GitHub:

```bash
git clone https://github.com/andres180123/SubastaMorasas.git
```

Entrar a la carpeta:

```bash
cd SubastaMorasas
```

### 2. Preparar la base de datos

1. Instalar y abrir XAMPP.
2. Iniciar el servicio MySQL (MariaDB).
3. Abrir phpMyAdmin desde el navegador:

```text
http://localhost/phpmyadmin
```

4. Crear una base de datos llamada:

```text
subastamorasas
```

**Nota:** La estructura de tablas debe corresponder a los modelos y al contexto de datos del proyecto.

### 3. Configurar la conexión

Crear un archivo llamado `appsettings.Development.json` en la carpeta principal del proyecto.

Agregar la siguiente configuración, ajustando los datos según la instalación local de MariaDB:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=127.0.0.1;Port=3306;Database=subastamorasas;User=root;Password=;SslMode=None;Pooling=true;ConnectionTimeout=5;"
  }
}
```

Si el usuario de MariaDB tiene contraseña, debe configurarse en el campo `Password`.

**Importante:** Este archivo contiene información de conexión local y no debe publicarse en GitHub.

### 4. Restaurar dependencias

Desde la terminal, ejecutar:

```bash
dotnet restore
```

### 5. Ejecutar el proyecto

```bash
dotnet run
```

Abrir en el navegador la dirección local que indique la terminal.

## 📂 Estructura del proyecto

```text
SubastaMorasas/
│
├── Controllers/
├── Data/
├── Models/
├── Views/
├── Properties/
├── wwwroot/
│   ├── css/
│   ├── images/
│   ├── js/
│   └── lib/
│
├── appsettings.json
├── appsettings.Development.json
├── Program.cs
└── SubastaMorasas.csproj
```

## 🔐 Seguridad y configuración

Las credenciales de conexión de la base de datos se mantienen en la configuración local de desarrollo y se excluyen del repositorio mediante `.gitignore`.

## 👨‍💻 Autor

**Andres Mojica Arias**

## 🎓 Proyecto académico

Proyecto Cuatrimestral con Inteligencia Artificial.

**Proyecto:** SubastaMorasas  
**Tecnología principal:** ASP.NET Core MVC y C#  
**Base de datos:** MariaDB

---

© 2026 SubastaMorasas. Proyecto académico.