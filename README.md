# Postres Pro

Aplicación de escritorio desarrollada en C# para gestionar los clientes y pedidos de un negocio de postres. Utiliza Windows Forms, SQLite y Entity Framework Core.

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
- LINQ
- Visual Studio

## 3. Funcionalidades

### Módulo de Clientes
- Registrar clientes.
- Consultar y buscar clientes.
- Modificar información.
- Eliminar clientes con confirmación.
- Activar e inactivar clientes.
- Validar los datos ingresados.

### Módulo de Pedidos
- Registrar pedidos seleccionando un cliente activo.
- Ingresar nombre del postre, descripción, cantidad y precio.
- Calcular automáticamente el total del pedido.
- Consultar, modificar y eliminar pedidos.
- Cambiar el estado del pedido:
  - Pendiente.
  - En preparación.
  - Entregado.
- Validar la información ingresada.

## 4. Reportes con LINQ

La aplicación cuenta con reportes implementados mediante LINQ en el módulo de Pedidos:

- Total de pedidos registrados.
- Cantidad de pedidos pendientes.
- Cantidad de pedidos en preparación.
- Cantidad de pedidos entregados.
- Total de ventas correspondientes a pedidos entregados.

## 5. Estructura del proyecto

La solución está organizada en cuatro proyectos:

- **PostresPro.Modelos:** contiene las clases y entidades del sistema.
- **PostresPro.Datos:** administra la conexión y las operaciones con la base de datos.
- **PostresPro.Servicios:** contiene la lógica del negocio, validaciones y operaciones.
- **PostresPro.Escritorio:** contiene los formularios y la interfaz gráfica.

## 6. Formularios

- **Form1:** menú principal para acceder a los módulos de Clientes y Pedidos.
- **FormClientes:** permite gestionar la información de los clientes.
- **FormPedidos:** permite gestionar los pedidos y visualizar los reportes.

## 7. Base de datos

La aplicación utiliza SQLite y Entity Framework Core.

La base de datos se llama `postrespro.db` y contiene dos tablas relacionadas:

### Tabla Clientes

- Id
- Nombre
- Telefono
- Correo
- Activo

### Tabla Pedidos

- Id
- ClienteId
- NombrePostre
- Descripcion
- Cantidad
- PrecioUnitario
- Fecha
- Estado
- Total

**Relación:** un cliente puede tener varios pedidos. La tabla Pedidos utiliza `ClienteId` como clave foránea relacionada con la tabla Clientes.

## 8. Ejecución del proyecto

1. Descargar o clonar el repositorio.
2. Abrir el archivo `PostresPro.slnx` en Visual Studio.
3. Restaurar los paquetes NuGet si es necesario.
4. Seleccionar `PostresPro.Escritorio` como proyecto de inicio.
5. Ejecutar la aplicación con F5.

La aplicación prepara la estructura de la base de datos al iniciar y cuenta con datos de ejemplo para facilitar las pruebas.

## 9. Pruebas realizadas

Se realizaron pruebas de:

- Registro, consulta, modificación y eliminación de clientes.
- Registro, consulta, modificación y eliminación de pedidos.
- Validación de campos.
- Selección de clientes activos.
- Cálculo automático del total.
- Cambio de estados de los pedidos.
- Funcionamiento de los reportes LINQ.
- Persistencia de la información en SQLite.
- Navegación entre el menú principal y los módulos.
- Compilación en configuraciones Debug y Release.



## 9. Captura de la aplicación

<img width="632" height="360" alt="Captura de pantalla 2026-11-28 190258" src="https://github.com/user-attachments/assets/77fd770e-948a-482a-9593-0745655a9316" />


