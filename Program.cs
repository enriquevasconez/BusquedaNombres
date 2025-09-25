using BusquedaDatosColeccion;

internal class Program
{
    private static void Main(string[] args)
    {
        var s1 = new Estudiante()
        {
            nombre = "Enrique",
            edad = 27,
            calificacion = 50.55
        };

        var s2 = new Estudiante()
        {
            nombre = "Javier",
            edad = 30,
            calificacion = 90.6
        };
        var s3 = new Estudiante()
        {
            nombre = "Alex",
            edad = 29,
            calificacion = 40.69
        };

        var escuela = new Escuela();
        escuela.agregarEstudiante(s1);
        escuela.agregarEstudiante(s2);
        escuela.agregarEstudiante(s3);
        bool valor = false;
        do
        {
            Console.WriteLine("Ingrese nombre");
            String nombre = Console.ReadLine();
            valor = escuela.buscarPorNombre(nombre);
        }
        while (valor);
        Console.ReadKey();
    }
}