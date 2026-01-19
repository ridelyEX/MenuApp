using MenuApp.utils;

internal class Program
{
    private static void Main(string[] args)
    {
        int opc;
        int edad;
        int count = 0;
        string nombre;
        bool mayor;
        bool dcs = true;

        do
        {
            Utils.Menu();

            Console.WriteLine("Seleccione una opción con un número");
            int.TryParse(Console.ReadLine(), out opc);
                switch (opc)
                {
                    case 1:
                        nombre = Utils.Nombre();
                        edad = Utils.Edad();
                        mayor = Utils.EsMayor(edad);
                        Utils.Acceso(nombre, edad, mayor);

                        if (mayor == true)
                            count++;
                        break;
                    case 2:
                        Console.WriteLine($"Hay {count} personas autorizadas");
                        break;
                    case 3:
                        dcs = Utils.Decidir();
                        break;
                }
            
        } while (dcs == true);
    }
}