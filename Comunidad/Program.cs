using Comunidad.Entities

namespace Comunidad
{
    class Program
    {
        public static void Main()
        {
            Estudiante estudiante1 = new Estudiante(1, "Jose Roque", 22, "joseroque@email.com", "15/08/2022", "Ingenieria en Sistemas", "2024-0207", "8295551234", "Calle Primavera #45");

            Console.WriteLine("Informacion del Estudiante:");
            estudiante1.MostrarInfo();

            Console.WriteLine();


            ExAlumno exAlumno = new ExAlumno(2, "Jose Roque", 22, "joseroque@email.com", "15/08/2022", "Ingenieria en Sistemas", "2024-0207", "8295551234", "Calle Primavera #45");

            Console.WriteLine("Informacion del ExAlumno:");
            exAlumno.MostrarInfo();

            Console.WriteLine();

            Maestro maestro1 = new Maestro();
            maestro1.Id = 3;
            maestro1.Nombre = "Ricardo Morales";
            maestro1.Edad = 48;
            maestro1.Email = "ricardo.m@colegio.com";
            maestro1.Telefono = "8097778899";
            maestro1.Direccion = "Calle Central #12";
            maestro1.Materia = "Fisica";
            maestro1.AñosExperiencia = 18;
            Console.WriteLine("Informacion del Maestro:");
            maestro1.MostrarInfo();

            Console.WriteLine();


            Empleado empleado1 = new Empleado();
            empleado1.Id = 4;
            empleado1.Nombre = "Laura Fernandez";
            empleado1.Edad = 29;
            empleado1.Email = "laura.f@empresa.com";
            empleado1.Telefono = "8091234567";
            empleado1.Direccion = "Avenida Duarte #78";
            empleado1.Puesto = "Contadora";
            empleado1.Salario = 3200.75m;
            Console.WriteLine("Informacion del Empleado:");
            empleado1.MostrarInfo();

            Console.WriteLine();


            Docente docente1 = new Docente();
            docente1.Id = 5;
            docente1.Nombre = "Miguel Herrera";
            docente1.Edad = 38;
            docente1.Email = "miguel.h@instituto.com";
            docente1.Telefono = "8099876543";
            docente1.Direccion = "Calle Las Flores #90";
            docente1.Asignatura = "Quimica";
            docente1.Salario = 2700.50m;
            Console.WriteLine("Informacion del Docente:");
            docente1.MostrarInfo();

            Console.WriteLine();


            Administrativo administrativo1 = new Administrativo();
            administrativo1.Id = 6;
            administrativo1.Nombre = "Patricia Gomez";
            administrativo1.Edad = 42;
            administrativo1.Email = "patricia.g@empresa.com";
            administrativo1.Telefono = "8094443322";
            administrativo1.Direccion = "Residencial Palma Real #15";
            administrativo1.Puesto = "Asistente Administrativa";
            administrativo1.Departamento = "Finanzas";
            administrativo1.Salario = 2900.00m;
            Console.WriteLine("Informacion del Administrativo:");
            administrativo1.MostrarInfo();

            Console.WriteLine();


            Administrador administrador = new Administrador();
            administrador.Id = 7;
            administrador.Nombre = "Andres Castillo";
            administrador.Edad = 52;
            administrador.Email = "andres.c@institucion.com";
            administrador.Telefono = "8092221144";
            administrador.Direccion = "Avenida Independencia #300";
            administrador.Puesto = "Director General";
            administrador.Salario = 5500.00m;
            Console.WriteLine("Informacion del Administrador:");
            administrador.MostrarInfo();

            Console.ReadKey();
        }
    }
}
