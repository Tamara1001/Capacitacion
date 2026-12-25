using UnityEngine;

namespace LotoSim.Guidance
{
    /// <summary>
    /// Agua que cae desde la boca de un caño: el origen del objeto es la boca. El hilo se afina al acelerar,
    /// tiene ondas que bajan con el agua y termina en salpicaduras.
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
    public sealed class WaterStream : MonoBehaviour
    {
        [SerializeField, Tooltip("Radio en la boca (m)")]
        private float _radius = 0.007f;

        [SerializeField, Tooltip("Velocidad de salida (m/s)")]
        private float _speed = 0.6f;

        [SerializeField, Tooltip("Caída hasta el fondo del balde (m)")]
        private float _drop = 0.22f;

        [SerializeField, Tooltip("Cuánto se deforma el hilo (0 a 1)")]
        private float _ripple = 0.16f;

        [SerializeField, Tooltip("Gotas por segundo al golpear")]
        private float _splashRate = 45f;

        [SerializeField, Tooltip("Velocidad de las gotas (m/s)")]
        private float _splashSpeed = 0.7f;

        private const int Rings = 22;
        private const int Sides = 10;

        private readonly Vector3[] _vertices = new Vector3[Rings * Sides];
        private readonly Vector3[] _normals = new Vector3[Rings * Sides];
        private Mesh _mesh;

        private void Awake()
        {
            _mesh = new Mesh { name = "WaterStream" };
            _mesh.MarkDynamic();
            Shape(0f);
            _mesh.triangles = BuildTriangles();
            _mesh.bounds = new Bounds(Vector3.down * (_drop * 0.5f), new Vector3(0.1f, _drop, 0.1f));
            GetComponent<MeshFilter>().sharedMesh = _mesh;
            BuildSplash();
        }

        private void Update() => Shape(Time.time);

        private void OnDestroy() => Destroy(_mesh);

        private void Shape(float time)
        {
            for (int ring = 0; ring < Rings; ring++)
            {
                float fall = _drop * ring / (Rings - 1);
                float speed = Mathf.Sqrt(_speed * _speed + 2f * 9.81f * fall);
                // Mismo caudal en toda la altura: más rápido, más fino.
                float radius = _radius * Mathf.Sqrt(_speed / speed);
                float travel = (speed - _speed) / 9.81f;
                float loose = Mathf.Clamp01(fall / 0.05f) * _ripple;
                float phase = (time - travel) * 38f;
                float sway = _radius * loose * 0.6f;
                var center = new Vector3(Mathf.Sin(phase * 0.43f) * sway, -fall, Mathf.Cos(phase * 0.31f) * sway);
                for (int side = 0; side < Sides; side++)
                {
                    float angle = Mathf.PI * 2f * side / Sides;
                    var outward = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle));
                    float wave = 1f + loose * Mathf.Sin(phase + angle * 2f);
                    int i = ring * Sides + side;
                    _vertices[i] = center + outward * (radius * wave);
                    _normals[i] = outward;
                }
            }
            _mesh.vertices = _vertices;
            _mesh.normals = _normals;
        }

        private static int[] BuildTriangles()
        {
            var triangles = new int[(Rings - 1) * Sides * 6];
            int t = 0;
            for (int ring = 0; ring < Rings - 1; ring++)
            {
                for (int side = 0; side < Sides; side++)
                {
                    int a = ring * Sides + side, b = ring * Sides + (side + 1) % Sides;
                    int c = a + Sides, d = b + Sides;
                    triangles[t++] = a; triangles[t++] = b; triangles[t++] = c;
                    triangles[t++] = b; triangles[t++] = d; triangles[t++] = c;
                }
            }
            return triangles;
        }

        private void BuildSplash()
        {
            var holder = new GameObject("Splash");
            holder.transform.SetParent(transform, false);
            holder.transform.SetLocalPositionAndRotation(Vector3.down * _drop, Quaternion.LookRotation(Vector3.up));
            var splash = holder.AddComponent<ParticleSystem>();
            var main = splash.main;
            main.startLifetime = new ParticleSystem.MinMaxCurve(0.15f, 0.4f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(_splashSpeed * 0.4f, _splashSpeed);
            main.startSize = new ParticleSystem.MinMaxCurve(0.003f, 0.008f);
            main.gravityModifier = 1f;
            main.maxParticles = 200;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            var emission = splash.emission;
            emission.rateOverTime = _splashRate;
            var shape = splash.shape;
            shape.shapeType = ParticleSystemShapeType.Cone;
            shape.angle = 35f;
            shape.radius = 0.012f;
            var view = holder.GetComponent<ParticleSystemRenderer>();
            view.renderMode = ParticleSystemRenderMode.Stretch;
            view.velocityScale = 0.015f;
            view.lengthScale = 1.2f;
            view.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            view.sharedMaterial = GetComponent<MeshRenderer>().sharedMaterial;
        }
    }
}
