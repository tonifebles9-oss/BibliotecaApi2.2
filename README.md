# 📚 BibliotecaApi2.1

API REST desarrollada con ASP.NET Core para la gestión de libros y autores. El proyecto utiliza Entity Framework Core con PostgreSQL y modela una relación Uno a Muchos entre las entidades Author y Book mediante Fluent API.

---

## 🚀 Tecnologías utilizadas

- ASP.NET Core 9
- Entity Framework Core
- PostgreSQL
- Npgsql
- Docker
- Swagger / OpenAPI
- Git y GitHub

---

## 🗄️ Base de datos

Motor de base de datos:

- PostgreSQL

ORM:

- Entity Framework Core

Relación implementada:

- Un Author puede tener muchos Books.
- Un Book pertenece a un solo Author.

La relación fue configurada utilizando **Fluent API** en `AppDbContext`.

---

## ▶️ Cómo ejecutar el proyecto

### 1. Clonar el repositorio

```bash
git clone https://github.com/TU-USUARIO/BibliotecaApi2.1.git
```

### 2. Entrar al proyecto

```bash
cd BibliotecaApi2.1
```

### 3. Restaurar paquetes

```bash
dotnet restore
```

### 4. Aplicar las migraciones

```bash
dotnet ef database update
```

### 5. Ejecutar la aplicación

```bash
dotnet run
```

---

## 📘 Documentación

Swagger estará disponible en:

```
https://localhost:xxxx/swagger
```

o

```
http://localhost:xxxx/swagger
```

---

## 📌 Endpoints disponibles

### Authors

| Método | Endpoint | Descripción |
|---------|----------|-------------|
| GET | /api/authors | Obtener todos los autores |
| GET | /api/authors/{id} | Obtener un autor por Id |
| POST | /api/authors | Crear un autor |
| PUT | /api/authors/{id} | Actualizar un autor |
| DELETE | /api/authors/{id} | Eliminar un autor |

---

### Books

| Método | Endpoint | Descripción |
|---------|----------|-------------|
| GET | /books | Obtener todos los libros |
| GET | /books/{id} | Obtener un libro por Id |
| POST | /books | Crear un libro |
| PATCH | /books/{id} | Actualizar un libro |
| DELETE | /books/{id} | Eliminar un libro |

---

## 🧪 Pruebas

Los endpoints fueron probados utilizando:

- Postman
- Swagger UI

---

## 📂 Estructura del proyecto

```
Data/
Modules/
 ├── Authors/
 └── Books/
Program.cs
appsettings.json
```

---

## 👨‍💻 Autor

**alexander Febles**

Proyecto académico de Ingeniería de Software.