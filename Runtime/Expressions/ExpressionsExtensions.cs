using Cysharp.Threading.Tasks;

using GameDevWare.Dynamic.Expressions;
using GameDevWare.Dynamic.Expressions.CSharp;

using Origine.BGDatabase;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

using R3;

using UnityEngine;
using UnityEngine.AddressableAssets;

using Binder = GameDevWare.Dynamic.Expressions.Binder;

namespace Origine
{
    public static partial class ExprUtility
    {
#if UNITY_EDITOR
        [UnityEditor.InitializeOnLoadMethod]
#endif
        [RuntimeInitializeOnLoadMethod]
        private static void SetDefaultTypeResolver()
        {
            var list = new List<Assembly>
            {
                typeof(Vector3).Assembly,
                typeof(UnityEngine.UI.CanvasScaler).Assembly,
                typeof(UnityEngine.EventSystems.EventSystem).Assembly,
            };

            list.AddRange(AssemblyCollection.GetAssemblies());
            var assemblies = list.Distinct().ToArray();
            Binder.DefaultTypeResolver = new AssemblyTypeResolver(assemblies);
        }

        /// <summary>
        /// 通过反射给成员赋值 , 解决表达式不支持赋值问题
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="target"></param>
        /// <param name="member"></param>
        /// <param name="value"></param>
        public static void MemberAssign(this object target, string member, object value)
        {
            var flag = BindingFlags.IgnoreCase | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static;
            try
            {
                var field = target.GetType().GetField(member, flag);
                if (field != null)
                {
                    field.SetValue(target, value);
                    return;
                }
                var property = target.GetType().GetProperty(member, flag);
                if (property != null)
                {
                    property.SetValue(target, value);
                    return;
                }
            }
            catch (Exception ex)
            {
                Debug.LogError($"通过反射赋值失败, Type={target.GetType().FullName}, Member={member}, Value= {value}; Detail = {ex}");
            }
        }

        /// <summary>
        /// 将字符串转换给表达式
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static UnboundExpression ConvertToExpression(this string value)
        {
            try
            {
                var tokens = Tokenizer.Tokenize(value);
                var parseTree = Parser.Parse(tokens);
                var expressionTree = parseTree.ToSyntaxTree(cSharpExpression: value);
                return new UnboundExpression(expressionTree);
            }
            catch (ExpressionParserException exc)
            {
                Debug.LogError($"表达式解析错误：{exc.Message}, Detail:{exc.StackTrace}");
                return null;
            }
        }

        private readonly static Dictionary<string, UnboundExpression> exprCache = new();
        private readonly static Dictionary<string, Action<BGEntity, object, Dictionary<string, object>>> actionCache = new();
        private readonly static Dictionary<string, Func<BGEntity, object, bool>> funcCache = new();

        public static UnboundExpression CacheParams<T>(this IParamExpression<T> ipe, char separator = '`') where T : IExpressionConfig
        {
            var expr = ipe.Expr?.Expression;
            if (string.IsNullOrWhiteSpace(ipe.Params))
                return expr;

            try
            {
                var key = ipe.Key;
                if (!exprCache.ContainsKey(key))
                {
                    var format = expr.SyntaxTree.Format();
                    var split = ipe.Params.Split(separator);

                    for (var i = 0; i < split.Length; i++)
                        format = format.Replace($"param{i + 1}", split[i]);
                    exprCache[key] = format.ConvertToExpression();
                }

                expr = exprCache[key];
            }
            catch (Exception ex)
            {
                Debug.LogError($"表达式设置参数失败：Expression={expr.SyntaxTree.Format()},Detail={ex}");
            }

            return expr;
        }

        /// <summary>
        /// 执行一个动作表达式
        /// </summary>
        /// <param name="ipe"></param>
        /// <param name="obj"></param>
        public static void RunAction<T>(this IParamExpression<T> ipe, object obj = null, Dictionary<string, object> context = null) where T : IExpressionConfig
        {
            var expr = ipe.CacheParams();
            try
            {
                var key = ipe.Key;
                var entity = ipe as BGEntity;
                if (!actionCache.ContainsKey(key))
                    actionCache[key] = expr.BindAction<BGEntity, object, Dictionary<string, object>>("entity", "obj", "context");
                var action = actionCache[key];
                if (ipe.Delay > 0)
                    _ = UniTask.Delay(TimeSpan.FromSeconds(ipe.Delay))
                        .ContinueWith(() => action.Invoke(entity, obj, context));
                else
                    action.Invoke(entity, obj, context);
            }
            catch (Exception ex)
            {
                Debug.LogError($"表达式执行失败：Name={ipe.Expr.Name},Expression={expr.SyntaxTree.Format()},Detail={ex}");
            }
        }

        /// <summary>
        /// 执行多个动作表达式
        /// </summary>
        /// <param name="exprs"></param>
        /// <param name="obj"></param>
        public static void RunActions<T>(this IEnumerable<IParamExpression<T>> exprs, object obj = null) where T : IExpressionConfig
        {
            if (exprs == null)
                return;
            var context = new Dictionary<string, object>() { ["target"] = obj };
            foreach (var expr in exprs) expr.RunAction(obj, context);
        }

        /// <summary>
        /// 执行一个条件表达式
        /// </summary>
        /// <param name="ipe"></param>
        /// <param name="obj"></param>
        /// <returns></returns>
        public static bool RunCondition<T>(this IConditionExpression<T> ipe, object obj = null) where T : IExpressionConfig
        {
            var expr = ipe.CacheParams();
            var key = ipe.Key;
            var entity = ipe as BGEntity;
            try
            {
                if (!funcCache.ContainsKey(key))
                    funcCache[key] = expr.Bind<BGEntity, object, bool>("entity", "obj");
                var result = funcCache[key].Invoke(entity, obj);
                return ipe.NOT ? !result : result;
            }
            catch (Exception ex)
            {
                Debug.LogError($"表达式执行失败：Expression={expr.SyntaxTree.Format()}, Entity={entity.Meta.Name}, Id={entity.Id},Detail={ex}");
            }

            return false;
        }

        public static bool RunConditions<T>(this IEnumerable<IConditionExpression<T>> ipes,
            object obj = null) where T : IExpressionConfig
            => ipes == null
            || ipes.Count() == 0
            || ipes.All(e => e?.RunCondition(obj) ?? false);

        /// <summary>
        /// 执行具有一些列前提条件的动作表达式
        /// </summary>
        /// <param name="expr"></param>
        /// <param name="obj"></param>
        public static void Run<T>(this IConditionExpressionCollection<T> expr, object obj = null) where T : IExpressionConfig
        {
            if (!expr.ConditionExpressions.RunConditions(obj))
                return;
            expr.ActionExpressions.RunActions(obj);
        }

        public static bool TryRun<T>(this IConditionExpressionCollection<T> expr, object obj = null) where T : IExpressionConfig
        {
            if (!expr.ConditionExpressions.RunConditions(obj))
                return false;

            expr.ActionExpressions.RunActions(obj);
            return true;
        }

        public static void Run<T>(this IEnumerable<IConditionExpressionCollection<T>> exprs, object obj) where T : IExpressionConfig
        {
            if (exprs == null) return;
            foreach (var expr in exprs)
                expr.Run(obj);
        }
    }
}
