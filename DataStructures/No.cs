namespace TrabalhoN1.DataStructures
{
    // representa um nó da lista
    public class No
    {
        // elemento armazenado
        private object elemento;

        // próximo nó
        private No proximo;

        // construtor
        public No(object elemento)
        {
            this.elemento = elemento;
            this.proximo = null;
        }

        // retorna elemento
        public object GetElemento()
        {
            return elemento;
        }

        // altera elemento
        public void SetElemento(object elemento)
        {
            this.elemento = elemento;
        }

        // retorna próximo nó
        public No GetProximo()
        {
            return proximo;
        }

        // altera próximo nó
        public void SetProximo(No proximo)
        {
            this.proximo = proximo;
        }
    }
}