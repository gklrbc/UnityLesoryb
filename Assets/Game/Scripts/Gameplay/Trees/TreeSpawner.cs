using System.Collections.Generic;
using UnityEngine;

namespace Game.Scripts.Gameplay
{
    public class TreeSpawner : MonoBehaviour
    {
        [Header("Что спавним")]
        [SerializeField] private List<GameObject> _treePrefabs; // Список префабов разных деревьев
        [SerializeField] private int _treeCount = 50;            // Сколько деревьев создать

        [Header("Зона спавна")]
        [SerializeField] private Vector2 _areaSize = new Vector2(100f, 100f); // Размер зоны X и Z
        [SerializeField] private float _raycastHeight = 50f;                  // Высота, с которой ищем землю
        [SerializeField] private LayerMask _groundLayer;                      // Слой земли (Terrain / Ground)

        [Header("Разнообразие и дистанция")]
        [SerializeField] private float _minDistanceBetweenTrees = 3.5f; // Мин. расстояние между деревьями
        [SerializeField] private Vector2 _scaleRange = new Vector2(0.85f, 1.25f); // Разброс размера

        private readonly List<Vector3> _spawnedPositions = new List<Vector3>();

        private void Start()
        {
            SpawnTrees();
        }

        public void SpawnTrees()
        {
            if (_treePrefabs == null || _treePrefabs.Count == 0)
            {
                Debug.LogWarning("TreeSpawner: Не назначены префабы деревьев!");
                return;
            }

            _spawnedPositions.Clear();

            int spawned = 0;
            int attempts = 0;
            int maxAttempts = _treeCount * 10; // Защита от бесконечного цикла, если места мало

            while (spawned < _treeCount && attempts < maxAttempts)
            {
                attempts++;

                // Случайная точка внутри прямоугольника вокруг спавнера
                float randomX = Random.Range(-_areaSize.x * 0.5f, _areaSize.x * 0.5f);
                float randomZ = Random.Range(-_areaSize.y * 0.5f, _areaSize.y * 0.5f);
                Vector3 rayOrigin = transform.position + new Vector3(randomX, _raycastHeight, randomZ);

                // Пускаем луч вниз, чтобы найти точную высоту рельефа
                if (Physics.Raycast(rayOrigin, Vector3.down, out RaycastHit hit, _raycastHeight * 2f, _groundLayer))
                {
                    if (IsTooCloseToOtherTrees(hit.point)) continue;

                    SpawnSingleTree(hit.point);
                    _spawnedPositions.Add(hit.point);
                    spawned++;
                }
            }
        }

        private bool IsTooCloseToOtherTrees(Vector3 candidatePos)
        {
            float minSqrDist = _minDistanceBetweenTrees * _minDistanceBetweenTrees;

            for (int i = 0; i < _spawnedPositions.Count; i++)
            {
                if ((_spawnedPositions[i] - candidatePos).sqrMagnitude < minSqrDist)
                {
                    return true;
                }
            }

            return false;
        }

        private void SpawnSingleTree(Vector3 position)
        {
            // Выбираем случайный префаб из списка
            GameObject prefab = _treePrefabs[Random.Range(0, _treePrefabs.Count)];

            // Случайный поворот вокруг вертикальной оси Y
            Quaternion randomRotation = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f);

            // Спавним как дочерний объект спавнера, чтобы не засорять иерархию сцены
            GameObject treeInstance = Instantiate(prefab, position, randomRotation, transform);

            // Слегка меняем размер для естественности
            float randomScale = Random.Range(_scaleRange.x, _scaleRange.y);
            treeInstance.transform.localScale = Vector3.one * randomScale;
        }

        // Рисуем рамку зоны спавна в окне Scene, чтобы было удобно настраивать
        private void OnDrawGizmosSelected()
        {
            Gizmos.color = new Color(0.2f, 0.8f, 0.2f, 0.4f);
            Vector3 center = transform.position;
            Vector3 size = new Vector3(_areaSize.x, 1f, _areaSize.y);
            Gizmos.DrawWireCube(center, size);
        }
    }
}
