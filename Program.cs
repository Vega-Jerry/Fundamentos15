using System;

class HalfAdderDataflow
{
    static void Compute(bool A, bool B, out bool Sum, out bool Carry)
    {
        Sum = A ^ B;   // Dataflow: XOR concurrente
        Carry = A & B; // Dataflow: AND concurrente
    }

    static void Main()
    {
        Console.WriteLine("Semisumador (Half Adder) - Estilo Dataflow en C#");
        bool[,] inputs = { {false,false}, {false,true}, {true,false}, {true,true} };
        
        Console.WriteLine("Tabla de Verdad:");
        Console.WriteLine("A    B    Sum  Carry");
        for (int i = 0; i < 4; i++)
        {
            bool sum, carry;
            Compute(inputs[i,0], inputs[i,1], out sum, out carry);
            Console.WriteLine($"{inputs[i,0],4} {inputs[i,1],4} {sum,4} {carry,5}");
        }

        // Interactivo
        Console.Write("\nIngresa A (true/false): ");
        bool a = bool.Parse(Console.ReadLine());
        Console.Write("Ingresa B (true/false): ");
        bool b = bool.Parse(Console.ReadLine());
        bool s, c;
        Compute(a, b, out s, out c);
        Console.WriteLine($"Salidas: SUM={s}, CARRY={c}");
    }
}

