# Boletín de Calificaciones

Aplicación de escritorio hecha en C# con Windows Forms. Calcula el promedio de cada asignatura de un estudiante, determina su situación académica y muestra un resumen general.

## ¿Qué hace?

- Registra el nombre del estudiante y su tanda (Matutina o Vespertina).
- Permite elegir una asignatura (Matemática, Lengua Española, Ciencias Naturales, Inglés e Informática) e ingresar las calificaciones de los 4 períodos.
- Indica si el estudiante cumple la asistencia mínima (80 %).
- Calcula el promedio de cada asignatura y su situación.
- Muestra un resumen con el promedio general, la cantidad de asignaturas aprobadas, en recuperación y reprobadas, y la situación general.

## Reglas de cálculo

- Promedio de la asignatura = suma de las 4 calificaciones ÷ 4.
- Promedio general = promedio de los promedios registrados.

- Situación general:
- *Aprobó todas las asignaturas*
- *Tiene asignaturas en recuperación* (alguna en recuperación y ninguna reprobada)
- *Tiene asignaturas reprobadas* (al menos una reprobada)

## Validaciones

La aplicación muestra un mensaje (`MessageBox`) cuando:

- El nombre está vacío.
- No se ha seleccionado la tanda o la asignatura.
- Una calificación no es un número o no está entre 0 y 100.
- Se intenta mostrar el resumen sin asignaturas registradas.


## Estructura del proyecto

- `Form1.cs`: lógica de la aplicación (eventos, validaciones y cálculos).
- `Form1.Designer.cs`: diseño de la interfaz (controles del formulario).
- `Program.cs`: punto de entrada de la aplicación.

## Captura de pantalla

<img width="827" height="559" alt="image" src="https://github.com/user-attachments/assets/386365cf-20ff-4665-bcba-27ef281e683e" />
