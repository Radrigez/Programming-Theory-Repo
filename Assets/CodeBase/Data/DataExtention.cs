using UnityEngine;

namespace CodeBase.Data
{
    public static class DataExtention
    {
        public static Vector3Data AsVectorData(this Vector3 vector) =>
            new Vector3Data(x: vector.x, y: vector.y, z: vector.z);

        public static Vector3 AsUnityVector(this Vector3Data vector3Data) =>
            new Vector3(x: vector3Data.X, y: vector3Data.Y, z: vector3Data.Z);

        public static Vector3 AddY(this Vector3 vector, float y)
        {
            vector.y += y;
            return vector;
        }
        public static string ToJson(this object obg) =>
            JsonUtility.ToJson(obj: obg);

        public static T ToDeserialized<T>(this string json) =>
            JsonUtility.FromJson<T>(json: json);
    }
}