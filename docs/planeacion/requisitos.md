# Requisitos del Programa 3 – PSP1

## Objetivo

Desarrollar un programa que permita calcular los parámetros de regresión lineal y correlación de un conjunto de pares de números reales y obtener una predicción para un valor determinado de X.

## Requisitos funcionales

| ID | Requisito | Descripción | Criterio de aceptación |
|---|---|---|---|
| RF-01 | Lectura de datos | Leer pares de números reales desde un archivo de texto. | Se leen correctamente los 10 pares de cada archivo de prueba. |
| RF-02 | Lista enlazada | Adaptar la lista enlazada del Programa 1 para almacenar pares X e Y. | Los pares se almacenan conservando su orden y cantidad. |
| RF-03 | Calcular pendiente | Calcular el parámetro Beta 1 de la regresión lineal. | El resultado coincide con el valor de referencia con una tolerancia de 0,0001. |
| RF-04 | Calcular intercepto | Calcular el parámetro Beta 0. | El resultado coincide con el valor de referencia con una tolerancia de 0,01. |
| RF-05 | Calcular correlación | Calcular el coeficiente r de Pearson. | El resultado se encuentra entre -1 y 1 y coincide con la referencia con una tolerancia de 0,0001. |
| RF-06 | Calcular determinación | Calcular el coeficiente r². | El resultado coincide con la referencia con una tolerancia de 0,0001. |
| RF-07 | Realizar predicción | Calcular Yk utilizando un valor de Xk. | Para Xk = 386 se obtienen las predicciones del Assignment Kit con una tolerancia de 0,01. |
| RF-08 | Mostrar resultados | Presentar los parámetros calculados en consola. | Se muestran N, Beta 0, Beta 1, r, r², Xk e Yk. |
| RF-09 | Validar datos | Controlar archivos inexistentes, datos incorrectos y conjuntos insuficientes. | Se presenta un mensaje de error en español y se retorna el código de salida 1. |
| RF-10 | Validar operaciones | Evitar divisiones entre cero y correlaciones indefinidas. | Se rechazan conjuntos con varianza cero en X o Y mediante un mensaje de error. |

## Requisitos no funcionales

| ID | Requisito | Descripción | Criterio de aceptación |
|---|---|---|---|
| RNF-01 | Compatibilidad | Utilizar C# y .NET 9. | El proyecto compila en un entorno compatible con .NET 9. |
| RNF-02 | Precisión | Utilizar números de doble precisión. | Los resultados cumplen las tolerancias establecidas. |
| RNF-03 | Cultura numérica | Utilizar CultureInfo.InvariantCulture. | Los valores con punto decimal se interpretan correctamente. |
| RNF-04 | Mantenibilidad | Implementar una arquitectura en capas. | El código se organiza en dominio, infraestructura, presentación y aplicación. |
| RNF-05 | Usabilidad | Mostrar mensajes comprensibles. | Los mensajes de entrada, resultados y errores están en español. |
| RNF-06 | Calidad | Aplicar el estándar de codificación. | La compilación finaliza sin errores ni advertencias. |
| RNF-07 | Pruebas | Utilizar xUnit para verificar el funcionamiento. | Las pruebas automatizadas definidas se ejecutan satisfactoriamente. |
| RNF-08 | Control de versiones | Utilizar Git y GitHub. | Existe un commit correspondiente a cada fase del proceso. |
| RNF-09 | Validación oficial | Ejecutar los cuatro casos del Assignment Kit. | Se documentan los resultados esperados, obtenidos y sus diferencias. |