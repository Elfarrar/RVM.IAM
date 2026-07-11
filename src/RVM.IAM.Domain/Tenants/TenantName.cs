using RVM.IAM.Domain.Common;
using System;

namespace RVM.IAM.Domain.Tenants
{
    public sealed record TenantName
    {
        public const int MinLength = 2;
        public const int MaxLength = 100;

        public string Value { get; }

        private TenantName(string value) => Value = value;

        public static TenantName Create(string? value)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new DomainException("Nome do tenant não pode ser nulo, vazio ou apenas espaços em branco.");

            var trimmed = value.Trim();

            if (trimmed.Length < MinLength || trimmed.Length > MaxLength)
                throw new DomainException($"Nome do tenant deve ter entre {MinLength} e {MaxLength} caracteres.");

            return new TenantName(trimmed);
        }
    }
}
