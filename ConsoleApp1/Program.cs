using System;
using System.Collections.Generic;
using System.Linq;
using static System.Runtime.InteropServices.JavaScript.JSType;
List <string> nombres = new () { "Mancuerna 1 ", "Mancuerna 2", "Mancuerna 3", "Mancuerna 4", "Mancuerna 5"}; 
List <string> categorias= new () { "5kg", "10kg", "15kg", "20kg", "25kg"};
List <double> precios = new () { 1000, 2000, 3000, 4000, 5000 };

bool salir = false;
while (!salir) 
{
    MostrarMenu();
    Console.WriteLine("Ingrese una opción:");
    string opcion = Console.ReadLine();
    switch (opcion)
    {
        case "1": Agregar(); break;
        case "2": Listar(); break;
        case "3": Eliminar(); break;
        case "4": Editar(); break;
        case "5": MostrarPrecioPromedio(); break;
        case "6": salir = true; break;
        default: Console.WriteLine("Opción no válida. Intente nuevamente."); break;



    }    


}
Console.WriteLine("\n hasta la proxima sesion!");
void MostrarMenu()
{
    Console.WriteLine("\n--- Menú de opciones ---");
    Console.WriteLine("1. Agregar mancuerna");
    Console.WriteLine("2. Listar mancuernas");
    Console.WriteLine("3. Eliminar mancuerna");
    Console.WriteLine("4. Editar mancuerna");
    Console.WriteLine("5. Mostrar precio promedio");
    Console.WriteLine("6. Salir");
}
void Listar()
{
    Console.WriteLine("\n  Lista de Productos:");
    if (nombres.Count == 0)
    {
        Console.WriteLine("  No hay productos registrados.");
        return;
    }
    for (int i = 0; i < nombres.Count; i++)
    {
        Console.WriteLine($"  {i + 1}. {nombres[i]} - {categorias[i]} - ${precios[i]:0.00}");
    }
    Pausar();
}

void Agregar()
{
    Console.Write("\n  Ingrese el nombre del producto: ");
    string nombre = Console.ReadLine();
    Console.Write("  Ingrese la categoría del producto: ");
    string categoria = Console.ReadLine();
    Console.Write("  Ingrese el precio del producto: ");
    if (double.TryParse(Console.ReadLine(), out double precio))
    {
        nombres.Add(nombre);
        categorias.Add(categoria);
        precios.Add(precio);
        Console.WriteLine("  Producto agregado exitosamente.");
    }
    else
    {
        Console.WriteLine("  Precio no válido. Producto no agregado.");
    }
    Pausar();
}

void Pausar()
{
    Console.WriteLine("\n  Presione cualquier tecla para continuar...");
    Console.ReadKey();
}

void Eliminar()
{
    if (nombres.Count == 0)
    {
        Console.WriteLine("\n  No hay productos para eliminar.");
        return;
    }
    Console.WriteLine("\n  Ingrese el número del producto a eliminar:");
    if (!int.TryParse(Console.ReadLine(), out int id) || id < 1 || id > nombres.Count)
    {
        Console.WriteLine("  ID no válido. Producto no eliminado.");

        int indice = id - 1;
        nombres.RemoveAt(indice);
        categorias.RemoveAt(indice);
        precios.RemoveAt(indice);
        Console.WriteLine("  Producto eliminado exitosamente.");
    }
    Pausar();
}

void Editar()
{
    if(nombres.Count == 0)
    {
        Console.WriteLine("\n  No hay productos para editar.");
        return;
    }
    Console.WriteLine("\n ingrese el numero del producto a editar:");
          Console.WriteLine("\n ingrese el numero del producto a editar:");
    if (!int.TryParse(Console.ReadLine(), out int id) || id < 1 || id > nombres.Count)
    {
        Console.WriteLine("  ID no válido. Producto no editado.");
        return;
    }
    int indice = id - 1;
    Console.WriteLine("Nuevo nombre del producto");
        string nuevoNombre = Console.ReadLine();
    Console.WriteLine("Nueva categoria del producto");
        string nuevaCategoria = Console.ReadLine();
    Console.WriteLine("Nuevo precio del producto");
    if (!double.TryParse(Console.ReadLine(), out double nuevoPrecio))
    {
        Console.WriteLine("  Precio no válido. Producto no editado.");
        return;
    }
    nombres[indice] = nuevoNombre;
    categorias[indice] = nuevaCategoria;
    precios[indice] = nuevoPrecio;
    Console.WriteLine("  Producto editado exitosamente.");
    Pausar();
}

void MostrarPrecioPromedio()
{
    if (precios.Count == 0)
        {
            Console.WriteLine("\n  No hay productos para calcular el precio promedio.");
            return;
        }
        double promedio = precios.Average();
        Console.WriteLine($"\n  El precio promedio de los productos es: ${promedio:0.00}");
        Pausar();
    }

