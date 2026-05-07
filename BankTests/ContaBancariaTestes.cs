using Microsoft.VisualStudio.TestTools.UnitTesting;
using SistemaBancario;
using System;

namespace TestesBanco
{
    [TestClass]
    public class ContaBancariaTestes
    {
        [TestMethod]
        public void Debitar_ComValorValido_AtualizaSaldo()
        {
            double saldoInicial = 11.99;
            double valorDebito = 4.55;
            double esperado = 7.44;
            ContaBancaria conta = new ContaBancaria("Sr. Bryan Walton", saldoInicial);

            conta.Debitar(valorDebito);

            double atual = conta.Saldo;
            Assert.AreEqual(esperado, atual, 0.001, "A conta não foi debitada corretamente.");
        }

        [TestMethod]
        public void Debitar_QuandoValorEhMaiorQueO_Saldo_DeveLancarExcecao()
        {
            double saldoInicial = 11.99;
            double valorDebito = 20.0;
            ContaBancaria conta = new ContaBancaria("Sr. Bryan Walton", saldoInicial);

            try
            {
                conta.Debitar(valorDebito);
                Assert.Fail();
            }
            catch (ArgumentOutOfRangeException)
            {
            }
        }
    }
}
