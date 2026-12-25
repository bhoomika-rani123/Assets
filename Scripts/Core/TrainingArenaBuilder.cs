using System.Collections.Generic;
using UnityEngine;

namespace StrikeForce.Core
{
    /// <summary>
    /// Builds the single lightweight STRIKE FORCE training arena using Unity primitive 3D objects.
    /// Optimized for mobile: simple materials, low-poly geometry, minimal lights.
    /// </summary>
    public class TrainingArenaBuilder : MonoBehaviour
    {
        [Header("Arena Size")]
        [SerializeField] private float arenaWidth = 40f;
        [SerializeField] private float arenaLength = 50f;
        [SerializeField] private float wallHeight = 5f;

        [Header("Options")]
        [SerializeField] private bool buildOnStart = true;
        [SerializeField] private bool spawnTrainingTargets = true;

        public List<Transform> AlphaSpawnPoints { get; } = new List<Transform>();
        public List<Transform> BravoSpawnPoints { get; } = new List<Transform>();

        private Material _concreteMat;
        private Material _wallMat;
        private Material _coverMat;
        private Material _buildingMat;

        private void Start()
        {
            if (buildOnStart)
            {
                BuildArena();
            }
        }

        [ContextMenu("Build Training Arena")]
        public void BuildArena()
        {
            ClearChildren();
            CreateSimpleMaterials();

            // 1. Concrete ground
            CreateBox("Ground", new Vector3(0f, -0.25f, 0f), new Vector3(arenaWidth, 0.5f, arenaLength), _concreteMat);

            // 2. Perimeter walls
            float halfW = arenaWidth * 0.5f;
            float halfL = arenaLength * 0.5f;
            float wallY = wallHeight * 0.5f;

            CreateBox("Wall_North", new Vector3(0f, wallY, halfL), new Vector3(arenaWidth, wallHeight, 1f), _wallMat);
            CreateBox("Wall_South", new Vector3(0f, wallY, -halfL), new Vector3(arenaWidth, wallHeight, 1f), _wallMat);
            CreateBox("Wall_East", new Vector3(halfW, wallY, 0f), new Vector3(1f, wallHeight, arenaLength), _wallMat);
            CreateBox("Wall_West", new Vector3(-halfW, wallY, 0f), new Vector3(1f, wallHeight, arenaLength), _wallMat);

            // 3. Simple military structures & cover blocks
            CreateBox("Building_CenterLeft", new Vector3(-9f, 2f, 0f), new Vector3(6f, 4f, 8f), _buildingMat);
            CreateBox("Building_CenterRight", new Vector3(9f, 2f, 0f), new Vector3(6f, 4f, 8f), _buildingMat);

            CreateBox("Cover_Mid", new Vector3(0f, 0.75f, 0f), new Vector3(4f, 1.5f, 2f), _coverMat);
            CreateBox("Cover_NorthA", new Vector3(-7f, 0.75f, 12f), new Vector3(5f, 1.5f, 1.2f), _coverMat);
            CreateBox("Cover_NorthB", new Vector3(7f, 0.75f, 12f), new Vector3(5f, 1.5f, 1.2f), _coverMat);
            CreateBox("Cover_SouthA", new Vector3(-7f, 0.75f, -12f), new Vector3(5f, 1.5f, 1.2f), _coverMat);
            CreateBox("Cover_SouthB", new Vector3(7f, 0.75f, -12f), new Vector3(5f, 1.5f, 1.2f), _coverMat);

            // 4. Spawn points (5 per team for 5v5)
            CreateSpawnRow("AlphaSpawn", -halfL + 4f, AlphaSpawnPoints);
            CreateSpawnRow("BravoSpawn", halfL - 4f, BravoSpawnPoints);

            // 5. Simple training targets so local play can score immediately
            if (spawnTrainingTargets)
            {
                SpawnDummyTarget("Bravo_Target_1", new Vector3(-6f, 0f, 16f), GameTeam.Bravo);
                SpawnDummyTarget("Bravo_Target_2", new Vector3(0f, 0f, 18f), GameTeam.Bravo);
                SpawnDummyTarget("Bravo_Target_3", new Vector3(6f, 0f, 16f), GameTeam.Bravo);
            }
        }

        private void CreateSpawnRow(string prefix, float zPos, List<Transform> list)
        {
            list.Clear();
            float[] xOffsets = { -12f, -6f, 0f, 6f, 12f };
            float yRot = zPos < 0f ? 0f : 180f;

            for (int i = 0; i < xOffsets.Length; i++)
            {
                GameObject go = new GameObject($"{prefix}_{i + 1}");
                go.transform.SetParent(transform);
                go.transform.position = new Vector3(xOffsets[i], 0.1f, zPos);
                go.transform.rotation = Quaternion.Euler(0f, yRot, 0f);
                list.Add(go.transform);
            }
        }

        private void SpawnDummyTarget(string name, Vector3 pos, GameTeam team)
        {
            GameObject target = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            target.name = name;
            target.transform.SetParent(transform);
            target.transform.position = pos + Vector3.up;

            Renderer rend = target.GetComponent<Renderer>();
            if (rend != null)
            {
                rend.material = CreateMaterial(TeamUtility.GetColor(team));
            }

            target.AddComponent<Player.PlayerHealth>();
            TeamMember member = target.AddComponent<TeamMember>();
            member.SetTeam(team, name);
        }

        private void CreateBox(string name, Vector3 position, Vector3 scale, Material mat)
        {
            GameObject box = GameObject.CreatePrimitive(PrimitiveType.Cube);
            box.name = name;
            box.transform.SetParent(transform);
            box.transform.position = position;
            box.transform.localScale = scale;
            box.isStatic = true;

            Renderer rend = box.GetComponent<Renderer>();
            if (rend != null && mat != null)
            {
                rend.sharedMaterial = mat;
            }
        }

        private void CreateSimpleMaterials()
        {
            _concreteMat = CreateMaterial(new Color(0.45f, 0.46f, 0.44f));
            _wallMat = CreateMaterial(new Color(0.32f, 0.34f, 0.31f));
            _coverMat = CreateMaterial(new Color(0.55f, 0.48f, 0.36f));
            _buildingMat = CreateMaterial(new Color(0.28f, 0.30f, 0.27f));
        }

        private static Material CreateMaterial(Color color)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit")
                            ?? Shader.Find("Standard")
                            ?? Shader.Find("Diffuse");
            Material mat = new Material(shader);
            mat.color = color;
            return mat;
        }

        private void ClearChildren()
        {
            for (int i = transform.childCount - 1; i >= 0; i--)
            {
                if (Application.isPlaying)
                    Destroy(transform.GetChild(i).gameObject);
                else
                    DestroyImmediate(transform.GetChild(i).gameObject);
            }
        }
    }
}
