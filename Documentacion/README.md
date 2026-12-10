### \# ProyectoP5 – Sistema de Gestión de Ventas

### 

### \## 1. Descripción del proyecto



.Esta solución es un sistema de escritorio desarrollado en C# que permite gestionar diferentes operaciones relacionadas con la administración de usuarios, productos, inventario y ventas.



.La aplicación utiliza Windows Forms para proporcionar una interfaz gráfica, MySQL para almacenar la información y

una arquitectura organizada por capas para separar las responsabilidades de presentación, lógica de negocio y acceso a datos.



.Este proyecto tiene un propósito académico y busca aplicar conocimientos de programación orientada a objetos,

desarrollo de aplicaciones de escritorio, bases de datos relacionales, separación de responsabilidades y pruebas de software.



### \## 2. Objetivos

### 

#### \### Objetivo general



.Desarrollar un sistema de gestión de ventas que facilite la administración de

productos, usuarios, clientes y operaciones comerciales mediante una aplicación de escritorio conectada a una base de datos MySQL.



#### \### Objetivos específicos



\- Utilizar un sistema de inicio de sesión para el acceso al sistema.

\- Facilitar el registro, consulta, modificación y eliminación de la información de gestión de ventas.

\- Registrar la información de los usuarios del sistema.

\- Registrar ventas asociadas a clientes y productos.

\- Mantener actualizada la información de ventas.

\- Consultar el historial de ventas y generar reportes.

\- Aplicar una arquitectura por capas que facilite el mantenimiento del código.

\- Incorporar pruebas unitarias para verificar reglas de negocio.



### \## 3. Funcionalidades principales



.El sistema utiliza un conjunto de formularios y componentes que muestran los siguientes módulos de navegación:



| Módulo | Descripción |

|---|---|

| Inicio de sesión | Permite validar las credenciales de acceso. |

| Menú principal | Proporciona acceso a las funcionalidades del sistema. |

| Gestión de usuarios | Permite administrar la información de los usuarios. |

| Gestión de productos | Permite registrar, consultar, modificar y eliminar productos. |

| Gestión de ventas | Permite seleccionar clientes, agregar productos y registrar ventas. |

| Historial de ventas | Permite consultar ventas registradas y sus detalles. |

| Reportes | Permite generar información resumida de las ventas. |



> Se recomienda validar cada funcionalidad de cada módulo ejecutando la aplicación.



### \## 4. Tecnologías utilizadas



| Lenguaje principal de programación: C# |

| Plataforma de desarrollo: .NET 8 |

| Interfaz gráfica: Windows Forms |

| Sistema de gestión de base de datos: MySQL |

| Implementación de pruebas unitarias: MSTest |

| Control de versiones y colaboración: Git y GitHub |



> Además, utiliza Visual Studio (versión 2026) como entorno de desarrollo de código.



### \## 5. Arquitectura del sistema



.El proyecto está organizado una arquitectura en capas para separar las responsabilidades de sus componentes y

facilitar el desarrollo y mantenimiento del código de la solución.



### \### Proyectos de la solución



\- \*\*ProyectoP5.Presentacion:\*\* este apartado contiene los formularios y componentes de la interfaz gráfica.

\- \*\*ProyectoP5.Negocio:\*\* este apartado contiene servicios y reglas de negocio del proyecto.

\- \*\*ProyectoP5.Datos:\*\* este apartado contiene las operaciones que comunican la solución con la base de datos.

\- \*\*ProyectoP5.Entidades:\*\* este apartado contiene las clases utilizadas para representar la información del sistema.

\- \*\*ProyectoP5.Pruebas:\*\* este apartado contiene las pruebas automatizadas del proyecto.



### \### Flujo general



&#x20;         USUARIO

&#x20;            |

&#x20;            v

&#x20;       PRESENTACIÓN

&#x20;       Windows Forms

&#x20;            |

&#x20;            v

&#x20;         NEGOCIO

&#x20;   Reglas y validaciones

&#x20;            |

&#x20;            v

&#x20;          DATOS

&#x20;      Acceso a MySQL

&#x20;            |

&#x20;            v

&#x20;       BASE DE DATOS

&#x20;          MySQL



&#x20;  > ENTIDADES: clases compartidas utilizadas por las diferentes capas.



.Esta estructura permite mantener separada la interfaz gráfica de las reglas de negocio y las operaciones de acceso a la base de datos.



### \## 6. Base de datos



.El proyecto utiliza una base de datos de MySQL llamado: `sistema\\\\\\\_ventas`.

Además incluye un script SQL para crear la base de datos y sus tablas.



#### \### Tablas identificadas



| Tabla | Descripción |

|---|---|

| `usuarios` | Tabla de la información de los usuarios. |

| `clientes` | Tabla los datos de los clientes. |

| `ventas` | Tabla que registra las ventas realizadas. |

| `detalle\\\\\\\\\\\\\\\_venta` | Tabla que almacena los productos y cantidades asociados a cada venta. |

