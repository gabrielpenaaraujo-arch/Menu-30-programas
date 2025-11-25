using System;
using System.Linq;

class Program
{
    static void Main()
    {
        Action[] ejercicios = new Action[31];

        ejercicios[1] = Ej1;
        ejercicios[2] = Ej2;
        ejercicios[3] = Ej3;
        ejercicios[4] = Ej4;
        ejercicios[5] = Ej5;
        ejercicios[6] = Ej6;
        ejercicios[7] = Ej7;
        ejercicios[8] = Ej8;
        ejercicios[9] = Ej9;
        ejercicios[10] = Ej10;
        ejercicios[11] = Ej11;
        ejercicios[12] = Ej12;
        ejercicios[13] = Ej13;
        ejercicios[14] = Ej14;
        ejercicios[15] = Ej15;
        ejercicios[16] = Ej16;
        ejercicios[17] = Ej17;
        ejercicios[18] = Ej18;
        ejercicios[19] = Ej19;
        ejercicios[20] = Ej20;
        ejercicios[21] = Ej21;
        ejercicios[22] = Ej22;
        ejercicios[23] = Ej23;
        ejercicios[24] = Ej24;
        ejercicios[25] = Ej25;
        ejercicios[26] = Ej26;
        ejercicios[27] = Ej27;
        ejercicios[28] = Ej28;
        ejercicios[29] = Ej29;
        ejercicios[30] = Ej30;

        int op;

        do
        {
            Console.Clear();
            Console.WriteLine("========== MENÚ DE EJERCICIOS ==========\n");

            int i = 1;
            while (i <= 30)
            {
                Console.WriteLine($"{i}. Ejercicio {i}");
                i++;
            }

            Console.Write("\nSeleccione una opción: ");
            op = int.Parse(Console.ReadLine());

            if (op == 30)
                break;

            try
            {
                ejercicios[op]?.Invoke();
            }
            catch
            {
                Console.WriteLine("Opción inválida.");
            }

            Console.WriteLine("\nPresione ENTER para continuar...");
            Console.ReadLine();

        } while (true);
    }


    static void Ej1()
    {
        Console.Write("Horas trabajadas: ");
        int horas = int.Parse(Console.ReadLine());
        Console.Write("Pago por hora: ");
        double pago = double.Parse(Console.ReadLine());

        double total = horas <= 40 ?
                       horas * pago :
                       (40 * pago) + ((horas - 40) * pago * 1.5);

        Console.WriteLine($"Salario total: {total}");
    }

    static void Ej2()
    {
        Console.Write("Sueldo: ");
        double sueldo = double.Parse(Console.ReadLine());
        Console.WriteLine($"Descuento aplicado: {sueldo * 0.10}");
    }

    static void Ej3()
    {
        Console.Write("Monto: ");
        double monto = double.Parse(Console.ReadLine());
        double desc = monto > 500 ? monto * 0.15 : monto * 0.05;
        Console.WriteLine($"Descuento: {desc}");
    }

    static void Ej4()
    {
        Console.Write("Número: ");
        int n = int.Parse(Console.ReadLine());
        Console.WriteLine(n > 0 ? "Positivo" : n < 0 ? "Negativo" : "Cero");
    }

    static void Ej5()
    {
        Console.Write("Número: ");
        int n = int.Parse(Console.ReadLine());
        Console.WriteLine(n % 2 == 0 ? "Par" : "Impar");
    }

    static void Ej6()
    {
        Console.Write("Edad: ");
        int e = int.Parse(Console.ReadLine());
        Console.WriteLine(e >= 18 ? "Mayor" : "Menor");
    }

    static void Ej7()
    {
        Console.Write("Número: ");
        int a = int.Parse(Console.ReadLine());
        Console.Write("¿Múltiplo de?: ");
        int b = int.Parse(Console.ReadLine());
        Console.WriteLine(a % b == 0 ? "Es múltiplo" : "No es múltiplo");
    }

    static void Ej8()
    {
        Console.Write("Base: ");
        double bas = double.Parse(Console.ReadLine());
        Console.Write("Altura: ");
        double h = double.Parse(Console.ReadLine());
        Console.WriteLine($"Área = {(bas * h) / 2}");
    }

    static void Ej9()
    {
        Console.Write("Radio: ");
        double r = double.Parse(Console.ReadLine());
        Console.WriteLine($"Área = {Math.PI * r * r}");
    }

    static void Ej10()
    {
        Console.Write("Celsius: ");
        double c = double.Parse(Console.ReadLine());
        Console.WriteLine($"Fahrenheit = {(c * 9 / 5) + 32}");
    }

    static void Ej11()
    {
        Console.Write("Dólares: ");
        double d = double.Parse(Console.ReadLine());
        Console.WriteLine($"Pesos: {d * 60}");
    }

    static void Ej12()
    {
        Console.Write("Número: ");
        int n = int.Parse(Console.ReadLine());
        int i = 1;

        while (i <= 12)
        {
            Console.WriteLine($"{n} x {i} = {n * i}");
            i++;
        }
    }

