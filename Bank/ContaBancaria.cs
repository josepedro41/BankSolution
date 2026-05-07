using System;

namespace SistemaBancario
{
    public class ContaBancaria
    {
        private readonly string _nomeCliente;
        private double _saldo;

        public ContaBancaria(string nomeCliente, double saldo)
        {
            _nomeCliente = nomeCliente;
            _saldo = saldo;
        }

        public double Saldo { get { return _saldo; } }

        public void Debitar(double valor)
        {
            if (valor > _saldo)
            {
                throw new ArgumentOutOfRangeException("valor", "O valor excede o saldo disponível.");
            }

            if (valor < 0)
            {
                throw new ArgumentOutOfRangeException("valor", "O valor a ser debitado não pode ser menor que zero.");
            }

            _saldo -= valor;
        }
    }
}
