using RVM.IAM.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace RVM.IAM.Domain.Tenants.Events
{
    public sealed record TenantCreated(
       TenantId TenantId, string Name, string Slug, DateTime OccurredOnUtc) : IDomainEvent;

    public sealed record TenantSuspended(
        TenantId TenantId, DateTime OccurredOnUtc) : IDomainEvent;

    public sealed record TenantReactivated(
        TenantId TenantId, DateTime OccurredOnUtc) : IDomainEvent;
}
