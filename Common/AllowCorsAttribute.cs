using Microsoft.AspNetCore.Cors;

using System;

namespace HttpCollection.Common
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = false)]
    public class AllowCorsAttribute : EnableCorsAttribute
    {
        public AllowCorsAttribute() : base("DefaultCorsPolicy")
        {
        }
    }
}
