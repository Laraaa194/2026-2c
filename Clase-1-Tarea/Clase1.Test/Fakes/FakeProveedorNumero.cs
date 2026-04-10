using Clase1.Logica.Providers;
using System;
using System.Collections.Generic;
using System.Text;

namespace Clase1.Test.Fakes
{
    public class FakeProveedorNumero : IProvedorNumero
    {
        private readonly int numeroFijo;

        public FakeProveedorNumero(int numeroFijo)
        {
            this.numeroFijo = numeroFijo;
        }

        public int ObtenerNumeroAleatorio(int min, int max)
        {
            return numeroFijo;
        }
    }
}
