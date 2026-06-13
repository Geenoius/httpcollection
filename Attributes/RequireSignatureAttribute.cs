using Microsoft.AspNetCore.Mvc;
using System;

namespace HttpCollection.Attributes
{
    /// <summary>
    /// 标记需要签名校验的控制器或方法
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, Inherited = true, AllowMultiple = false)]
    public class RequireSignatureAttribute : Attribute
    {
    }
}
