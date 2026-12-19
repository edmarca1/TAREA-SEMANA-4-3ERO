# Sistema de Gestión de Turnos Médicos (SGTM)

Aplicación de consola en C# para registrar y consultar los turnos semanales de los pacientes de una clínica. Es un proyecto de la asignatura Estructura de Datos de la Universidad Estatal Amazónica y utiliza vectores, matrices, registros (`struct`) y programación orientada a objetos.

## Funcionalidades

1. Registrar pacientes y sus turnos.
2. Visualizar todos los pacientes registrados.
3. Consultar pacientes por número de cédula.
4. Consultar turnos por especialidad.
5. Consultar la disponibilidad por día y horario.
6. Mostrar el reporte estadístico.
7. Salir del sistema.

## Requisitos

- [SDK de .NET 9](https://dotnet.microsoft.com/download) o posterior.
- Visual Studio 2022 (17.12 o posterior) con la carga de trabajo *Desarrollo de escritorio de .NET*. Es opcional si se ejecuta desde la terminal.

## Instalación y ejecución

Clone el repositorio y entre en su carpeta:

```bash
git clone <URL-del-repositorio>
cd <carpeta-del-repositorio>
```

**Desde Visual Studio:** abra `SGTM.sln` y presione `Ctrl + F5`.

**Desde la terminal:**

```bash
dotnet run --project src/SGTM
```

## Estructura del proyecto

```text
SGTM.sln                      Solución de Visual Studio
README.md
docs/
  Informe_SGTM.docx           Informe académico
  EXPLICACION_CODIGO.md       Explicación de cada clase y método
  GUION_VIDEO.md              Guion del video de defensa
src/SGTM/
  SGTM.csproj
  Program.cs                  Punto de entrada
  Modelos/
    Paciente.cs               Clase con atributos encapsulados
    Turno.cs                  Struct: especialidad, día y hora
    Estadisticas.cs           Struct: resultados del reporte
  Servicios/
    GestionTurnos.cs          Vector de pacientes y matriz de turnos
    Validador.cs              Validaciones y conversiones de tipos
  Interfaz/
    Menu.cs                   Opciones del menú
    Pantalla.cs               Mensajes, lectura de datos y tablas
```

## Reglas del sistema

- La agenda cubre de lunes a viernes en ocho horarios: 40 turnos por semana.
- Cada día y horario admite un solo paciente en toda la clínica, sin importar la especialidad.
- Cada cédula puede tener un solo turno registrado.
- La cédula debe superar la comprobación ecuatoriana: provincia, tercer dígito y dígito verificador.
- La edad va de 0 a 120 años. El valor de la consulta es mayor que 0 y de hasta 1000 dólares.
- Los datos se guardan en memoria y se pierden al cerrar el programa.

## Ejemplos de funcionamiento

Estas cédulas se generaron con el algoritmo del dígito verificador para hacer pruebas: `1600000010`, `1700000027`, `1800000034`, `0900000043`, `0100000058` y `2100000062`.

Validación de la cédula:

```text
Cédula (10 dígitos): 1600000011
[ERROR] La cédula no es válida: el dígito verificador no coincide.
Cédula (10 dígitos): 1600000010
Nombres completos: Ana María Núñez Peña
```

Intento de ocupar un turno ya asignado:

```text
[ERROR] El turno del Lunes a las 09:00 ya está ocupado. Elija otro.
```

Disponibilidad con tres pacientes registrados:

```text
+-----------+-------+-------+-------+-------+-------+-------+-------+-------+
| Día       | 08:00 | 09:00 | 10:00 | 11:00 | 14:00 | 15:00 | 16:00 | 17:00 |
+-----------+-------+-------+-------+-------+-------+-------+-------+-------+
| Lunes     |   L   |   X   |   L   |   L   |   L   |   L   |   L   |   L   |
| Martes    |   L   |   L   |   L   |   L   |   L   |   L   |   L   |   L   |
| Miércoles |   L   |   L   |   L   |   L   |   X   |   L   |   L   |   L   |
| Jueves    |   L   |   L   |   L   |   L   |   L   |   L   |   L   |   L   |
| Viernes   |   X   |   L   |   L   |   L   |   L   |   L   |   L   |   L   |
+-----------+-------+-------+-------+-------+-------+-------+-------+-------+
L = libre    X = ocupado
```

Resumen del reporte estadístico:

```text
+------------------------------------+-----------+
| Indicador                          | Resultado |
+------------------------------------+-----------+
| Total de pacientes registrados     | 3         |
| Turnos disponibles                 | 37        |
| Turnos ocupados                    | 3         |
| Pacientes con atención prioritaria | 2         |
| Ocupación de la agenda             | 7.5 %     |
+------------------------------------+-----------+
```
