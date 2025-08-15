using sanchez_saavedra_POO_Futbol;
using System;
using System.Collections.Generic;
using System.Linq;

public class Equipo
{
    private readonly List<Jugador> _jugadores = new List<Jugador>();

    public string Nombre { get; private set; }
    public string Ciudad { get; private set; }
    public DateTime Fundacion { get; private set; }

    // Estadísticas de tabla
    public int Puntos { get; private set; }
    public int PartidosJugados { get; private set; }
    public int Victorias { get; private set; }
    public int Empates { get; private set; }
    public int Derrotas { get; private set; }
    public int GolesFavor { get; private set; }
    public int GolesContra { get; private set; }
    public int Diferencia => GolesFavor - GolesContra;

    public IReadOnlyList<Jugador> Jugadores => _jugadores;

    public Equipo(string nombre, string ciudad)
    {
        if (string.IsNullOrWhiteSpace(nombre)) throw new ArgumentException("Nombre inválido.");
        if (string.IsNullOrWhiteSpace(ciudad)) throw new ArgumentException("Ciudad inválida.");
        Nombre = nombre.Trim();
        Ciudad = ciudad.Trim();
        Fundacion = DateTime.Now; // si no te piden, se puede setear luego con un setter o sobrecargar el ctor
    }

    public Equipo(string nombre, string ciudad, DateTime fundacion) : this(nombre, ciudad)
    {
        Fundacion = fundacion;
    }

    // Gestión de jugadores
    public void AgregarJugador(Jugador j)
    {
        if (j == null) throw new ArgumentNullException(nameof(j));
        if (_jugadores.Any(x => x.NumeroCamiseta == j.NumeroCamiseta))
            throw new InvalidOperationException("Número de camiseta ya ocupado.");
        _jugadores.Add(j);
    }

    public bool RemoverJugador(int numeroCamiseta)
    {
        var j = _jugadores.FirstOrDefault(x => x.NumeroCamiseta == numeroCamiseta);
        if (j == null) return false;
        _jugadores.Remove(j);
        return true;
    }

    public Jugador BuscarJugador(string nombre) =>
        _jugadores.FirstOrDefault(j =>
            string.Equals(j.Nombre, nombre, StringComparison.OrdinalIgnoreCase));

    public Jugador BuscarJugador(int numeroCamiseta) =>
        _jugadores.FirstOrDefault(j => j.NumeroCamiseta == numeroCamiseta);

    public Jugador BuscarJugador(string nombre, string posicion) =>
        _jugadores.FirstOrDefault(j =>
            string.Equals(j.Nombre, nombre, StringComparison.OrdinalIgnoreCase) &&
            string.Equals(j.Posicion, posicion, StringComparison.OrdinalIgnoreCase));

    // Estadísticas
    public double CalcularEdadPromedio() => _jugadores.Count == 0 ? 0.0 : _jugadores.Average(j => j.Edad);

    public string GetInfo()
        => $"Equipo: {Nombre} | Ciudad: {Ciudad} | Fundado: {Fundacion:yyyy} | " +
           $"PJ:{PartidosJugados} W:{Victorias} D:{Empates} L:{Derrotas} GF:{GolesFavor} GC:{GolesContra} Pts:{Puntos}";

    // Registrar resultado (se usa desde Liga al finalizar un partido)
    public void RegistrarResultado(int gf, int gc)
    {
        if (gf < 0 || gc < 0) throw new ArgumentOutOfRangeException();
        PartidosJugados++;
        GolesFavor += gf;
        GolesContra += gc;

        if (gf > gc)
        {
            Victorias++;
            Puntos += 3;
        }
        else if (gf == gc)
        {
            Empates++;
            Puntos += 1;
        }
        else
        {
            Derrotas++;
        }
    }
}
