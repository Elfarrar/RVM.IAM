using System;
using System.Collections.Generic;
using System.Text;

namespace RVM.IAM.Domain.Common
{
    public abstract class Entity<TId> where TId : notnull
    {
        public TId Id { get; protected set; } = default!;

        protected Entity(TId id) => Id = id;

        protected Entity() { }

        public override bool Equals(object? obj)
        {
            return base.Equals(obj);
        }

        public override int GetHashCode()
        {
            return base.GetHashCode();
        }
    }
}
