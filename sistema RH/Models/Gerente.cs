namespace sistema_RH.Models;

public class Gerente : Funcionario, IAutenticavel,IBonificacao
{
    public string Senha { get; set; }
    private decimal _bonus;

    public Gerente(string nome, string cpf, decimal salariobase, string senha) 
        : base(nome, cpf, salariobase)
    {
        Senha = senha;
        _bonus = 0;
    }

    public void InserirBonus(decimal valor)
    {
        _bonus += valor;
    }

    public override decimal CalcularSalario()
    {
        return SalarioBase + (SalarioBase * 0.50m) + _bonus;
    }

    public bool Validarsenha(string senha)
    {
        return Senha == senha;
    }

    public override void ValidarSalario(decimal salario)
    {
        base.ValidarSalario(salario);
        if (salario < 1412)
        {
            throw new ArgumentException("o salario minimo nao pode ser menor que 1412 reais para esse cargo de gerente");
        }
    }
}