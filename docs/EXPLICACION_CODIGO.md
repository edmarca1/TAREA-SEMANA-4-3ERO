# Explicación del código del SGTM

Guía para estudiar el programa antes de la defensa. Conviene leerla con el código abierto y en este orden, que es el mismo en que se construyó el sistema.

## 1. Arquitectura

El programa se divide en tres partes, y cada una tiene una sola responsabilidad:

| Carpeta | Responsabilidad | Archivos |
|---|---|---|
| `Modelos` | Representar los datos | `Paciente`, `Turno`, `Estadisticas` |
| `Servicios` | Aplicar las reglas y guardar los datos | `GestionTurnos`, `Validador` |
| `Interfaz` | Hablar con el usuario | `Menu`, `Pantalla` |

`GestionTurnos` nunca escribe en la consola y `Menu` nunca toca directamente el vector ni la matriz. Así, si la interfaz cambiara a ventanas, la lógica quedaría igual.

Recorrido de un registro:

1. `Menu` pide cada dato con `Pantalla.Pedir`.
2. `Validador` convierte el texto al tipo correcto y lo revisa.
3. `Menu` crea un `Turno` y un `Paciente`.
4. `GestionTurnos.Registrar` comprueba duplicados, guarda el paciente en el vector y marca la matriz.

## 2. `Turno` (struct)

Agrupa la especialidad, el día y la hora. El día y la hora se guardan como índices (`int`) porque son las coordenadas de la matriz: lunes a las 09:00 es `[0, 1]`.

**¿Por qué struct y no clase?** Es un dato pequeño, sin comportamiento y sin identidad propia: dos turnos con los mismos valores son el mismo turno. Se declara `readonly` porque los struct se copian al asignarlos. Si se pudieran modificar, sería fácil cambiar una copia creyendo que se cambia el original.

## 3. `Estadisticas` (struct)

Reúne los totales del reporte para que un método los devuelva todos juntos. En su constructor está la conversión explícita más fácil de explicar:

```csharp
PorcentajeOcupacion = (double)ocupados / (disponibles + ocupados) * 100;
```

Sin `(double)`, C# haría una división entre enteros y `3 / 40` daría `0`.

## 4. `Paciente` (clase)

- **Atributos privados** (`_cedula`, `_edad`...): nadie fuera de la clase los puede tocar.
- **Propiedades** con `get` público y `private set`: se leen desde fuera, pero solo la clase los asigna.
- **Constructor**: usa las propiedades, y cada `set` llama a `Validador`. Por eso no puede existir un objeto `Paciente` con una edad negativa o una cédula incorrecta.

## 5. `Validador` (clase estática)

Es estática porque no guarda datos: solo recibe un valor y responde. Todos sus métodos siguen el mismo acuerdo: devuelven el dato correcto o lanzan `ArgumentException`.

| Método | Qué hace |
|---|---|
| `ValidarCedula` | Revisa longitud, dígitos, provincia, tercer dígito y dígito verificador |
| `CalcularDigitoVerificador` | Aplica el algoritmo módulo 10 |
| `ConvertirDigito` | Convierte `char` en `int` |
| `ValidarNombres` | Exige letras y al menos dos palabras; quita espacios repetidos |
| `ConvertirEntero` | Convierte `string` en `int` con `try-catch` |
| `ValidarEdad` | Exige un valor entre 0 y 120 |
| `ConvertirDecimal` | Convierte `string` en `decimal`; acepta punto o coma |
| `ValidarValor` | Exige un valor mayor que 0 y de hasta 1000 |
| `ConvertirSiNo` | Convierte `S` o `N` en `bool` |
| `ValidarNoVacio` | Rechaza entradas vacías y quita espacios de los extremos |

### Ejemplo del módulo 10 con la cédula 1600000010

Se toman los nueve primeros dígitos. Los de las posiciones 0, 2, 4, 6 y 8 se duplican y, si el resultado pasa de 9, se resta 9.

| Posición | 0 | 1 | 2 | 3 | 4 | 5 | 6 | 7 | 8 |
|---|---|---|---|---|---|---|---|---|---|
| Dígito | 1 | 6 | 0 | 0 | 0 | 0 | 0 | 0 | 1 |
| Resultado | 2 | 6 | 0 | 0 | 0 | 0 | 0 | 0 | 2 |

La suma es 10. Como ya es múltiplo de 10, el verificador es 0, igual al último dígito de la cédula.

## 6. `GestionTurnos` (clase principal)

### Datos internos

```csharp
private readonly Paciente?[] _pacientes;     // vector de 40 posiciones
private int _cantidad;                       // cuántas están ocupadas
private readonly char[,] _disponibilidad;    // matriz de 5 x 8
```

Un vector no sabe cuántas posiciones se han usado, así que `_cantidad` lleva la cuenta. También indica la siguiente posición libre: con tres pacientes (posiciones 0, 1 y 2), `_cantidad` vale 3 y el próximo va en la posición 3.

El `?` de `Paciente?[]` indica que una posición puede estar vacía (`null`). El `!` de `_pacientes[i]!` le asegura al compilador que esa posición ya tiene un paciente. Es seguro porque los ciclos solo llegan hasta `_cantidad`.

