namespace Origine
{
    public static class VContainerExtensions
    {
        public static void RegisterAllSubclassOfType<T>(this IContainerBuilder builder, Lifetime lifetime)
        {
            foreach (var type in AssemblyCollection.GetTypes(t => t.IsSubclassOf(typeof(T)) && !t.IsAbstract))
            {
                builder.Register(type, lifetime)
                    .As<T>()
                    .AsSelf();
            };
        }
    }
}
