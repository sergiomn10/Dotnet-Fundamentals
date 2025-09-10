<p align="center">
  <a href="https://dotnet.microsoft.com/es-es/" target="blank"><img src="Microsoft_.NET_logo.png" width="120" alt="TypeScript Logo" /></a>
</p>


# C# Bases

Proyecto de ejemplos y fundamentos de C# (.NET 9), organizado por temas y buenas prácticas.

## Estructura del Proyecto

- **CsBases.sln**  
  Archivo de solución de Visual Studio. Permite abrir y gestionar el proyecto fácilmente desde el IDE.

- **CsBases.csproj**  
  Archivo de configuración del proyecto. Define el framework, opciones de compilación y dependencias.

- **Program.cs**  
  Punto de entrada principal. Aquí se ejecutan los ejemplos y pruebas de las distintas funcionalidades implementadas en las carpetas de `Fundamentals`.

- **Fundamentals/**  
  Carpeta principal con subcarpetas temáticas, cada una abordando un concepto clave de C#:

  - **02-Tipos-Basicos/**  
    Ejemplos de declaración y uso de tipos básicos (`int`, `string`, `decimal`, etc.) en C#.

  - **04-Herencia/**  
    Implementación de herencia y polimorfismo. Incluye:
    - [`IProduct`](Fundamentals/04-Herencia/IProduct.cs): Interfaz base para productos.
    - [`Product`](Fundamentals/04-Herencia/Product.cs): Clase base y derivada (`ServiceProduct`) mostrando herencia y métodos virtuales.

  - **05-Patron-Adaptador/**  
    Ejemplo del patrón adaptador para transformar objetos:
    - [`ProductAdapter`](Fundamentals/05-Patron-Adaptador/ProductAdapter.cs): Convierte un `Product` en un `ProductDto`.
    - [`ProductDto`](Fundamentals/05-Patron-Adaptador/ProductDto.cs): DTO para transferencia de datos.

  - **06-Inyeccion-dependencias/**  
    Ejemplo de inyección de dependencias:
    - [`ILabelService`](Fundamentals/06-Inyeccion-dependencias/ILabelService.cs): Interfaz para generación de etiquetas.
    - [`LabelService`](Fundamentals/06-Inyeccion-dependencias/LabelService.cs): Implementación concreta.
    - [`ProductManager`](Fundamentals/06-Inyeccion-dependencias/ProductManager.cs): Usa la inyección para imprimir etiquetas.

  - **07-Metodos-Asincronos/**  
    Ejemplo de métodos asíncronos:
    - [`ProductRepository`](Fundamentals/07-Metodos-Asincronos/ProductRepository.cs): Simula la obtención de productos de forma asíncrona.

  - **08-Atributos/**  
    Ejemplo de atributos personalizados y reflexión:
    - [`UpperCaseAttribute`](Fundamentals/08-Atributos/UpperCaseAttribute.cs): Atributo para convertir propiedades string a mayúsculas.
    - `AttributeProcessor`: Procesa objetos y aplica el atributo.

- **bin/** y **obj/**  
  Carpetas generadas automáticamente por .NET para archivos compilados y temporales.

## Cómo ejecutar

1. Abre la solución en Visual Studio o VS Code.
2. Ejecuta el proyecto (`dotnet run` o F5).
3. Revisa y modifica el código en `Program.cs` para probar los distintos ejemplos.

---

Este proyecto es ideal para aprender y practicar los fundamentos de C# y .NET, con ejemplos claros