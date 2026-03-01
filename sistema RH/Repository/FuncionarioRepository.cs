using sistema_RH.Models;
namespace sistema_RH.Repository;

public class FuncionarioRepository
{
    private List <Funcionario> _funcionarios;

    public FuncionarioRepository()
    {
        _funcionarios = new List<Funcionario>();
    }

    public void AdicionarFuncionario(Funcionario funcionario)
    {
        _funcionarios.Add(funcionario);
    }

    public List<Funcionario> todosFuncionarios()
    {
        return _funcionarios;
    }

    public void Removerfuncionabyid(int id)
    {
        for (int i = 0; i < _funcionarios.Count; i++)
        {
            if (_funcionarios[i].ID == id)
            {
                _funcionarios.RemoveAt(i);
                Console.WriteLine("funcionario deletado com sucesso ");
                return;
            }
        }
    }

    public void AtualizarFuncionarioByid(int id, string novonome, string novocpf, decimal novosalariobase)
    {
        foreach (var funcionario in _funcionarios)
        {
            if (funcionario.ID == id )
            {
                funcionario.AtualizarDados(novonome, novocpf, novosalariobase);
                break;
            }
        }
    }
}