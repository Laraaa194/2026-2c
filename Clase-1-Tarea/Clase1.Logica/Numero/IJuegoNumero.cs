namespace Clase1.Logica.Numero
{
    public interface IJuegoNumero
    {

        int IntentosRestantes { get; set; }

        bool Ganado { get; }
        bool Perdido { get; }

        string ObtenerPista();

        void RealizarIntento(int intento);
    }
}