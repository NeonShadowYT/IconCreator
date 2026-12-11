using UnityEngine;

namespace NeonImperium.IconsCreation
{
    [System.Serializable]
    public class OverlayMeshData
    {
        [Tooltip("Префаб дополнительного меша (например, глаза)")]
        public GameObject prefab;

        [Tooltip("Смещение относительно границ объекта (-1..1). (0,0,0) — центр, (1,1,1) — правый верхний угол границ")]
        public Vector3 offset = Vector3.zero;

        [Tooltip("Поворот в мировых углах Эйлера")]
        public Vector3 eulerAngles = Vector3.zero;

        [Tooltip("Размер относительно размера объекта (1.0 = размер целевого меша по максимальной оси)")]
        public float scale = 1f;

        [Tooltip("Включить этот оверлей")]
        public bool enabled = true;
    }
}