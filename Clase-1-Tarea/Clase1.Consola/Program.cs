using Clase1.Logica.IO;
using Clase1.Logica.Numero;
using Clase1.Logica.Providers;

IConsola consola = new ConsolaWrapper();
IProvedorNumero proveedorNumero = new ProveedorNumero();

int intentosIniciales = 15;

IJuegoNumero juegoNumero = new JuegoNumero(proveedorNumero, intentosIniciales);

consola.EscribirLinea("*** BIENVENIDO AL JUEGO DEL NÚMERO ***");
consola.EscribirLinea("Tenés 15 intentos para adivinar un número del 1 al 100.");

consola.EscribirLinea("Ingresa el primer numero!");
consola.EscribirLinea();

while (!juegoNumero.Ganado && !juegoNumero.Perdido)
{

    int intento = consola.LeerNumero();
    juegoNumero.RealizarIntento(intento);

    if (!juegoNumero.Ganado)
    {
        String pista = juegoNumero.ObtenerPista();

        consola.EscribirLinea($"{pista} !");
        consola.EscribirLinea($"Intentos restantes: {juegoNumero.IntentosRestantes}\n");
        consola.EscribirLinea("Ingresa otro numero");
    }
    else {
        consola.EscribirLinea("\n - - - - - - ¡GANASTE! - - - - - - -\n");
        consola.EscribirLinea($"Adivinaste el número secreto en {juegoNumero.IntentosRestantes} intentos.\n");
    }
    
}

if (juegoNumero.Perdido) { 

    consola.EscribirLinea("\n¡PERDISTE!\n Se te acabaron los intentos.");
}







