using System;
using Xunit;
using RVM.IAM.Domain.Common;
using RVM.IAM.Domain.Tenants;
using RVM.IAM.Domain.Tenants.Events;

namespace RVM.IAM.Domain.Tests.Tenants
{
    public class TenantTests
    {
        [Fact]
        public void Create_InicializaAtivoEEmiteEvento()
        {
            var name = TenantName.Create("Acme");
            var slug = Slug.Create("acme");

            var tenant = Tenant.Create(name, slug);

            Assert.Equal(TenantStatus.Active, tenant.Status);
            Assert.NotEqual(Guid.Empty, tenant.Id.Value);
            Assert.Equal(name.Value, tenant.Name.Value);
            Assert.Equal(slug.Value, tenant.Slug.Value);

            var evento = Assert.Single(tenant.DomainEvents);
            var created = Assert.IsType<TenantCreated>(evento);
            Assert.Equal(tenant.Id, created.TenantId);
            Assert.Equal(tenant.Name.Value, created.Name);
            Assert.Equal(tenant.Slug.Value, created.Slug);
        }

        [Fact]
        public void Suspend_DeActive_AlteraStatusEEmiteEvento()
        {
            var tenant = Tenant.Create(TenantName.Create("Acme"), Slug.Create("acme"));
            tenant.ClearDomainEvents();

            tenant.Suspend();

            var evento = Assert.Single(tenant.DomainEvents);
            var suspended = Assert.IsType<TenantSuspended>(evento);
            Assert.Equal(tenant.Id, suspended.TenantId);
            Assert.Equal(TenantStatus.Suspended, tenant.Status);
        }

        [Fact]
        public void Suspend_JaSuspenso_Lanca()
        {
            var tenant = Tenant.Create(TenantName.Create("Acme"), Slug.Create("acme"));
            tenant.ClearDomainEvents();
            tenant.Suspend();
            // isolar a transição
            tenant.ClearDomainEvents();

            Assert.Throws<DomainException>(() => tenant.Suspend());
        }

        [Fact]
        public void Reactivate_DeSuspenso_AtivaEEmiteEvento()
        {
            var tenant = Tenant.Create(TenantName.Create("Acme"), Slug.Create("acme"));
            tenant.ClearDomainEvents();
            tenant.Suspend();
            tenant.ClearDomainEvents();

            tenant.Reactivate();

            var evento = Assert.Single(tenant.DomainEvents);
            var reactivated = Assert.IsType<TenantReactivated>(evento);
            Assert.Equal(tenant.Id, reactivated.TenantId);
            Assert.Equal(TenantStatus.Active, tenant.Status);
        }

        [Fact]
        public void Reactivate_JaAtivo_Lanca()
        {
            var tenant = Tenant.Create(TenantName.Create("Acme"), Slug.Create("acme"));
            tenant.ClearDomainEvents();

            Assert.Throws<DomainException>(() => tenant.Reactivate());
        }
    }
}
