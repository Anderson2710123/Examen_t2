using System;
using Examen_t2;
//3689, 2378, 4975, 8162, 4763, 5915, 1584, 5861

Arbol1BBP arbolEmpleado = new Arbol1BBP();
int opcion;
Console.WriteLine(" Agregar opcion");
opcion=int.Parse(Console.ReadLine());

    arbolEmpleado.Agrega(new Empleado(3689, "Juan", 30));
    arbolEmpleado.Agrega(new Empleado(2378, "Maria", 18));
    arbolEmpleado.Agrega(new Empleado(4975, "Pedro", 19));
    arbolEmpleado.Agrega(new Empleado(8162, "Ana", 25));
    arbolEmpleado.Agrega(new Empleado(4763, "Luis", 37));
    arbolEmpleado.Agrega(new Empleado(5915, "Sofia", 24));
    arbolEmpleado.Agrega(new Empleado(1584, "Carlos", 26));
    arbolEmpleado.Agrega(new Empleado(5861, "Marta", 28)); 


if (opcion == 2)
{
    Console.WriteLine("Empleados ordenados por codigo:");
    arbolEmpleado.MuestraInCodigo(); }

switch (opcion) { 
    case 3:
    Console.WriteLine("Empleados ordenados por antiguedad:");
    arbolEmpleado.MuestraPostAntiguedad();
    break;


case 4:
            Console.WriteLine("Ingrese la antiguedad minima:");
            int antiguedadMinima = int.Parse(Console.ReadLine());
            int count = arbolEmpleado.MayoresA(antiguedadMinima);
            Console.WriteLine($"Cantidad de empleados con antiguedad mayor a {antiguedadMinima}: {count}");
            break;
        case 5:
            Console.WriteLine(arbolEmpleado.Penultimo());
            break;
        case 9:
            Console.WriteLine("Opcion no valida");
            break;
    }
    