    static void Ej13()
    {
        int suma = 0, i = 1;
        while (i <= 10)
        {
            Console.Write($"Número {i}: ");
            suma += int.Parse(Console.ReadLine());
            i++;
        }
        Console.WriteLine($"Suma total: {suma}");
    }

    static void Ej14()
    {
        Console.Write("Cantidad de notas: ");
        int cant = int.Parse(Console.ReadLine());

        double suma = 0;
        int i = 1;

        while (i <= cant)
        {
            Console.Write($"Nota {i}: ");
            suma += double.Parse(Console.ReadLine());
            i++;
        }

        Console.WriteLine($"Promedio = {suma / cant}");
    }

    static void Ej15()
    {
        Console.Write("A: ");
        int a = int.Parse(Console.ReadLine());
        Console.Write("B: ");
        int b = int.Parse(Console.ReadLine());
        Console.Write("C: ");
        int c = int.Parse(Console.ReadLine());

        int mayor = Math.Max(a, Math.Max(b, c));
        Console.WriteLine($"Mayor = {mayor}");
    }

    static void Ej16()
    {
        int i = 1;
        while (i <= 100)
        {
            Console.WriteLine(i);
            i++;
        }
    }

    static void Ej17()
    {
        int suma = 0, i = 2;
        while (i <= 100)
        {
            suma += i;
            i += 2;
        }
        Console.WriteLine($"Suma pares = {suma}");
    }

    static void Ej18()
    {
        Console.Write("Número: ");
        int n = int.Parse(Console.ReadLine());

        int f = 1, i = 1;

        while (i <= n)
        {
            f *= i;
            i++;
        }

        Console.WriteLine($"Factorial = {f}");
    }

    static void Ej19()
    {
        int i = 1, cont = 0;

        while (i <= 10)
        {
            Console.Write($"Número {i}: ");
            if (int.Parse(Console.ReadLine()) > 0)
                cont++;

            i++;
        }

        Console.WriteLine($"Positivos: {cont}");
    }

    static void Ej20()
    {
        Console.Write("Términos: ");
        int t = int.Parse(Console.ReadLine());

        int a = 0, b = 1, c, i = 1;

        while (i <= t)
        {
            Console.Write($"{a} ");
            c = a + b;
            a = b;
            b = c;
            i++;
        }
    }

    static void Ej21()
    {
        string clave = "";

        while (clave != "1234")
        {
            Console.Write("Digite la contraseña: ");
            clave = Console.ReadLine();
        }

        Console.WriteLine("Acceso permitido.");
    }

    static void Ej22()
    {
        Console.Write("Saldo inicial: ");
        double saldo = double.Parse(Console.ReadLine());
        Console.Write("Retirar: ");
        double ret = double.Parse(Console.ReadLine());

        if (saldo >= ret)
            Console.WriteLine("Retiro exitoso");
        else
            Console.WriteLine("Fondos insuficientes");
    }

    static void Ej23()
    {
        Console.Write("Año de nacimiento: ");
        int año = int.Parse(Console.ReadLine());
        Console.WriteLine($"Edad: {2025 - año}");
    }

    static void Ej24()
    {
        Console.Write("Cantidad: ");
        int c = int.Parse(Console.ReadLine());
        Console.WriteLine($"Descuento: {(c >= 10 ? 20 : 5)}%");
    }

    static void Ej25()
    {
        Console.Write("Edad: ");
        int e = int.Parse(Console.ReadLine());
        Console.WriteLine(e <= 12 ? "Niño" : e <= 17 ? "Joven" : "Adulto");
    }

    static void Ej26()
    {
        Console.Write("Palabra: ");
        string p = Console.ReadLine().ToLower();

        int cont = 0, i = 0;

        while (i < p.Length)
        {
            if ("aeiou".Contains(p[i]))
                cont++;

            i++;
        }

        Console.WriteLine($"Vocales: {cont}");
    }

    static void Ej27()
    {
        Console.Write("Texto: ");
        string t = Console.ReadLine();

        string inv = "";
        int i = t.Length - 1;

        while (i >= 0)
        {
            inv += t[i];
            i--;
        }

        Console.WriteLine($"Invertido: {inv}");
    }

    static void Ej28()
    {
        Console.Write("Número: ");
        int n = int.Parse(Console.ReadLine());

        int i = 2;
        bool primo = true;

        while (i < n)
        {
            if (n % i == 0)
                primo = false;

            i++;
        }

        Console.WriteLine(primo ? "Es primo" : "No es primo");
    }

    static void Ej29()
    {
        Console.Write("Número: ");
        int n = int.Parse(Console.ReadLine());

        int suma = 0;

        while (n > 0)
        {
            suma += n % 10;
            n /= 10;
        }

        Console.WriteLine($"Suma de dígitos = {suma}");
    }

    static void Ej30()
    {
        Console.WriteLine("Saliendo...");
    }
}

