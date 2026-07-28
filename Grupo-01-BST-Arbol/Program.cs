class Program
{
    static void Main(string[] args)
    {
        var arbol = new ArbolBst();
        int[] valores = {50,30,70,20,40,60,80};
        foreach (int v in valores) arbol.AgregarNodo(v);
        Console.WriteLine($"Arbol original (PreOrden):{arbol.PreOrden()}");

        ArbolBst clon = ArbolBst.Clonar(arbol, 30);
        Console.WriteLine($"\nClon desde 30 (PreOrden):{clon.PreOrden()}");

        clon.AgregarNodo(35);
        Console.WriteLine($"\nDespues de AgregarNodo(35) en el clon:");
        Console.WriteLine($"Clon (PreOrden): {clon.PreOrden()}");
        Console.WriteLine($"Original (preorden, sin cambios)):{arbol.PreOrden()}");
    }
}
