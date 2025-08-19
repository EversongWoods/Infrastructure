using UVector3 = UnityEngine.Vector3;
using UVector2 = UnityEngine.Vector2;
using UVector4 = UnityEngine.Vector4;
using UQuaternion = UnityEngine.Quaternion;


using Vector2 = System.Numerics.Vector2;
using Vector3 = System.Numerics.Vector3;
using Vector4 = System.Numerics.Vector4;
using Quaternion = System.Numerics.Quaternion;

public static class VectorExtensions
{
    public static UVector2 ToUnity(this Vector2 vector) => new(vector.X, vector.Y);
    public static UVector3 ToUnity(this Vector3 vector) => new(vector.X, vector.Y, vector.Z);
    public static UVector4 ToUnity(this Vector4 vector) => new(vector.X, vector.Y, vector.Z, vector.W);
    public static UQuaternion ToUnity(this Quaternion vector) => new(vector.X, vector.Y, vector.Z, vector.W);

    public static Vector2 ToNumberic(this UVector2 vector) => new(vector.x, vector.y);
    public static Vector3 ToNumberic(this UVector3 vector) => new(vector.x, vector.y, vector.z);
    public static Vector4 ToNumberic(this UVector4 vector) => new(vector.x, vector.y, vector.z, vector.w);
    public static Quaternion ToNumberic(this UQuaternion vector) => new(vector.x, vector.y, vector.z, vector.w);
}
