using System;
using Xunit;
using RVM.IAM.Domain.Common;
using RVM.IAM.Domain.Tenants;

namespace RVM.IAM.Domain.Tests.Tenants
{
    public class SlugTests
    {
        [Theory]
        [InlineData("  Açaí & Cia!  ", "acai-cia")]
        [InlineData("MAIÚSCULAS", "maiusculas")]
        [InlineData("---Já-Normalizado---", "ja-normalizado")]
        public void Create_NormalizaCorretamente(string input, string expected)
        {
            var slug = Slug.Create(input);
            Assert.Equal(expected, slug.Value);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        [InlineData("!!!")]
        [InlineData("@#$")]
        public void Create_ComValorInvalido_Lanca(string? valor) =>
            Assert.Throws<DomainException>(() => Slug.Create(valor));

        [Fact]
        public void Create_ComValorMuitoLongo_Lanca()
        {
            Assert.Throws<DomainException>(() => Slug.Create(new string('a', 64)));
        }

        [Fact]
        public void Create_ComComprimentoMaximoAceitavel_NaoLanca()
        {
            var s = new string('a', 63);
            var slug = Slug.Create(s);
            Assert.Equal(s, slug.Value);
        }
    }
}
