using System.Reflection;

namespace Origine
{
    /// <summary>
    /// 脚本解释器
    /// </summary>
    public interface IInterpreter : IScriptScope
    {
        /// <summary>
        /// 设置解释器可以调用的程序集
        /// </summary>
        /// <param name="assemblies"></param>
        void SetClrAssemblies(params Assembly[] assemblies);


        /// <summary>
        /// 创建一个隔离与其他脚本的范围
        /// </summary>
        /// <param name="scopeName"></param>
        /// <returns></returns>
        IScriptScope GetOrCreate(string scopeName);

        /// <summary>
        /// 释放解释器
        /// </summary>
        /// <param name="scope"></param>
        void Release(string scope);
    }
}