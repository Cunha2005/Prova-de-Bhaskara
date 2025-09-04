using BhaskaraApp;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace BhaskaraAppTest
{
    [TestClass]
    public class BhaskaraUnitTest
    {
        private Bhaskara _bhaskara;

        [TestMethod]
        [DataRow(1, -3, 2, true)]   
        [DataRow(1, 2, 1, true)]   
        [DataRow(1, 2, 5, false)]   
        public void TemRaizesReais_DeveRetornarResultadoCorreto(double a, double b, double c, bool esperado)
        {
            
            _bhaskara = new Bhaskara(a, b, c);

            bool obtido = _bhaskara.TemRaizesReais();

            Assert.AreEqual(esperado, obtido);
        }

        [TestMethod]
        [DataRow(1, -3, 2, 2, 1)]   
        [DataRow(1, 2, 1, -1, -1)]  
        public void CalcularRaizes_DeveRetornarRaizesCorretas(double a, double b, double c, double esperado1, double esperado2)
        {
            
            _bhaskara = new Bhaskara(a, b, c);

            var (x1, x2) = _bhaskara.CalcularRaizes();

            Assert.AreEqual(esperado1, x1.Value, 1);
            Assert.AreEqual(esperado2, x2.Value, 1);
        }

        [TestMethod]
        public void CalcularRaizes_SemRaizesReais_DeveRetornarNull()
        {
            
            _bhaskara = new Bhaskara(1, 2, 5);

            var (x1, x2) = _bhaskara.CalcularRaizes();

            Assert.IsNull(x1);
            Assert.IsNull(x2);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void CalcularRaizes_AIgualZero_DeveLancarExcecao()
        {
            
            _bhaskara = new Bhaskara(0, 2, 1); 

            _bhaskara.CalcularRaizes();

            return;
        }
    }
}
