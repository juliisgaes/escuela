using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio_3
{
    public enum Carrera
    {
        Ing_Sistemas,
        Ing_Mecanica,
        Ing_Biomedica,
        Ing_Informatica,
        Ing_Aeronautica
    }

    public enum Genero
    {
        Masculino,
        Femenino
    }

    public class Alumno
    {
        private string nombre;
        private string apellidos;
        private string noControl;
        private Carrera carrera;
        private Genero genero;
        private int semestre;
        private double promedio;
        private string telefono;
        private string email;
        private string direccion;

        public string Nombre { get => nombre; }
        public string Apellidos { get => apellidos; }
        public string NoControl { get => noControl; }
        public Carrera Carrera { get => carrera; }
        public Genero Genero { get => genero; }
        public int Semestre { get => semestre; }
        public double Promedio { get => promedio; }
        public string Telefono { get => telefono; }
        public string Email { get => email; }
        public string Direccion { get => direccion; }

        public Alumno(string nombre, string apellidos, string noControl, Carrera carrera, Genero genero, int semestre)
        {
            this.nombre = nombre;
            this.apellidos = apellidos;
            this.noControl = noControl;
            this.carrera = carrera;
            this.genero = genero;
            this.semestre = semestre;
        }

        public Alumno(string nombre, string apellidos, string noControl, Carrera carrera, Genero genero, int semestre, double promedio, string telefono, string email, string direccion)
        {
            this.nombre = nombre;
            this.apellidos = apellidos;
            this.noControl = noControl;
            this.carrera = carrera;
            this.genero = genero;
            this.semestre = semestre;
            this.promedio = promedio;
            this.telefono = telefono;
            this.email = email;
            this.direccion = direccion;
        }
    }
    }
