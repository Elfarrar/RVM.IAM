using System;
using System.Collections.Generic;
using System.Text;

namespace RVM.IAM.Domain.Common
{
    public sealed class DomainException:Exception
    {
        public DomainException(string message) : base(message) { }
    }
}
