using System;
using Xunit;
using RVM.IAM.Domain.Common;
using RVM.IAM.Domain.Tenants;

namespace RVM.IAM.Domain.Tests.Tenants
{
    public class TenantNameTests
    {
        [Fact]
        public void Create_ValorValido_RetornaTrimmed()
        {
            var name = TenantName.Create("  Acme  ");
            Assert.Equal("Acme", name.Value);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public void Create_ComValorInvalido_Lanca(string? valor) =>
            Assert.Throws<DomainException>(() => TenantName.Create(valor));

        [Fact]
        public void Create_ComValorMuitoCurto_Lanca()
        {
            Assert.Throws<DomainException>(() => TenantName.Create("a"));
        }

        [Fact]
        public void Create_ComValorMuitoLongo_Lanca()
        {
            Assert.Throws<DomainException>(() => TenantName.Create(new string('a', 101)));
        }

        [Theory]
        [InlineData("ab")]
        public void Create_ComLimiteInferiorValido_NaoLanca(string valor)
        {
            var name = TenantName.Create(valor);
            Assert.Equal(valor.Trim(), name.Value);
        }

        [Fact]
        public void Create_ComLimiteSuperiorValido_NaoLanca()
        {
            var valor = new string('a', 100);
            var name = TenantName.Create(valor);
            Assert.Equal(valor, name.Value);
        }
    }
}
