using Clase1.Logica.Numero;
using Clase1.Logica.Providers;
using Clase1.Test.Fakes;
namespace Clase1.Test
{
    public class UnitTest1
    {
        [Fact]
        public void IntentarNumeroIncorrecto_RestaIntento()
        {
            int numeroSecreto = 42;
            IProvedorNumero proveedorNumero = new FakeProveedorNumero(numeroSecreto);
            var juegoNumero = new JuegoNumero(proveedorNumero, intentosRestantes: 3);

            var intentosIniciales = juegoNumero.IntentosRestantes;

            juegoNumero.RealizarIntento(10);

            var intentosPosteriores = juegoNumero.IntentosRestantes;


            Assert.Equal(intentosIniciales - 1, intentosPosteriores);
        }

        [Fact]
        public void IntentarNumeroConUnaDiferenciaMayorOIgualA50DelCorrecto_DevuelvePistaCONGELADO()
        {
            int numeroSecreto = 10;
            IProvedorNumero proveedorNumero = new FakeProveedorNumero(numeroSecreto);
            var juegoNumero = new JuegoNumero(proveedorNumero, intentosRestantes: 3);

            juegoNumero.RealizarIntento(70);
            
            string pistaObtenida = juegoNumero.ObtenerPista();

            Assert.Equal( "Congelado", pistaObtenida);
        }

        [Fact]
        public void IntentarNumeroConUnaDiferenciaMenorA50YMayorOIgualA20DelCorrecto_DevuelvePistaFRIO()
        {
            int numeroSecreto = 10;
            IProvedorNumero proveedorNumero = new FakeProveedorNumero(numeroSecreto);
            var juegoNumero = new JuegoNumero(proveedorNumero, intentosRestantes: 3);

            juegoNumero.RealizarIntento(35);

            string pistaObtenida = juegoNumero.ObtenerPista();

            Assert.Equal("Frio", pistaObtenida);
        }

        [Fact]
        public void IntentarNumeroConUnaDiferenciaMenorA20YMayorOIgualA5DelCorrecto_DevuelvePistaTIBIO()
        {
            int numeroSecreto = 10;
            IProvedorNumero proveedorNumero = new FakeProveedorNumero(numeroSecreto);
            var juegoNumero = new JuegoNumero(proveedorNumero, intentosRestantes: 3);

            juegoNumero.RealizarIntento(20);

            string pistaObtenida = juegoNumero.ObtenerPista();

            Assert.Equal("Tibio", pistaObtenida);
        }

        [Fact]
        public void IntentarNumeroConUnaDiferenciaMenorA5DelCorrecto_DevuelvePistaCALIENTE()
        {
            int numeroSecreto = 10;
            IProvedorNumero proveedorNumero = new FakeProveedorNumero(numeroSecreto);
            var juegoNumero = new JuegoNumero(proveedorNumero, intentosRestantes: 3);

            juegoNumero.RealizarIntento(12);

            string pistaObtenida = juegoNumero.ObtenerPista();

            Assert.Equal("Caliente", pistaObtenida);
        }

        [Fact]
        public void IntentarNumeroCorrecto_DevuelveGanado()
        {
            int numeroSecreto = 10;
            IProvedorNumero proveedorNumero = new FakeProveedorNumero(numeroSecreto);
            var juegoNumero = new JuegoNumero(proveedorNumero, intentosRestantes: 3);

            juegoNumero.RealizarIntento(10);

            Assert.True(juegoNumero.Ganado);
            Assert.False(juegoNumero.Perdido);
        }


        [Fact]
        public void QuedarseSinIntentos_DevuelvePerdidoTRUE()
        {
            int numeroSecreto = 10;
            IProvedorNumero proveedorNumero = new FakeProveedorNumero(numeroSecreto);
            var juegoNumero = new JuegoNumero(proveedorNumero, intentosRestantes: 3);

            juegoNumero.RealizarIntento(30);
            juegoNumero.RealizarIntento(20);
            juegoNumero.RealizarIntento(15);

            Assert.False(juegoNumero.Ganado);
            Assert.True(juegoNumero.Perdido);
        }
    }
}
