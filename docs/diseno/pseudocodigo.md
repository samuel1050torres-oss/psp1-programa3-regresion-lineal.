INICIO

    Mostrar encabezado
    Solicitar ruta del archivo
    Solicitar valor Xk

    Validar ruta y valor Xk

    Crear lista enlazada

    PARA CADA línea del archivo
        SI la línea no está vacía
            Separar los valores X e Y
            Validar valores numéricos
            Agregar par a la lista
        FIN SI
    FIN PARA

    n = cantidad de pares

    SI n es menor que 2
        Mostrar error
        Finalizar
    FIN SI

    Calcular promedio X
    Calcular promedio Y

    sumaXX = 0
    sumaYY = 0
    sumaXY = 0

    PARA CADA par de la lista
        dx = X - promedioX
        dy = Y - promedioY

        sumaXX = sumaXX + dx * dx
        sumaYY = sumaYY + dy * dy
        sumaXY = sumaXY + dx * dy
    FIN PARA

    SI sumaXX o sumaYY es cero
        Mostrar error
        Finalizar
    FIN SI

    beta1 = sumaXY / sumaXX
    beta0 = promedioY - beta1 * promedioX

    r = sumaXY / raiz(sumaXX * sumaYY)
    r2 = r * r

    Yk = beta0 + beta1 * Xk

    Mostrar n, beta0, beta1, r, r2, Xk, Yk

FIN