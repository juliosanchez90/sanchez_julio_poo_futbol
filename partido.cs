using System;

public enum EstadoPartido { Programado, EnJuego, Finalizado }

public class Partido
{
    public int Id { get; }
    public DateTime FechaHora { get; }
    public string Estadio { get; }
    public Equipo EquipoLocal { get; }
    public Equipo EquipoVisitante { get; }
    public int GolesLocal { get; private set; }
    public int GolesVisitante { get; private set; }
    public EstadoPartido Estado { get; private set; }

    public Partido(int id, Equipo local, Equipo visitante, DateTime fecha, string estadio)
    {
        Id = id;
        EquipoLocal = local ?? throw new ArgumentNullException(nameof(local));
        EquipoVisitante = visitante ?? throw new ArgumentNullException(nameof(visitante));
        FechaHora = fecha;
        Estadio = string.IsNullOrWhiteSpace(estadio) ? "Sin Estadio" : estadio.Trim();
        Estado = EstadoPartido.Programado;
        GolesLocal = 0;
        GolesVisitante = 0;
    }

    public void IniciarPartido()
    {
        if (Estado != EstadoPartido.Programado)
            throw new InvalidOperationException("El partido no está programado.");
        Estado = EstadoPartido.EnJuego;
    }

    public void RegistrarGol(bool esLocal)
    {
        if (Estado != EstadoPartido.EnJuego)
            throw new InvalidOperationException("El partido no está en juego.");
        if (esLocal) GolesLocal++; else GolesVisitante++;
    }

    public void FinalizarPartido()
    {
        if (Estado != EstadoPartido.EnJuego)
            throw new InvalidOperationException("El partido debe estar en juego para finalizar.");
        Estado = EstadoPartido.Finalizado;
    }

    public string GetResultado()
        => $"{EquipoLocal.Nombre} {GolesLocal} - {GolesVisitante} {EquipoVisitante.Nombre}";

    public bool EstaEnJuego() => Estado == EstadoPartido.EnJuego;
}
