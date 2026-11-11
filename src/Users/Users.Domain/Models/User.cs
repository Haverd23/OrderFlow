using Order.Core.DomainObjects;
using Users.Domain.Enums;
using Users.Domain.ValueObjects;

namespace Users.Domain.Models
{
    public class User : Entity
    {
        public string Nome { get; private set; }
        public Email Email { get; private set; }
        public string Senha { get; private set; }
        public Endereco Endereco { get; private set; }
        public Role Role { get; private set; }
        public User(string nome, Email email, string senha, Endereco endereco)
        {
            Nome = nome;
            Email = email;
            Senha = senha;
            Endereco = endereco;
            Role = Role.User;
        }

        public void AlterarEmail(Email novoEmail)
        {
            if(novoEmail != null)
            {
                Email = novoEmail;
            }
        }
        public void AlterarRoleParaAdmin()
        {
            if(Role == Role.Admin)
            {
                throw new DomainException("Usuário já possui role de Admin");
            }
            Role = Role.Admin;

        }
        public void AlterarSenha(string senha)
        {
            ValidarSenha(senha);
            Senha = senha;
        }
        public void AlterarEndereco(string cep,string numero,string logradouro,string bairro,string cidade,string estado)
        {
            Endereco novoEndereco = new Endereco(
                cep,
                numero,
                logradouro,
                bairro,
                cidade,
                estado
            );

            Endereco = novoEndereco;
        }
        private void ValidarSenha(string senha)
        {
            if (string.IsNullOrWhiteSpace(senha))
            {
                throw new DomainException("Senha não pode ser vazia");
            }
            if(senha.Length < 8)
            {
                throw new DomainException("Senha deve conter ao menos 8 caracteres");
            }
            if (!senha.Any(char.IsDigit))
            {
                throw new DomainException("Senha deva conter ao menos um valor numérico");
            }
            if (!senha.Any(char.IsUpper))
            {
                throw new DomainException("Senha deve conter ao menos um caracter maiúsculo");
            }
            if (!senha.Any(char.IsLower))
            {
                throw new DomainException("Senha deve conter ao menos um caracter minúsculo");
            }
        }

  
    }
}
