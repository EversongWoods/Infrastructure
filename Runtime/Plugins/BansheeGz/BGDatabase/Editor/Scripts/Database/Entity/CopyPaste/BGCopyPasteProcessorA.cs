using System;

namespace Origine.BGDatabase.Editor
{
    public abstract class BGCopyPasteProcessorA : BGCopyPasteProcessorI
    {
        public abstract bool IsSupported(BGField field);

        public abstract void Copy(BGField fromField, BGEntity entity);

        public abstract void Paste(BGField toField, BGEntity entity);

        public abstract void Clear(BGField fromField, BGEntity entity);

        protected static void ThrowIfSystem(BGField field)
        {
            if (field.System) throw new Exception("Can not paste value to system field");
        }
        
        protected static void ThrowIncompatible(BGField field) => throw new Exception($"Incompatible fields!");
        protected static bool IsSubclassOfGeneric(Type genericType, Type typeToCheck)
        {
            while (typeToCheck != null && typeToCheck != typeof(object))
            {
                if (genericType == (typeToCheck.IsGenericType ? typeToCheck.GetGenericTypeDefinition() : typeToCheck)) return true;
                typeToCheck = typeToCheck.BaseType;
            }

            return false;
        }

    }
}