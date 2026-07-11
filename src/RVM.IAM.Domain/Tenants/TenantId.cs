using System;
using System.Collections.Generic;
using System.Text;

namespace RVM.IAM.Domain.Tenants
{
    public readonly record struct TenantId(Guid Value)
    {
        public static TenantId New() => new(Guid.NewGuid());
    }
}
