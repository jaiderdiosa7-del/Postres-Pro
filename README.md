# Postres Pro

Aplicación de escritorio desarrollada en C# para gestionar los clientes y pedidos de un negocio de postres. El proyecto utiliza Windows Forms, SQLite y Entity Framework Core.

## 1. Integrantes

- **Jaider Diosa:** desarrollo del módulo de Clientes.
- **Julián Gómez:** desarrollo del módulo de Pedidos.
- **Trabajo compartido:** integración de los módulos, configuración de la base de datos, pruebas y documentación.

## 2. Tecnologías utilizadas

- C#
- .NET 10
- Windows Forms
- Entity Framework Core 10
- SQLite
- Visual Studio
- LINQ

## 3. Funcionalidades

### Módulo de Clientes

Permite administrar la información de los clientes del negocio.

- Registrar clientes.
- Consultar y buscar clientes.
- Modificar información de los clientes.
- Eliminar clientes con confirmación.
- Gestionar el estado del cliente: Activo o Inactivo.
- Validar los datos antes de guardar o modificar.

### Módulo de Pedidos

Permite gestionar los pedidos relacionados con los clientes registrados.

- Registrar pedidos seleccionando un cliente mediante un ComboBox.
- Ingresar el nombre y la descripción del postre.
- Registrar cantidad, precio unitario y fecha.
- Calcular automáticamente el total del pedido.
- Consultar los pedidos registrados.
- Modificar y eliminar pedidos.
- Manejar los estados: Pendiente, En preparación y Entregado.
- Validar los datos antes de guardar o actualizar.

### Reportes mediante LINQ

La aplicación cuenta con los siguientes reportes en el módulo de Pedidos:

- Total de pedidos registrados.
- Cantidad de pedidos pendientes.
- Cantidad de pedidos en preparación.
- Cantidad de pedidos entregados.
- Total de ventas correspondientes a pedidos entregados.

## 4. Estructura del proyecto

La solución está organizada en cuatro proyectos:

- **PostresPro.Modelos:** contiene las clases Cliente y Pedido.
- **PostresPro.Datos:** contiene la configuración de Entity Framework Core y los repositorios para acceder a la base de datos.
- **PostresPro.Servicios:** contiene la lógica del sistema, las validaciones y las operaciones de clientes y pedidos.
- **PostresPro.Escritorio:** contiene los formularios de Windows Forms y la interfaz gráfica.

## 5. Formularios implementados

- **FormClientes:** permite registrar, consultar, buscar, modificar y eliminar clientes.
- **FormPedidos:** permite registrar, consultar, modificar y eliminar pedidos, además de visualizar los reportes.

Actualmente, la aplicación inicia directamente en el formulario de Gestión de Pedidos.

## 6. Base de datos

El proyecto utiliza SQLite con Entity Framework Core y contiene dos tablas relacionadas.

### Tabla Clientes

| Campo | Descripción |
|---|---|
| Id | Identificador del cliente. |
| Nombre | Nombre del cliente. |
| Telefono | Número de teléfono. |
| Correo | Correo electrónico. |
| Activo | Indica si el cliente está activo o inactivo. |

### Tabla Pedidos

| Campo | Descripción |
|---|---|
| Id | Identificador del pedido. |
| ClienteId | Identificador del cliente asociado. |
| NombrePostre | Nombre del postre solicitado. |
| Descripcion | Descripción del pedido. |
| Cantidad | Cantidad solicitada. |
| PrecioUnitario | Precio de cada unidad. |
| Fecha | Fecha del pedido. |
| Estado | Estado actual del pedido. |
| Total | Valor total del pedido. |

### Relación entre las tablas

La relación entre Clientes y Pedidos es de uno a muchos (1:N).

Un cliente puede tener varios pedidos, pero cada pedido pertenece a un solo cliente. Esta relación se establece mediante el campo `ClienteId` de la tabla Pedidos, que referencia el campo `Id` de la tabla Clientes.

## 7. Cómo ejecutar el proyecto

1. Descargar o clonar el repositorio de GitHub.
2. Abrir el archivo `PostresPro.slnx` con Visual Studio.
3. Esperar a que se restauren los paquetes NuGet.
4. Seleccionar `PostresPro.Escritorio` como proyecto de inicio.
5. Ejecutar la aplicación con F5.

La base de datos SQLite se encuentra en el proyecto de Escritorio con el nombre `postrespro.db`. Al iniciar la aplicación se verifica y prepara la estructura de la base de datos.

## 8. Pruebas realizadas

Durante el desarrollo se realizaron pruebas en los módulos de Clientes y Pedidos para comprobar:

- Registro, consulta, modificación y eliminación de registros.
- Validación de campos obligatorios y datos incorrectos.
- Selección de clientes activos para registrar pedidos.
- Cálculo automático del total.
- Actualización de los estados de los pedidos.
- Confirmación antes de eliminar registros.
- Persistencia de la información en SQLite.
- Compilación de la solución en configuraciones Debug y Release.

## 9. Captura de la aplicación

<img width="632" height="360" alt="Captura de pantalla 2026-11-28 190258" src="https://github.com/user-attachments/assets/77fd770e-948a-482a-9593-0745655a9316" />


## 10. Repositorio

[Postres Pro en GitHub](https://github.com/jaiderdiosa7-del/Postres-Pro)
