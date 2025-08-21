namespace Origine.BGDatabase.Editor
{
    public class BGCodeGenClassesIfUnityEditorDecorator : BGCodeGenClass.Decorator
    {
        public BGCodeGenClassesIfUnityEditorDecorator()
        {
            OnPreBuild = b => b.AppendLine("#if UNITY_EDITOR");
            OnPostBuild = b => b.AppendLine("#endif");
        }
    }

}