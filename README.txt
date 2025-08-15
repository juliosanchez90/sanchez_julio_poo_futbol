README — Sistema de Liga de Fútbol (C# / POO)
====================================================

Este proyecto implementa un sistema básico de liga de fútbol con las clases:
Persona, Jugador, Entrenador, Equipo, Partido y Liga, más un Program.cs de demostración.
I
--------------------------------------------------
1) Requisitos
--------------------------------------------------
- Windows, Linux o macOS
- .NET SDK 6.0 o superior (recomendado .NET 8.0)
  Verifica:  dotnet --version
- (Opcional) Visual Studio 2022 o VS Code + extensión C#

--------------------------------------------------
2) Estructura sugerida
--------------------------------------------------
/LigaFutbol/
  ├─ Persona.cs
  ├─ Jugador.cs
  ├─ Entrenador.cs
  ├─ Equipo.cs
  ├─ Partido.cs
  ├─ Liga.cs
  ├─ Program.cs
  └─ docs/
      ├─ clases.puml
      └─ secuencia_resultado.puml

* Si ya tienes un .csproj, coloca los .cs dentro de ese proyecto.

--------------------------------------------------
3) Cómo ejecutar (línea de comandos)
--------------------------------------------------
OPCIÓN A — Ya tienes un proyecto (.csproj):
  1) Abre la terminal en la carpeta del .csproj
  2) dotnet restore
  3) dotnet build
  4) dotnet run

--------------------------------------------------
4) ¿Qué hace el programa?
--------------------------------------------------
- Crea una Liga y dos Equipos
- Crea Jugadores y los agrega a sus equipos
- Programa un Partido, registra goles, finaliza y muestra el resultado
- Actualiza y muestra la Tabla de Posiciones (puntos, DG, GF/GC)

Salida esperada (ejemplo):
  Resultado final: FC Barcelona 1 - 1 Real Madrid
  Estadísticas individuales y tabla ordenada por Puntos, DG y GF

--------------------------------------------------
7) Créditos / Licencia
--------------------------------------------------
Uso académico. trabajo final de fundamentos de programacion orientada  objetos 
alumno julio cesar sanchez Saavedra matricula 130232
