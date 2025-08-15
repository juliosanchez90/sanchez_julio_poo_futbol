using System;
using System.Collections.Generic;
using System.Linq;

public class Liga
{
    public string Nombre { get; private set; }
    public int Temporada { get; private set; }
    private readonly List<Equipo> _equipos = new List<Equipo>();
    private readonly List<Partido> _partidos = new List<Partido>();

    public IReadOnlyList<Equipo> Equipos => _equipos;
    public IReadOnlyList<Partido> Partidos => _partidos;

    public Liga(string nombre, int temporada)
    {
        if (string.IsNullOrWhiteSpace(nombre)) throw new ArgumentException("Nombre inválido.");
        Nombre = nombre.Trim();
        Temporada = temporada;
    }

    public void AgregarEquipo(Equipo equipo)
    {
        if (equipo == null) throw new ArgumentNullException(nameof(equipo));
        if (_equipos.Any(e => e.Nombre.Equals(equipo.Nombre, StringComparison.OrdinalIgnoreCase)))
            throw new InvalidOperationException("El equipo ya está en la liga.");
        _equipos.Add(equipo);
    }

    public Partido ProgramarPartido(int id, Equipo local, Equipo visitante, DateTime fecha, string estadio)
    {
        if (local == null || visitante == null) throw new ArgumentNullException();
        if (local == visitante) throw new ArgumentException("Un equipo no puede jugar contra sí mismo.");
        var p = new Partido(id, local, visitante, fecha, estadio);
        _partidos.Add(p);
        return p;
    }

    //  se aplica cuando el partido ya está Finalizado
    public void RegistrarResultado(Partido partido)
    {
        if (partido == null) throw new ArgumentNullException(nameof(partido));
        if (partido.Estado != EstadoPartido.Finalizado)
            throw new InvalidOperationException("El partido debe estar finalizado para registrar resultado.");

        partido.EquipoLocal.RegistrarResultado(partido.GolesLocal, partido.GolesVisitante);
        partido.EquipoVisitante.RegistrarResultado(partido.GolesVisitante, partido.GolesLocal);
    }

    public void MostrarTablaPosiciones()
    {
        var tabla = _equipos
            .OrderByDescending(e => e.Puntos)
            .ThenByDescending(e => e.Diferencia)
            .ThenByDescending(e => e.GolesFavor)
            .ThenBy(e => e.Nombre)
            .ToList();
        Console.WriteLine("PJ:{PartidosJugados} W:{Victorias} D:{Empates} L:{Derrotas} GF:{GolesFavor} GC:{GolesContra} Pts:{Puntos};");
        Console.WriteLine("Pos | Equipo                 | PJ |  W |  D |  L | GF | GC | DG | Pts");
        Console.WriteLine("----+------------------------+----+----+----+----+----+----+----+----");
        int pos = 1;
        foreach (var e in tabla)
        {
            Console.WriteLine(
                $"{pos,3} | {e.Nombre,-22} | {e.PartidosJugados,2} | {e.Victorias,2} | {e.Empates,2} | {e.Derrotas,2} | {e.GolesFavor,2} | {e.GolesContra,2} | {e.Diferencia,2} | {e.Puntos,3}");
            pos++;
        }
    }
}
