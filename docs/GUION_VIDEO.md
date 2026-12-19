# Guion del video de defensa

Duración aproximada: 9 minutos. Si la guía fija otro límite, acorte primero la sección 3.

**Antes de grabar**

- Abra la consola maximizada y Visual Studio con `GestionTurnos.cs`, `Turno.cs`, `Paciente.cs` y `Validador.cs`.
- Tenga a mano las cédulas de prueba: `1600000010`, `1700000027` y `1800000034`.
- Use el texto como guía y explíquelo con sus propias palabras.

## 1. Presentación (0:00 a 0:40)

**En pantalla:** portada del informe o menú principal.

> Buenos días. Mi nombre es [nombre completo], estudiante de la Universidad Estatal Amazónica. Presento el Sistema de Gestión de Turnos Médicos, SGTM, desarrollado en C# como aplicación de consola para la asignatura Estructura de Datos.

## 2. Problema que resuelve (0:40 a 1:20)

**En pantalla:** menú principal.

> Cuando una clínica anota los turnos a mano, puede asignar el mismo horario a dos personas o tardar en encontrar a un paciente. Este sistema registra los turnos de la semana, impide duplicados y muestra al instante qué horarios están libres.

## 3. Demostración (1:20 a 4:40)

**Opción 2, sin datos**

> Al inicio no hay pacientes y el sistema lo informa con un aviso.

**Opción 1, primer registro.** Escriba primero `1600000011` y luego `1600000010`. Nombre: Ana María Núñez Peña, 34 años, Medicina General, lunes a las 09:00, valor 25.50, prioritaria: S.

> La primera cédula se rechaza porque su dígito verificador no coincide. Con la correcta puedo continuar. Antes de guardar, el sistema muestra un resumen y pide confirmación.

**Opción 1, segundo registro.** Cédula `1700000027`, Luis Alberto Cando Vargas, 71 años, Cardiología. Elija primero lunes a las 09:00 y después miércoles a las 14:00. Valor 40, prioritaria: S.

> Ese turno ya está ocupado, así que el sistema me pide elegir otro.

**Opción 2**

> Aquí están todos los pacientes en una tabla, con sus ocho datos.

**Opción 3.** Cédula `1700000027`.

> La consulta por cédula muestra la ficha completa.

**Opción 4.** Medicina General.

> Aquí se listan solo los turnos de la especialidad elegida.

**Opción 5.** Consulte miércoles a las 14:00.

> La tabla muestra los cinco días y los ocho horarios. L significa libre y X, ocupado. También puedo consultar un turno concreto y ver quién lo tiene.

**Opción 6**

> El reporte presenta el total de pacientes, los turnos disponibles y ocupados, las consultas por especialidad, los pacientes prioritarios y la disponibilidad. Con dos pacientes hay 38 turnos libres de 40.

## 4. Vectores, matrices y estructuras (4:40 a 6:10)

**En pantalla:** los atributos de `GestionTurnos.cs`.

> Un vector guarda elementos del mismo tipo en posiciones numeradas. Aquí almacena hasta 40 pacientes, porque hay 5 días por 8 horarios. La variable _cantidad indica cuántas posiciones están en uso.
>
> La matriz tiene dos dimensiones: las filas son los días y las columnas, los horarios. Para saber si un turno está libre leo directamente su celda, sin recorrer nada.

**En pantalla:** `Turno.cs`.

> El struct Turno agrupa la especialidad, el día y la hora. Usé un struct porque es un dato pequeño que no cambia después de crearse.

## 5. Programación orientada a objetos (6:10 a 7:00)

**En pantalla:** `Paciente.cs`.

> La clase Paciente tiene atributos privados. Desde fuera solo se leen con propiedades, y al asignarlos siempre se validan. A esto se le llama encapsulamiento.
>
> GestionTurnos contiene la lógica, Validador las reglas y Menu la comunicación con el usuario. Cada clase tiene una sola responsabilidad.

## 6. Validaciones y manejo de errores (7:00 a 7:50)

**En pantalla:** `ConvertirEntero` en `Validador.cs`; después, el programa en la opción 1.

> El usuario siempre escribe texto, así que debo convertirlo. Para la edad uso int.Parse dentro de un try. Si escribe letras, se captura FormatException y se muestra un mensaje claro en lugar de cerrarse el programa.

**Demostración:** con la cédula `1800000034`, escriba la edad como `abc` y luego `-5`. Termine con `cancelar`.

## 7. Ventajas y desventajas (7:50 a 8:30)

**En pantalla:** la tabla comparativa del informe.

> El vector y la matriz permiten acceder a una posición de inmediato y son fáciles de recorrer. Su desventaja es el tamaño fijo, y buscar una cédula obliga a revisar el vector en orden. El struct agrupa datos con sencillez, pero se copia al asignarse, por lo que conviene que sea pequeño.

## 8. Conclusiones (8:30 a 9:00)

> La estructura debe elegirse según el problema: el vector para una lista con un máximo conocido, la matriz para cruzar días y horarios, y el struct para agrupar datos. Como mejora, el sistema podría guardar la información en un archivo, porque ahora se pierde al cerrar. Gracias por su atención.
