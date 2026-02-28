public class ArbolBinario<T> where T : IComparable<T>
{
    private T dato;
    private ArbolBinario<T> hijoIzquierdo;
    private ArbolBinario<T> hijoDerecho;

    public ArbolBinario(T dato)
    {
        this.dato = dato;
        this.hijoIzquierdo = null;
        this.hijoDerecho = null;
    }

    public bool EsBalanceado()
    {
        return Altura() != -1;
    }

    private int Altura()
    {
        int altIzq = 0;
        int altDer = 0;
        int resultado;

        if (hijoIzquierdo != null)
        {
            altIzq = hijoIzquierdo.Altura();
        }

        if (hijoDerecho != null)
        {
            altDer = hijoDerecho.Altura();
        }

        if (altIzq == -1 || altDer == -1)
        {
            resultado = -1;
        }
        else if (Math.Abs(altIzq - altDer) > 1)
        {
            resultado = -1;
        }
        else
        {
            resultado = 1 + Math.Max(altIzq, altDer);
        }

        return resultado;
    }
}