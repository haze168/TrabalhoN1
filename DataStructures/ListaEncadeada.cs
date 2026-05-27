using System;

namespace TrabalhoN1.DataStructures
{
    // lista simplesmente encadeada manual
    public class ListaEncadeada
    {
        // cabeça (primeiro nó)
        private No cabeca;

        // cauda (último nó)
        private No cauda;

        // quantidade de elementos
        private int qtdElementos;

        // construtor
        public ListaEncadeada()
        {
            cabeca = null;
            cauda = null;
            qtdElementos = 0;
        }

        // adiciona no final da lista
        public void Adicionar(object elemento)
        {
            No novoNo = new No(elemento);

            // lista vazia
            if (cabeca == null)
            {
                cabeca = novoNo;
                cauda = novoNo;
            }
            else
            {
                cauda.SetProximo(novoNo);
                cauda = novoNo;
            }

            qtdElementos++;
        }

        // retorna quantidade
        public int Contar()
        {
            return qtdElementos;
        }

        // retorna cabeça
        public No GetCabeca()
        {
            return cabeca;
        }

        // verifica se está vazia
        public bool EstaVazia()
        {
            return qtdElementos == 0;
        }

        // limpa lista
        public void Limpar()
        {
            cabeca = null;
            cauda = null;
            qtdElementos = 0;
        }

        // acesso por índice
        public object this[int indice]
        {
            get
            {
                if (indice < 0 || indice >= qtdElementos)
                {
                    throw new IndexOutOfRangeException("Índice inválido.");
                }

                No atual = cabeca;

                int contador = 0;

                while (contador < indice)
                {
                    atual = atual.GetProximo();
                    contador++;
                }

                return atual.GetElemento();
            }
        }
    }
}