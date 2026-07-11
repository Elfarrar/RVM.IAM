using System;
using Xunit;
using RVM.IAM.Domain.Common;

namespace RVM.IAM.Domain.Tests.Common
{
    public class EntityTests
    {
        private class SomeEntity : Entity<Guid>
        {
            public SomeEntity(Guid id) : base(id) { }
            public SomeEntity() : base() { }
        }

        private class AnotherEntity : Entity<Guid>
        {
            public AnotherEntity(Guid id) : base(id) { }
            public AnotherEntity() : base() { }
        }

        [Fact]
        public void SameType_SameId_AreEqual()
        {
            var id = Guid.NewGuid();
            var a = new SomeEntity(id);
            var b = new SomeEntity(id);

            Assert.True(a.Equals(b));
            Assert.True(a == b);
            Assert.False(a != b);
            Assert.Equal(a.GetHashCode(), b.GetHashCode());
        }

        [Fact]
        public void SameType_DifferentId_NotEqual()
        {
            var a = new SomeEntity(Guid.NewGuid());
            var b = new SomeEntity(Guid.NewGuid());

            Assert.False(a.Equals(b));
            Assert.False(a == b);
            Assert.True(a != b);
        }

        [Fact]
        public void DifferentType_SameId_NotEqual()
        {
            var id = Guid.NewGuid();
            var a = new SomeEntity(id);
            var b = new AnotherEntity(id);

            Assert.False(a.Equals(b));
            Assert.False(a == b);
            Assert.True(a != b);
            // Hash codes should differ because type is included in hash
            Assert.NotEqual(a.GetHashCode(), b.GetHashCode());
        }

        [Fact]
        public void Equals_WithNull_ReturnsFalse_AndOperatorsHandleNull()
        {
            var a = new SomeEntity(Guid.NewGuid());

            Assert.False(a.Equals((object?)null));
            Assert.False(a == null);
            Assert.False(null == a);
            Assert.True(a != null);
            Assert.True(null != a);
        }

        [Fact]
        public void ReferenceEquality_Passes()
        {
            var id = Guid.NewGuid();
            var a = new SomeEntity(id);
            var b = a;

            Assert.True(a.Equals(b));
            Assert.True(a == b);
            Assert.Equal(a.GetHashCode(), b.GetHashCode());
        }
    }
}
