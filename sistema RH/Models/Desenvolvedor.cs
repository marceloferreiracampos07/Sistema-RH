namespace sistema_RH.Models;

public class Desenvolvedor : Funcionario
{
    private decimal _bonificacao;

    public Desenvolvedor(string nome, string cpf, decimal salariobase) : base(nome, cpf, salariobase)
    {
        _bonificacao = 0;
    }

    public void inserirBonus(decimal valor)
    {
        _bonificacao += valor;
    }
  
    
    public override decimal CalcularSalario()
    {
        return SalarioBase + (SalarioBase * 0.20m) + _bonificacao;
    
    }

    public override void ValidarSalario(decimal salario)
    {
        base.ValidarSalario(salario);
        if (salario < 1412)
        {
            throw new ArgumentException("o salario minimo para o cargo de desenvolvedor nao pode ser menor que 1412");
        }
    }
} 