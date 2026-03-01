using System;
using System.Globalization;

namespace sistema_RH.Models
{
    public abstract class Funcionario
    {
        
        private static int _contadorId = 1;
        public DateTime DataCadastro { get; private set; }
        public int ID { get; private set; }
        public string Nome { get; set; }   
        public string Cpf { get; set; }
        
        
        
        public decimal SalarioBase { get; set; }

        public Funcionario(string nome, string cpf, decimal salarioBase)
        {
            
            this.ID = _contadorId++; 
            
            this.Nome = nome;
            this.Cpf = cpf;
            this.SalarioBase = salarioBase;
            this.DataCadastro = DateTime.Now;
        }
        public void AtualizarDados(string nome, string cpf, decimal novoSalario)
        {
            this.Nome = nome;
            this.Cpf = cpf;
            this.SalarioBase = novoSalario; 
        }

        public virtual void ValidarSalario(decimal salario)
        {
            if (salario <= 0 )
            {
                throw new ArgumentException("o salario nao pode ser negativo , tem que ser maior que zero");
            }
        }

        public abstract decimal CalcularSalario();
    }
}