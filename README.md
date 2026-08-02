# Agenda Electrónica

Aplicación de escritorio desarrollada en **C#** utilizando **Windows Forms (.NET Framework 4.8)**, diseñada para administrar contactos mediante una arquitectura multicapa y el uso de procedimientos almacenados en SQL Server.

El objetivo principal del proyecto fue implementar las cuatro operaciones fundamentales de un sistema de gestión de contactos:

- Insertar.
- Modificar.
- Eliminar.
- Buscar.

Además de los requisitos establecidos, se incorporaron funcionalidades adicionales para ofrecer una experiencia más completa y una interfaz con un aspecto más moderno y profesional.

---

## Tecnologías utilizadas

| Tecnología | Descripción |
|------|------|
| C# | Lenguaje principal de desarrollo |
| Windows Forms | Desarrollo de la interfaz gráfica |
| .NET Framework 4.8 | Plataforma utilizada |
| SQL Server | Sistema de gestión de bases de datos |
| ADO.NET | Acceso a datos |
| Git | Control de versiones |
| GitHub | Almacenamiento del repositorio |

---

## Arquitectura utilizada

El proyecto se desarrolló utilizando una arquitectura multicapa con el propósito de separar las responsabilidades del sistema y facilitar su mantenimiento.

```text
Presentación
      │
      ▼
Controladores
      │
      ▼
Lógica de negocio
      │
      ▼
Acceso a datos
      │
      ▼
Base de datos
```

---

## Estructura del proyecto

```text
AgendaElectronica2
│
├── AgendaElectronica2.Presentacion
├── AgendaElectronica2.Controladores
├── AgendaElectronica2.LogicaNegocio
├── AgendaElectronica2.AccesoDatos
├── AgendaElectronica2.Entidades
└── BaseDatos
```

---

## Descripción de las capas

### Capa de presentación

Se encarga de la interacción con el usuario y de la visualización de la información.

Contiene:

- Formularios.
- Controles personalizados.
- Paneles.
- Menús.
- Tarjetas de información.

---

### Capa de controladores

Actúa como intermediaria entre la interfaz gráfica y la lógica de negocio.

---

### Capa de lógica de negocio

Implementa las reglas del negocio y las validaciones del sistema.

---

### Capa de acceso a datos

Gestiona la comunicación con la base de datos mediante ADO.NET y procedimientos almacenados.

Contiene:

- Repositorios.
- Mapeadores.
- Proveedor de conexión.

---

### Capa de entidades

Contiene las entidades y los objetos de transferencia de datos (DTO).

---

## Entidades principales

- Contacto.
- Categoria.
- TelefonoContacto.
- CorreoContacto.
- NotaContacto.
- ContactoCategoria.

---

## Funcionalidades implementadas

### Gestión de contactos

- Crear contactos.
- Modificar contactos.
- Eliminar contactos.
- Buscar contactos.

---

### Gestión de favoritos

- Marcar contactos como favoritos.
- Eliminar contactos de la lista de favoritos.

---

### Gestión de categorías

- Crear categorías.
- Modificar categorías.
- Eliminar categorías.
- Asignar categorías a los contactos.

---

### Dashboard

- Cantidad total de contactos.
- Cantidad de favoritos.
- Cantidad de categorías.
- Próximos cumpleaños.
- Actividad reciente.
- Búsqueda rápida.

---

## Base de datos

Nombre de la base de datos:

```text
AgendaElectronica2DB
```

Tablas principales:

```text
Contacto
Categoria
TelefonoContacto
CorreoContacto
NotaContacto
ContactoCategoria
```

---

## Procedimientos almacenados

Todas las operaciones del sistema se ejecutan mediante procedimientos almacenados.

Algunos ejemplos son:

```sql
sp_Contacto_Insertar
sp_Contacto_Actualizar
sp_Contacto_Eliminar
sp_Contacto_Listar
sp_Contacto_ObtenerDetalle
sp_Contacto_ListarActividadReciente

sp_Categoria_Insertar
sp_Categoria_Actualizar
sp_Categoria_Eliminar

sp_TelefonoContacto_Insertar
sp_CorreoContacto_Insertar
sp_NotaContacto_Insertar
```

---

# Capturas de pantalla

## Pantalla principal

<img src="imagenes/dashboard.png" alt="Panel principal" width="800">

---

## Gestión de contactos

<img src="imagenes/contactos.png" alt="Gestión de contactos" width="800">

---

## Gestión de favoritos

<img src="imagenes/favoritos.png" alt="Gestión de favoritos" width="800">

---

## Gestión de categorías

<img src="imagenes/categorias.png" alt="Gestión de categorías" width="800">

---

## Formulario de contacto

<img src="imagenes/formulario-contacto.png" alt="Formulario de contacto" width="650">

---

## Formulario de categorías

<img src="imagenes/formulario-categoria.png" alt="Formulario de categorías" width="650">

---

## Cómo ejecutar el proyecto

### Requisitos

- Windows 10 u 11.
- Visual Studio 2026.
- .NET Framework 4.8.
- SQL Server.

---

### Pasos

1. Clonar el repositorio.

```bash
git clone https://github.com/ilfamilia/AgendaElectronica2
```

2. Restaurar la base de datos.

3. Ejecutar los scripts SQL incluidos en la carpeta:

```text
BaseDatos
```

4. Configurar la cadena de conexión.

5. Compilar la solución.

6. Ejecutar el proyecto.

---

## Características destacadas

- Arquitectura multicapa.
- Uso del patrón repositorio.
- Inyección de dependencias.
- DTO.
- Procedimientos almacenados.
- Interfaz moderna y adaptable.
- Controles personalizados.
- Barra de título personalizada.

---

## Autor

**Israel Liranzo**

Proyecto desarrollado para la asignatura **Programación II**.