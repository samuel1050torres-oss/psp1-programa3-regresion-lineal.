# Estándar de codificación y conteo LOC

## Codificación

- Utilizar PascalCase para clases, métodos y propiedades.
- Utilizar camelCase para variables locales y parámetros.
- Emplear nombres descriptivos.
- Separar las responsabilidades mediante arquitectura en capas.
- Utilizar double para los cálculos estadísticos.
- Utilizar CultureInfo.InvariantCulture para interpretar números.
- Evitar el redondeo durante los cálculos intermedios.
- Redondear únicamente al presentar los resultados.
- Validar valores numéricos, cantidad de datos y denominadores.
- Controlar las excepciones mediante mensajes comprensibles.

## Conteo LOC

Se utilizará el mismo estándar de líneas físicas de código establecido en el Programa 2.

Se excluyen líneas vacías, comentarios, llaves aisladas, archivos generados automáticamente y clases de pruebas.

Se incluyen declaraciones, instrucciones, propiedades, métodos, constructores, using y namespace.

## Reutilización

Se identificará el código base de la lista enlazada del Programa 1 y se documentarán las líneas añadidas, modificadas, eliminadas y reusadas.