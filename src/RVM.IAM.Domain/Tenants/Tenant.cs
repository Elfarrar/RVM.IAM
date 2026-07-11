using RVM.IAM.Domain.Common;
using RVM.IAM.Domain.Tenants.Events;

namespace RVM.IAM.Domain.Tenants
{
    public sealed class Tenant : AggregateRoot<TenantId>
    {
        public TenantName Name { get; private set; }
        public Slug Slug { get; private set; }
        public TenantStatus Status { get; private set; }

        // ctor completo — privado: só a fábrica cria
        private Tenant(TenantId id, TenantName name, Slug slug, TenantStatus status)
            : base(id)
        {
            Name = name;
            Slug = slug;
            Status = status;
        }

        // ctor do EF — privado, sem parâmetros
        private Tenant() : base()
        {
            Name = null!;   // ver armadilha CS8618 abaixo
            Slug = null!;
        }

        public static Tenant Create(TenantName name, Slug slug)
        {
            if (name is null) throw new ArgumentNullException(nameof(name));
            if (slug is null) throw new ArgumentNullException(nameof(slug));

            var id = TenantId.New();
            var tenant = new Tenant(id, name, slug, TenantStatus.Active);

            tenant.Raise(new TenantCreated(id, name.Value, slug.Value, DateTime.UtcNow));

            return tenant;
        }

        public void Suspend()
        {
            if (Status == TenantStatus.Suspended)
                throw new DomainException("Tenant is already suspended.");

            Status = TenantStatus.Suspended;
            Raise(new TenantSuspended(Id, DateTime.UtcNow));
        }

        public void Reactivate()
        {
            if (Status == TenantStatus.Active)
                throw new DomainException("Tenant is already active.");

            Status = TenantStatus.Active;
            Raise(new TenantReactivated(Id, DateTime.UtcNow));
        }
    }
}
