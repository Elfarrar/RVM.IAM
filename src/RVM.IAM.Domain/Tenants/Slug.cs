using RVM.IAM.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using System.Globalization;

namespace RVM.IAM.Domain.Tenants
{
    public sealed partial record Slug
    {
        public const int MaxLength = 63;   // limite de rótulo DNS (subdomínio futuro)

        public string Value { get; }

        private Slug(string value) => Value = value;

        [GeneratedRegex("[^a-z0-9]+")]
        private static partial Regex NonAlphanumeric();

        public static Slug Create(string? input)
        {
            if (string.IsNullOrWhiteSpace(input))
                throw new DomainException("Slug inválido: valor nulo ou apenas espaços em branco.");

            // 2. Remover acentos (normalização para FormD e remoção de NonSpacingMark)
            var decomposed = input.Normalize(NormalizationForm.FormD);
            var sb = new StringBuilder(decomposed.Length);
            foreach (var c in decomposed)
            {
                var category = CharUnicodeInfo.GetUnicodeCategory(c);
                if (category != UnicodeCategory.NonSpacingMark)
                {
                    sb.Append(c);
                }
            }
            // Recompor para FormC
            var withoutAccents = sb.ToString().Normalize(NormalizationForm.FormC);

            // 3. ToLowerInvariant
            var lower = withoutAccents.ToLowerInvariant();

            // 4. NonAlphanumeric -> replace sequences with '-'
            var replaced = NonAlphanumeric().Replace(lower, "-");

            // 5. Trim '-' das pontas
            var result = replaced.Trim('-');

            // 6. Validações pós-normalização
            if (string.IsNullOrEmpty(result))
                throw new DomainException("Slug inválido após normalização: não contém caracteres alfanuméricos.");

            if (result.Length > MaxLength)
                throw new DomainException($"Slug inválido: comprimento maior que {MaxLength}.");

            // 7. Retornar novo Slug
            return new Slug(result);
        }
    }
}