### Métodos

| Método | Qué hace | Costo |
|---|---|---|
| Constructor | Crea el vector y llena la matriz con `'L'` | Recorre la matriz |
| `Registrar` | Comprueba todo y después guarda | O(n), por buscar la cédula |
| `EstaDisponible` | Lee una celda de la matriz | O(1) |
| `BuscarPorCedula` | Búsqueda lineal en el vector | O(n) |
| `BuscarPorTurno` | Busca quién ocupa un día y una hora | O(n) |
| `ObtenerPacientes` | Copia las posiciones ocupadas | O(n) |
| `FiltrarPorEspecialidad` | Cuenta las coincidencias y luego las copia | O(n) |
| `FiltrarPrioritarios` | Igual, para atención prioritaria | O(n) |
| `ObtenerDisponibilidad` | Devuelve una copia de la matriz | Recorre la matriz |
| `GenerarEstadisticas` | Recorre la matriz y el vector | Ambos recorridos |

O(1) significa que el tiempo no depende de la cantidad de datos. O(n) significa que crece en proporción al número de pacientes.

**¿Por qué se recorre dos veces al filtrar?** El tamaño de un vector se fija al crearlo. Primero hay que contar cuántos resultados habrá y después crear el vector de ese tamaño.

**¿Por qué se comprueba antes de guardar?** Si algo falla, `Registrar` se detiene sin haber cambiado nada. El vector y la matriz siempre coinciden.

**¿Por qué se devuelven copias (`Clone`)?** Un arreglo es un tipo por referencia. Si se entregara el original, otra clase podría modificarlo.

## 7. `Pantalla` (clase estática)

Contiene todo lo relacionado con mostrar y leer: `Encabezado`, `Subtitulo`, `Exito`, `Error`, `Aviso`, `Pausa`, `Pedir` y `Tabla`.

`Tabla` recibe un vector de títulos y una matriz `string[,]` de celdas. Primero busca el texto más largo de cada columna y después usa `PadRight` para completar con espacios y alinear.

`Pedir` lanza `OperationCanceledException` si el usuario escribe `cancelar`.

## 8. `Menu` (clase)

| Método | Qué hace |
|---|---|
| `Ejecutar` | Repite el menú con `do-while` y captura los errores de cada opción |
| `LeerOpcionPrincipal` | Muestra el menú y pide un número del 1 al 7 |
| `EjecutarOpcion` | Llama al método de cada opción con `switch` |
| `RegistrarPaciente` | Opción 1; usa `PedirTurno` para elegir un turno libre |
| `MostrarPacientes` | Opción 2 |
| `ConsultarPorCedula` | Opción 3 |
| `ConsultarPorEspecialidad` | Opción 4 |
| `ConsultarDisponibilidad` | Opción 5 |
| `MostrarReporte` | Opción 6 |
| `MostrarMatriz`, `MostrarTablaPacientes`, `MostrarFicha` | Dan formato a los resultados |
| `DescribirTurno`, `FormatearDinero`, `Recortar` | Convierten datos en texto para mostrarlos |
| `PedirCedula`, `PedirNombres`, `PedirValor`, `PedirSiNo`, `PedirEnteroEnRango`, `PedirEspecialidad`, `PedirOpcion` | Repiten la pregunta hasta recibir un dato válido |

Los métodos que piden datos comparten el mismo patrón:

```csharp
while (true)
{
    try
    {
        return Validador.ValidarCedula(Pantalla.Pedir("Cédula (10 dígitos)"));
    }
    catch (ArgumentException ex)
    {
        Pantalla.Error(ex.Message);
    }
}
```

Si el dato es correcto, `return` termina el ciclo. Si no, se muestra el error y se vuelve a preguntar.

`PedirOpcion` resta 1 a la respuesta porque el usuario cuenta desde 1 y los vectores desde 0.

## 9. `Program`

`Main` configura la consola para leer y mostrar tildes, crea `GestionTurnos`, se lo entrega a `Menu` e inicia el programa. Su `try-catch` es la última barrera ante errores no previstos.

## 10. Preguntas posibles en la defensa

**¿Por qué no se usó `List`?** La guía pide vectores. Además, el máximo de pacientes se conoce de antemano: 5 días por 8 horarios son 40.

**¿Qué pasa si se llena el vector?** La propiedad `AgendaLlena` lo detecta y el programa avisa antes de pedir datos.

**¿Por qué la cédula es `string` y no `int`?** Puede empezar con 0, que un número perdería, y no se hacen cálculos con ella como cantidad.

**¿Por qué `decimal` para el dinero y `double` para el porcentaje?** `decimal` representa con exactitud valores como 0,10. En un porcentaje, la pequeña aproximación de `double` no importa.

**¿Qué limitaciones tiene el sistema?** Los datos se pierden al cerrar, cada paciente tiene un solo turno y la agenda cubre una sola semana con un turno por horario.

**¿Cómo se admitiría un turno por especialidad en el mismo horario?** Con una matriz de tres dimensiones: `char[especialidad, día, hora]`.
