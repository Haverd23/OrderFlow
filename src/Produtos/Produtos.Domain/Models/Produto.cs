using Order.Core.DomainObjects;
using System;
using System.Collections.Generic;
using System.Text;

namespace Produtos.Domain.Models
{
    public class Produto : Entity
    {
        public string Nome { get; private set; }
        public string Descricao { get; private set; }
        public double Valor { get; private set; }
        public int Quantidade { get; private set; }

        public Produto(string nome, string descricao, double valor, int quantidade)
        {
            EhValido(nome, descricao, valor, quantidade);
            Nome = nome;
            Descricao = descricao;
            Valor = valor;
            Quantidade = quantidade;
        }

        public void AlterarNome(string novoNome)
        {
            ValidarNome(novoNome);
            Nome = novoNome;
        }
        public void AlterarDescricao(string novaDescricao)
        {
            ValidarDescricao(novaDescricao);
            Descricao = novaDescricao;
        }
        public void AlterarValor(double novoValor)
        {
            ValidarValor(novoValor);
            Valor = novoValor;
        }

        private void ValidarNome(string nome)
        {
            if (string.IsNullOrWhiteSpace(nome))
            {
                throw new DomainException("Nome Inválido");

            }
            if(nome.Length < 4)
            {
                throw new DomainException("Nome deve ter ao menos 4 caractéres");
            }
        }
        private void ValidarDescricao(string descricao)
        {
            if (string.IsNullOrWhiteSpace(descricao))
            {
                throw new DomainException("Descrição inválida");
            }
            if (descricao.Length < 10)
            {
                throw new DomainException("Descrição deve ter ao menos 10 caractéres");
            }
            if (descricao.Length > 500)
            {
                throw new DomainException("Descrição contém no máximo 500 caractéres");
            }
        }
        private void ValidarValor(double valor)
        {
            if (valor <= 0)
            {
                throw new DomainException("Valor deve ser maior que 0");
            }
        }
        private void EhValido(string nome, string descricao, double valor, int quantidade)
        {
            ValidarNome(nome);
            ValidarDescricao(descricao);
            ValidarValor(valor);
            if(quantidade <= 0)
            {
                throw new DomainException("Quantidade deve ser maior que 0");
            }
        }
    }
}
