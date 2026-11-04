using FluentAssertions;
using Users.Domain.Enums;
using Users.Domain.ValueObjects;
using UserEntity = Users.Domain.Models.User;
namespace Users.Domain.Tests
{
    public class UsersTest
    {
        private UserEntity CriarUsuario()
        {
            return new UserEntity(
                "João",
                new Email("joao@email.com"),
                "Senha123",
                CriarEndereco()
            );
        }

        private Endereco CriarEndereco()
        {
            return new Endereco(
                "12345-678",
                "100",
                "Rua das Nacoes",
                "Centro",
                "Belo Horizonte",
                "MG"
            );
        }

        [Fact]
        public void AlterarEmail_EmailValido_DeveAtualizarEmail()
        {
            // Arrange
            var usuario = CriarUsuario();
            var novoEmail = new Email("novo@email.com");

            // Act
            usuario.AlterarEmail(novoEmail);

            // Assert
            usuario.Email.Mail.Should().Be("novo@email.com");
        }

        [Fact]
        public void AlterarEmail_EmailNulo_DeveManterEmailAnterior()
        {
            // Arrange
            var usuario = CriarUsuario();
            var emailAnterior = usuario.Email;

            // Act
            usuario.AlterarEmail(null);

            // Assert
            usuario.Email.Should().BeSameAs(emailAnterior);
        }

        [Fact]
        public void AlterarSenha_SenhaValida_DeveAtualizarSenha()
        {
            // Arrange
            var usuario = CriarUsuario();

            // Act
            usuario.AlterarSenha("NovaSenha123");

            // Assert
            usuario.Senha.Should().Be("NovaSenha123");
        }

        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        [InlineData("abc")]
        [InlineData("senha123")]
        [InlineData("SENHA123")]
        [InlineData("SenhaForte")]
        public void AlterarSenha_SenhaInvalida_DeveLancarExcecao(
            string senha)
        {
            // Arrange
            var usuario = CriarUsuario();

            // Act
            var act = () => usuario.AlterarSenha(senha);

            // Assert
            act.Should().Throw<Exception>();
        }

        [Fact]
        public void AlterarSenha_SenhaInvalida_DeveManterSenhaAnterior()
        {
            // Arrange
            var usuario = CriarUsuario();
            var senhaAnterior = usuario.Senha;

            // Act
            var act = () => usuario.AlterarSenha("fraca");

            // Assert
            act.Should().Throw<Exception>();
            usuario.Senha.Should().Be(senhaAnterior);
        }

        [Fact]
        public void AlterarEndereco_DadosValidos_DeveAtualizarEndereco()
        {
            // Arrange
            var usuario = CriarUsuario();

            // Act
            usuario.AlterarEndereco(
                "98765-432",
                "200",
                "Avenida Brasil",
                "Savassi",
                "Belo Horizonte",
                "MG"
            );

            // Assert
            usuario.Endereco.CEP.Should().Be("98765-432");
            usuario.Endereco.Numero.Should().Be("200");
            usuario.Endereco.Logradouro.Should().Be("Avenida Brasil");
            usuario.Endereco.Bairro.Should().Be("Savassi");
            usuario.Endereco.Cidade.Should().Be("Belo Horizonte");
            usuario.Endereco.Estado.Should().Be("MG");
        }

        [Fact]
        public void AlterarEndereco_DadosValidos_DeveCriarNovoObjeto()
        {
            // Arrange
            var usuario = CriarUsuario();
            var enderecoAnterior = usuario.Endereco;

            // Act
            usuario.AlterarEndereco(
                "98765432",
                "200",
                "Avenida Brasil",
                "Savassi",
                "Belo Horizonte",
                "MG"
            );

            // Assert
            usuario.Endereco.Should().NotBeSameAs(enderecoAnterior);
        }

        [Fact]
        public void AlterarEndereco_CepInvalido_DeveManterEnderecoAnterior()
        {
            // Arrange
            var usuario = CriarUsuario();
            var enderecoAnterior = usuario.Endereco;

            // Act
            var act = () => usuario.AlterarEndereco(
                "123",
                "200",
                "Avenida Brasil",
                "Savassi",
                "Belo Horizonte",
                "MG"
            );

            // Assert
            act.Should().Throw<Exception>();
            usuario.Endereco.Should().BeSameAs(enderecoAnterior);
        }
        [Fact]
        public void CriarUser_DadosValidos_RoleDeveSerUser()
        {
            // Arrange & Act
            var usuario = CriarUsuario();
            var roleUser = Role.User;
            var role = usuario.Role;

            // Assert
            role.Should().Be(roleUser);
        }
        [Fact]
        public void AlterarRoleParaAdmin_DadosValidos_DeveAlterarRole()
        {
            // Arrange
            var usuario = CriarUsuario();
            var roleEsperada = Role.Admin;

            // Act
            usuario.AlterarRoleParaAdmin();

            // Assert
            usuario.Role.Should().Be(roleEsperada);
        }
        [Fact]
        public void AlterarRoleParaAdmin_UsuarioJaSendoAdmin_DeveLancarException()
        {
            // Arrange
            var usuario = CriarUsuario();
            usuario.AlterarRoleParaAdmin();

            // Act
            var act = () => usuario.AlterarRoleParaAdmin();

            // Assert
            act.Should().Throw<Exception>();
        }
    }
   
}