| `productos` | Tabla de la información general de los productos. |

| `producto\\\\\\\\\\\\\\\_accesorio` | Tabla que almacena características específicas de accesorios. |

| `producto\\\\\\\\\\\\\\\_audio` | Tabla que almacena características específicas de productos de audio. |

| `producto\\\\\\\\\\\\\\\_cable` | Tabla que almacena características específicas de cables. |



> Las tablas especializadas permiten almacenar atributos particulares según la categoría del producto.



### \## 7. Requisitos para ejecutar el proyecto



.Antes de ejecutar la aplicación, se recomienda contar con:



\- Windows compatible con aplicaciones .NET 8.

\- Visual Studio con soporte para desarrollo de escritorio con .NET.

\- .NET 8 SDK.

\- MySQL Server.

\- Un administrador de bases de datos.



### \## 8. Instalación y configuración



#### \### 8.1. Obtener el proyecto



.Se necesita ejecutar el siguiente comando para clonar el repositorio:



```bash

git clone https://github.com/Andersonchv/ProyectoP5.git

```



.Además, se necesita ejecutar el siguiente comando para ingresar al directorio del proyecto:



```bash

cd ProyectoP5

```



#### \### 8.2. Configurar la base de datos



1\. Iniciar el servidor MySQL.

2\. Abrir el administrador de bases de datos.

3\. Localizar el archivo `BaseDatos/sistema\\\\\\\\\\\\\\\_ventas.sql`.

4\. Ejecutar el script para crear la base de datos y sus tablas.

5\. Verificar que la base de datos `sistema\\\\\\\\\\\\\\\_ventas` se haya creado correctamente.



> El script contiene datos de ejemplo. Antes de utilizarlo en un entorno real, se deben revisar y sustituir los datos de demostración.



#### \### 8.3. Configurar la conexión



.La aplicación necesita una conexión válida con el servidor MySQL.

El módulo de ventas utiliza la clase `ConexionBD.cs` para la conexión con la base de datos:



```text

MySqlConnection conectar

```



> Esta variable debe contener la cadena de conexión correspondiente al servidor y a la base de datos.

Las credenciales deben configurarse de forma segura y no deben publicarse directamente en el repositorio.



> Además, se debe verificar también la configuración de conexión de los demás módulos antes de ejecutar el sistema completo.



#### \### 8.4. Abrir la solución



.Para iniciar la solución, La aplicación se ejecuta desde el proyecto de presentación.

Se debe abrir el siguiente archivo:



```text

ProyectoP5.sln

```



> Además, desde Visual Studio, se debe restaurar los paquetes NuGet y compilar la solución.



### \## 9. Pruebas



.El proyecto incluye un módulo de pruebas denominado `ProyectoP5.Pruebas`, que utiliza MSTest.

Entre los escenarios contemplados en las pruebas del servicio de ventas se encuentran:



\- Cálculo del total de una venta.

\- Cálculo de ventas con varios productos.

\- Validación de ventas sin cliente.

\- Validación de ventas sin productos.

\- Validación de cantidades no válidas.

\- Validación de precios negativos.

\- Validación de identificadores de productos.

\- Registro de ventas válidas.



> Para ejecutar las pruebas desde Visual Studio, se debe utilizar el Explorador de pruebas y seleccionar la opción para ejecutar todas las pruebas.



> También se recomienda realizar pruebas de integración con MySQL para verificar las operaciones que dependen de la base de datos.



### \## 11. Control de versiones y colaboración



.El proyecto utiliza Git y GitHub para administrar el código fuente y facilitar el trabajo colaborativo.

El URL del Repositorio es el siguiente:



\- \[ProyectoP5 en GitHub]

&#x20; (https://github.com/Andersonchv/ProyectoP5)



> Se recomienda trabajar mediante ramas independientes y

utilizar una rama de integración para combinar cambios,

resolver conflictos y validar el funcionamiento antes de incorporarlos a la rama principal.



### \## 12. Seguridad y buenas prácticas



\- No almacenar contraseñas de bases de datos directamente en el código fuente.

\- No publicar credenciales ni información sensible.

\- Validar los datos antes de realizar operaciones.

\- Mantener separadas las responsabilidades de cada capa.

\- Utilizar consultas parametrizadas para las operaciones con MySQL.

\- Revisar los cambios antes de integrarlos en la rama principal.

\- Mantener actualizadas las dependencias del proyecto.



### \## 13. Autoría



\*\*Proyecto:\*\* ProyectoP5 – Sistema de Gestión de Ventas

\*\*Tipo:\*\* Proyecto académico

\*\*Lenguaje:\*\* Español

\*\*Plataforma:\*\* Aplicación de escritorio Windows

\*\*Versión del framework:\*\* .NET 8

\*\*Desarrolladores:\*\* Anderson Chinchilla, Carlos Camacho \& Emerson Bolaños
\*\*Colaboradores:\*\* Jonathan Aburto

