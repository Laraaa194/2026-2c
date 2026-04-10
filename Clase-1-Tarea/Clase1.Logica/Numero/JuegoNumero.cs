using Clase1.Logica.Providers;

namespace Clase1.Logica.Numero
{
    public class JuegoNumero : IJuegoNumero 
    
    {
        public int IntentosRestantes { get; set; }
        public int NumeroSecreto;
        private int ultimoNumeroIntentado;

        private readonly IProvedorNumero proveedorNumero;
        

        public JuegoNumero(IProvedorNumero proveedorNumero, int intentosRestantes)
        {
            this.proveedorNumero = proveedorNumero;
            this.NumeroSecreto = proveedorNumero.ObtenerNumeroAleatorio(1, 101);
            this.IntentosRestantes = intentosRestantes;
        }

        public bool Ganado => ultimoNumeroIntentado == NumeroSecreto;


        public bool Perdido => IntentosRestantes <= 0 && !Ganado;

     
        public string ObtenerPista()
        {
            int diferencia = Math.Abs(NumeroSecreto - ultimoNumeroIntentado);
            string pista = "";

            if (diferencia >= 50) {
                pista = "Congelado";
            }
            if (diferencia >= 20 && diferencia < 50)
            {
                pista = "Frio";
            }
            if (diferencia >= 5 && diferencia <20)
            {
                pista = "Tibio";
            }
            if (diferencia < 5)
            {
                pista = "Caliente";
            }


            return pista;
        }

        public void RealizarIntento(int intento)
        {
            ultimoNumeroIntentado = intento;
            IntentosRestantes--;
        }
    }

}