using System.Text;

public class ArbolBst
{
    private NodoArbol Raiz;
    public ArbolBst(){Raiz = null;}
    public void AgregarNodo(int valor ){Raiz = AgregarRecursivo(Raiz , valor);}
    private NodoArbol Buscar(NodoArbol nodo, int valor)
    {
        if(nodo == null){return null;}
        if(valor == nodo.Valor){return nodo;}
        return valor<nodo.Valor? Buscar(nodo.Left, valor): Buscar(nodo.Right, valor);
    }
    private NodoArbol AgregarRecursivo(NodoArbol Nodo, int valor)
    {
        if(Nodo == null){return new NodoArbol(valor);}
        if(valor < Nodo.Valor){Nodo.Left = AgregarRecursivo(Nodo.Left, valor);}
        else if(valor > Nodo.Valor){Nodo.Right = AgregarRecursivo(Nodo.Right , valor);}
        return Nodo;
    }
    public string ListarSubArbol(int valorOrigen )
    {
        NodoArbol nodoOrigen;
        nodoOrigen = Buscar(Raiz, valorOrigen);
        if(nodoOrigen == null){return " ";}
        var sb = new StringBuilder();
        PreOrdenRecusrivo(nodoOrigen , sb);
        return sb.ToString().Trim();
    }
    public string PreOrden()
    {
        var sb = new StringBuilder();
        PreOrdenRecusrivo(Raiz , sb);
        return sb.ToString().Trim();
    }
    public void PreOrdenRecusrivo(NodoArbol nodo , StringBuilder sb)
    {
        if(nodo == null){return ;}
        sb.Append(nodo.Valor+" ");
        PreOrdenRecusrivo(nodo.Left , sb);
        PreOrdenRecusrivo(nodo.Right , sb);
    }
    public string InOrden()
    {
        var sb = new StringBuilder();
        InOrdenRecursivo(Raiz , sb);
        return sb.ToString().Trim();
        
    }
    public void InOrdenRecursivo(NodoArbol nodo , StringBuilder sb)
    {
        if(nodo == null){return;}
        InOrdenRecursivo(nodo.Left,sb);
        sb.Append(nodo.Valor+" ");
        InOrdenRecursivo(nodo.Right,sb);
    }
    public int ProfundidadRecursiva(NodoArbol nodo)
    {
        if(nodo == null){return 0;}
        int ProfLeft =ProfundidadRecursiva(nodo.Left);
        int ProfRight =ProfundidadRecursiva(nodo.Right);
        return 1 + Math.Max(ProfLeft , ProfRight);
    }
    public int Profundidad(){return ProfundidadRecursiva(Raiz);}

    private NodoArbol ObtenerNodo(int valorOrigen) => Buscar(Raiz, valorOrigen);

    public static ArbolBst Clonar(ArbolBst original , int valorOrigen)
    {
        NodoArbol nodoOrigen = original.ObtenerNodo(valorOrigen);
        ArbolBst clon = new ArbolBst();
        if(nodoOrigen == null){return clon;}
        clon.Raiz = ClonarRecursivoStatic(nodoOrigen);
        return clon;
        
    }
    private static NodoArbol ClonarRecursivoStatic(NodoArbol nodo)
    {
        if(nodo == null){return null;}
        NodoArbol nuevo = new NodoArbol(nodo.Valor);
        nuevo.Left = ClonarRecursivoStatic(nodo.Left);
        nuevo.Right = ClonarRecursivoStatic(nodo.Right);
        return nuevo;
        
    }



}