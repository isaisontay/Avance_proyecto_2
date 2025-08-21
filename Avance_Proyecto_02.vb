Avance_Proyecto_02
INICIO

    // Declarar variables
    DEFINIR lista_notas COMO LISTA VACÍA
    DEFINIR nota COMO NUMÉRICO
    DEFINIR promedio COMO NUMÉRICO
    DEFINIR opcion COMO TEXTO

    
    REPETIR  // Ciclo para registrar múltiples notas
        IMPRIMIR "Ingrese una nota (0 a 100): "
        LEER nota

        
        SI nota ES NUMÉRICO Y nota >= 0 Y nota <= 100 ENTONCES // Validación: solo aceptar números válidos
            AGREGAR nota A lista_notas
            IMPRIMIR "Nota registrada correctamente."
        SINO
            IMPRIMIR "Error: la nota debe ser un número entre 0 y 100."
        FIN_SI

        
        IMPRIMIR "¿Desea ingresar otra nota? (S/N): " // Preguntar si desea continuar ingresando notas
        LEER opcion

    MIENTRAS opcion = "S" O opcion = "s"

    
    SI LONGITUD(lista_notas) > 0 ENTONCES // Verificar que existan notas registradas
        
        promedio ← SUMA(lista_notas) / LONGITUD(lista_notas) // Calcular promedio

        IMPRIMIR "El promedio de las notas es: ", promedio
    SINO
        IMPRIMIR "No se ingresaron notas válidas. No es posible calcular promedio."
    FIN_SI

FIN