Console.WriteLine("CALCULO DE NOTA VALIDA ");
Console.WriteLine("---------------------------");


    
        int nota;
        bool esNumeroValido;

        do
        {
            Console.Write("Ingresa la nota de tu examen de Matemática (0 - 20): ");
            string entrada = Console.ReadLine();

        
            esNumeroValido = int.TryParse(entrada, out nota);

            if (!esNumeroValido || nota < 0 || nota > 20)
            {
                Console.WriteLine("Error: Entrada inválida. Debes ingresar un número entero entre 0 y 20.\n");
            }

           
        } while (!esNumeroValido || nota < 0 || nota > 20);

        Console.WriteLine($"\n¡Excelente! La nota {nota} ha sido registrada en el sistema.");
    
