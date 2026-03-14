using System;
public class Program
{
    public static void Main()
    {
        Console.WriteLine("Escoja una opción");
        Console.WriteLine("1) Suma de dos arreglos");
        Console.WriteLine("2) Numeros mayores a 15");
        Console.WriteLine("3) Arreglo al revez");
        Console.WriteLine("4) Busqueda de elemento");
        Console.WriteLine("5) Cuadrado de arreglo");
        int opcion = Convert.ToInt32(Console.ReadLine());

        switch (opcion)
        {
            case 1:
                int[] sumaA = new int[7];
                int[] sumaB = new int[7];
                int[] sumaC = new int[7];

                Console.WriteLine("Ingrese 7 números para el primer arreglo, separados por espacios:");
                string[] entradaSumaA = Console.ReadLine().Split(' ');

                for (int i = 0; i < sumaA.Length; i++)
                {
                    sumaA[i] = int.Parse(entradaSumaA[i]);
                }

                Console.WriteLine("Ingrese 7 números para el segundo arreglo, separados por espacios:");
                string[] entradaSumaB = Console.ReadLine().Split(' ');

                for (int i = 0; i < sumaB.Length; i++)
                {
                    sumaB[i] = int.Parse(entradaSumaB[i]);
                }
                for (int i = 0; i < sumaC.Length; i++)
                {
                    sumaC[i] = sumaA[i] + sumaB[i];
                    Console.WriteLine($"La suma de {sumaA[i]} mas {sumaB[i]} es: {sumaC[i]}");
                }
                break;

            case 2:
                int[] mayor = new int[10];

                Console.WriteLine("Ingrese 10 números para el arreglo separados por espacios:");
                string[] mayorA = Console.ReadLine().Split(' ');

                for (int i = 0; i < mayor.Length; i++)
                {
                    mayor[i] = int.Parse(mayorA[i]);
                    if (mayor[i] > 15)
                    {
                        Console.WriteLine($"Los numeros mayores a 15 son: {mayor[i]}");
                    }
                }
                break;

            case 3:
                int[] revez = new int[15];

                Console.WriteLine("Ingrese 15 números para el primer arreglo, separados por espacios:");
                string[] alRevez = Console.ReadLine().Split(' ');

                int j = 0;
                for (int i = 0; i < revez.Length; i++)
                {
                    revez[i] = int.Parse(alRevez[i]);
                    j++;
                }
                for(int i = j-1;i >= 0; i--)
                {
                    Console.WriteLine($"El arreglo al revez es: {revez[i]}");
                }
                break;

            case 4:
                int[] busqueda = new int[10];

                Console.WriteLine("Ingrese 10 números para el primer arreglo, separados por espacios:");
                string[] busquedaA = Console.ReadLine().Split(' ');

                for(int i = 0; i < busqueda.Length; i++)
                {
                    busqueda[i] = int.Parse(busquedaA[i]);
                }
                
                Console.WriteLine("Ingrese el numero a buscar:");
                int busquedaB = Convert.ToInt32(Console.ReadLine());

                for(int i = 0; i < busqueda.Length; i++)
                {
                    if(busqueda[i] == busquedaB)
                    {
                        Console.WriteLine($"El numero {busquedaB} se encuentra en la posición: {i}");
                    }
                }
                break;
            case 5:
                int[] valores = new int[10];
                Console.WriteLine("Ingrese 10 números para el primer arreglo, separados por espacios:");
                string[] valoresA = Console.ReadLine().Split(' ');

                int [] cuadrado = new int[10];

                for (int i = 0; i < valores.Length; i++) {
                    valores[i] = int.Parse(valoresA[i]);
                    cuadrado[i] = valores[i] * valores[i];
                    Console.WriteLine($"El cuadrado de {valores[i]} es: {cuadrado[i]}");
                }

                break;

            default:
                Console.WriteLine("Opción no válida");
                break;
        }
    }
}