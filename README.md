# ArrayList con mezcla de tipos (C#)

## Descripción

Este programa utiliza un `ArrayList` para almacenar distintos tipos de datos (texto, número entero, decimal y booleano). Luego recorre la colección y muestra cada valor junto con su tipo de dato.

## Temas utilizados

* `ArrayList`
* Ciclo `foreach`
* Método `GetType()`
* Colecciones no genéricas

## ¿Cómo funciona?

1. Se crea un `ArrayList`.
2. Se agregan diferentes tipos de datos:

   * Nombre (`string`)
   * Edad (`int`)
   * Estatura (`double`)
   * Estado (`bool`)
3. Se recorre la colección con `foreach`.
4. Se imprime cada valor junto con su tipo usando `GetType()`.

## Ejemplo de ejecución

```id="7l2nxa"
Valor: Juan | Tipo: System.String
Valor: 20 | Tipo: System.Int32
Valor: 1.75 | Tipo: System.Double
Valor: True | Tipo: System.Boolean
```

## Notas

* `ArrayList` permite almacenar diferentes tipos de datos.
* `GetType()` devuelve el tipo exacto del objeto.
* En proyectos modernos se recomienda usar colecciones genéricas (`List<T>`), pero este ejercicio muestra cómo funcionan las no genéricas.

---

## Autor
Felipe corredor silva