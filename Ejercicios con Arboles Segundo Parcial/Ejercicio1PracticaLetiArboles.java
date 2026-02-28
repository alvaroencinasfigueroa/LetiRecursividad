public class ArbolBinario<T extends Comparable<T>> {

    private T dato;
    private ArbolBinario<T> hijoIzquierdo;
    private ArbolBinario<T> hijoDerecho;

    public ArbolBinario(T dato) {
        this.dato = dato;
        this.hijoIzquierdo = null;
        this.hijoDerecho = null;
    }

    public boolean esBalanceado() {
        return altura() != -1;
    }

    private int altura() {
        int altIzq = 0;
        int altDer = 0;
        int resultado;

        if (hijoIzquierdo != null) {
            altIzq = hijoIzquierdo.altura();
        }

        if (hijoDerecho != null) {
            altDer = hijoDerecho.altura();
        }

        if (altIzq == -1 || altDer == -1) {
            resultado = -1;
        } else if (Math.abs(altIzq - altDer) > 1) {
            resultado = -1;
        } else {
            resultado = 1 + Math.max(altIzq, altDer);
        }

        return resultado;
    }
}