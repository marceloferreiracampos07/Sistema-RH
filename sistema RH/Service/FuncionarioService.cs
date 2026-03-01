using System;
using sistema_RH.Models;
using sistema_RH.Repository;

namespace sistema_RH.Service;

public class FuncionarioService
{
    private readonly FuncionarioRepository _repository;

    public FuncionarioService(FuncionarioRepository repository)
    {
        _repository = repository;
    }

    public void Criargerente(string nome, string cpf, decimal salario, string senha)
    {
        if (string.IsNullOrWhiteSpace(nome))
        {
            Console.WriteLine("o nome nao pode ser vazio");
            return;
        }

        if (string.IsNullOrWhiteSpace(cpf) || cpf.Length != 11)
        {
            Console.WriteLine("o cpf deve conter 11 caracteres");
            return;
        }

        if (string.IsNullOrWhiteSpace(senha) || senha.Length < 6)
        {
            Console.WriteLine("a senha de gerente nao pode conter menos que 6 digitos");
            return;
        }

        try
        {
            var novoGerente = new Gerente(nome, cpf, salario, senha);
            _repository.AdicionarFuncionario(novoGerente);

            Console.WriteLine($"Sucesso: Gerente cadastrado em: {novoGerente.DataCadastro:dd/MM/yyyy HH:mm:ss}");
            Console.WriteLine($"foi adicionado com sucesso um novo gerente | ID : {novoGerente.ID} | NOME : {nome}");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"Erro de Negócio: {ex.Message}");
        }
    }

    public void CriarDesenvolvedor(string nome, string cpf, decimal salario)
    {
        if (string.IsNullOrWhiteSpace(nome))
        {
            Console.WriteLine("o nome do desenvolvedor nao pode ser vazio");
            return;
        }

        if (string.IsNullOrWhiteSpace(cpf) || cpf.Length != 11)
        {
            Console.WriteLine("o cpf do desenvolvedor deve conter 11 caracteres");
            return;
        }

        try
        {
            var novoDev = new Desenvolvedor(nome, cpf, salario);
            _repository.AdicionarFuncionario(novoDev);

            Console.WriteLine($"Sucesso: Desenvolvedor cadastrado em: {novoDev.DataCadastro:dd/MM/yyyy HH:mm:ss}");
            Console.WriteLine($"Desenvolvedor adicionado | ID: {novoDev.ID} | NOME: {novoDev.Nome}");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"Erro de negócio: {ex.Message}");
        }
    }

    public void CriarEstagiario(string nome, string cpf, decimal salario)
    {
        if (string.IsNullOrWhiteSpace(nome))
        {
            Console.WriteLine("o nome do estagiario nao pode ser vazio");
            return;
        }

        if (string.IsNullOrWhiteSpace(cpf) || cpf.Length != 11)
        {
            Console.WriteLine("o cpf do estagiario deve conter 11 caracteres");
            return;
        }

        try
        {
            var novoEstagiario = new Estagiario(nome, cpf, salario);
            _repository.AdicionarFuncionario(novoEstagiario);

            Console.WriteLine($"Sucesso: Estagiário cadastrado em: {novoEstagiario.DataCadastro:dd/MM/yyyy HH:mm:ss}");
            Console.WriteLine($"Estagiário adicionado | ID: {novoEstagiario.ID} | NOME: {novoEstagiario.Nome}");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"Erro de negócio: {ex.Message}");
        }
    }
}