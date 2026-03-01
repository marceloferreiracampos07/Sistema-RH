namespace sistema_RH.Models;

public class Estagiario : Funcionario
{
    public Estagiario (string nome, string cpf  , decimal salariobase) : base(nome,cpf,salariobase){}

    public override decimal CalcularSalario()
    {
        return SalarioBase;

    }
    public override void ValidarSalario(decimal salario)
    {
        base.ValidarSalario(salario); 
        if (salario < 800)
            throw new ArgumentException("A bolsa-auxílio nao pode ser menor que R$ 800");
    }
}