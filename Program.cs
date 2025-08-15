namespace sanchez_saavedra_POO_Futbol
{
    using System;

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== SISTEMA DE LIGA DE FÚTBOL ===\n");

            // 1. CREAR LIGA
            Liga laLiga = new Liga("La Liga", 2024);
            Console.WriteLine($"Liga creada: {laLiga.Nombre}");

            // 2. CREAR EQUIPOS
            Equipo barcelona = new Equipo("FC Barcelona", "Barcelona", new DateTime(1899, 11, 29));
            Equipo madrid = new Equipo("Real Madrid", "Madrid", new DateTime(1902, 3, 6));

            // 3. CREAR JUGADORES
            Jugador messi = new Jugador("Lionel Messi", 36, "Delantero", 10);
            Jugador benzema = new Jugador("Karim Benzema", 35, "Delantero", 9);

            // 4. AGREGAR JUGADORES A EQUIPOS
            barcelona.AgregarJugador(messi);
            madrid.AgregarJugador(benzema);

            // 5. AGREGAR EQUIPOS A LA LIGA
            laLiga.AgregarEquipo(barcelona);
            laLiga.AgregarEquipo(madrid);

            // 6. CREAR Y JUGAR UN PARTIDO
            Partido clasico = laLiga.ProgramarPartido(1, barcelona, madrid, DateTime.Now, "Camp Nou");
            Console.WriteLine("\n=== INICIANDO EL CLÁSICO ===");
            clasico.IniciarPartido();

            // 7. SIMULAR GOLES
            Console.WriteLine("¡Messi marca para el Barcelona!");
            clasico.RegistrarGol(true);
            messi.MarcarGol();

            Console.WriteLine("¡Benzema empata para el Madrid!");
            clasico.RegistrarGol(false);
            benzema.MarcarGol();

            // 8. FINALIZAR PARTIDO
            clasico.FinalizarPartido();
            Console.WriteLine($"\nResultado final: {clasico.GetResultado()}");

            // Registrar impacto en la tabla
            laLiga.RegistrarResultado(clasico);

            // 9. MOSTRAR ESTADÍSTICAS INDIVIDUALES
            Console.WriteLine("\n=== ESTADÍSTICAS ===");
            Console.WriteLine(messi.GetInfo());
            Console.WriteLine(benzema.GetInfo());

            // 10. MOSTRAR TABLA DE POSICIONES
            Console.WriteLine("\n=== TABLA DE POSICIONES ===");
            laLiga.MostrarTablaPosiciones();

            Console.WriteLine("\nPresiona cualquier tecla para salir...");
            Console.ReadKey();
        }
    }

}
