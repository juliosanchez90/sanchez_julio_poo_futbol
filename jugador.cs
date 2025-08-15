using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace sanchez_saavedra_POO_Futbol
{
    public class Jugador : Persona
    {
        // Atributos privados
        private string _posicion;
        private int _numeroCamiseta;
        private int _goles;

        // Properties públicas con validación (encapsulamiento)
        public string Posicion
        {
            get => _posicion;
            set
            {
                if (string.IsNullOrWhiteSpace(value)) throw new ArgumentException("Posición inválida.");
                _posicion = value.Trim();
            }
        }

        public int NumeroCamiseta
        {
            get => _numeroCamiseta;
            set
            {
                if (value <= 0 || value > 99) throw new ArgumentOutOfRangeException(nameof(NumeroCamiseta));
                _numeroCamiseta = value;
            }
        }

        public int Goles
        {
            get => _goles;
            private set
            {
                if (value < 0) throw new ArgumentOutOfRangeException(nameof(Goles));
                _goles = value;
            }
        }

        // (Opcionales)
        public int MinutosJugados { get; private set; }
        public int TarjetasAmarillas { get; private set; }

        // Constructor
        public Jugador(string nombre, int edad, string posicion, int numeroCamiseta)
        {
            if (string.IsNullOrWhiteSpace(nombre)) throw new ArgumentException("Nombre inválido.");
            if (edad < 15 || edad > 60) throw new ArgumentOutOfRangeException(nameof(edad));

            Nombre = nombre.Trim();
            Edad = edad;
            Posicion = posicion;
            NumeroCamiseta = numeroCamiseta;
            Goles = 0;
            MinutosJugados = 0;
            TarjetasAmarillas = 0;
        }

        // Métodos funcionales
        public void MarcarGol() => Goles++;

        public void RecibirTarjeta(string tipoTarjeta)
        {
            if (string.Equals(tipoTarjeta, "Amarilla", StringComparison.OrdinalIgnoreCase))
                TarjetasAmarillas++;
            
        }

        public void JugarMinutos(int minutos)
        {
            if (minutos < 0) throw new ArgumentOutOfRangeException(nameof(minutos));
            MinutosJugados += minutos;
        }

        public void CambiarPosicion(string nuevaPosicion) => Posicion = nuevaPosicion;

        // Sobrescritura de la clase base
        public override string GetInfo()
            => $"{Nombre} #{NumeroCamiseta} | {Posicion} | Edad {Edad} | Goles {Goles}";
    }
}
