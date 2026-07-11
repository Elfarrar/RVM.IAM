using System;
using System.Collections.Generic;

namespace RVM.IAM.Domain.Common
{
    public abstract class Entity<TId> : IEquatable<Entity<TId>> where TId : notnull
    {
        public TId Id { get; protected set; } = default!;

        // Construtores preservados: um que aceita Id e um parâmetro sem argumentos
        // exclusivo para materializadores (EF, serializers, etc.)
        protected Entity(TId id) => Id = id;
        protected Entity() { }

        public override bool Equals(object? obj)
        {
            if (obj is null) return false;                       // 1
            if (ReferenceEquals(this, obj)) return true;         // 2
            if (GetType() != obj.GetType()) return false;        // 3

            return Equals(obj as Entity<TId>);                   // 4, 5
        }

        public bool Equals(Entity<TId>? other)
        {
            if (other is null) return false;                     // 1
            if (ReferenceEquals(this, other)) return true;       // 2
            if (GetType() != other.GetType()) return false;      // 3

            return EqualityComparer<TId>.Default.Equals(Id, other.Id); // 5
        }

        public override int GetHashCode()
        {
            unchecked
            {
                // Inclui o tipo para evitar colisões entre entidades de tipos diferentes com mesmo Id
                var hash = GetType().GetHashCode();
                hash = (hash * 397) ^ (Id is null ? 0 : EqualityComparer<TId>.Default.GetHashCode(Id));
                return hash;
            }
        }

        public static bool operator ==(Entity<TId>? left, Entity<TId>? right)
        {
            if (left is null && right is null) return true;
            if (left is null || right is null) return false;
            return left.Equals(right);
        }

        public static bool operator !=(Entity<TId>? left, Entity<TId>? right) => !(left == right);
    }
}
