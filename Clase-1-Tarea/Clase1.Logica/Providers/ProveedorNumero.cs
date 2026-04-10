using System;
using System.Collections.Generic;
using System.Text;

namespace Clase1.Logica.Providers
{
    public class ProveedorNumero : IProvedorNumero
    {
        public int ObtenerNumeroAleatorio(int min, int max)
        {
            return new Random().Next(min, max);
        }
    }
}
