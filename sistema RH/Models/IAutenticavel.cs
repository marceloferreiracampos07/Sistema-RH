namespace sistema_RH.Models;

public interface IAutenticavel
{
    string Senha { get; set; }
    bool Validarsenha(string senha);
}