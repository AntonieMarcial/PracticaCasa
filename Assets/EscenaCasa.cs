using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class EscenaCasa : MonoBehaviour
{
    private Material matPiso, matPared, matParedAcento, matTecho, matMadera, matMaderaOscura;
    private Material matCeramica, matVidrio, matVino, matLiquidoVino, matMetal, matPlastico;
    private Material matTela, matCortina, matCesped, matConcreto, matFollaje, matPantalla;
    private Material matQuemador, matLibro1, matLibro2;

    private AudioClip[] audiosApagadores;
    private AudioClip audioPaso, audioPuerta;
    private Mesh mallaCopa;

    [ContextMenu("Construir Casa en Editor")]
    public void ConstruirEnEditor()
    {
        LimpiarHijos();
        CrearMateriales();
        mallaCopa = CrearMallaCopa();
        ArmarExteriorYGarage();
        ColocarCocheEnGarage();
        ArmarEstructura();
        ArmarFachadaDelantera();
        ArmarMueblesYObjetos();
    }

    [ContextMenu("Limpiar Casa en Editor")]
    public void LimpiarEnEditor()
    {
        LimpiarHijos();
    }

    void LimpiarHijos()
    {
        for (int i = transform.childCount - 1; i >= 0; i--)
        {
            GameObject hijo = transform.GetChild(i).gameObject;
            if (Application.isPlaying)
                Destroy(hijo);
            else
                DestroyImmediate(hijo);
        }
    }

    void Start()
    {
        LimpiarHijos();
        ConfigurarAmbienteYPostProcesado();
        CrearMateriales();
        mallaCopa = CrearMallaCopa();
        CrearAudios();
        ArmarExteriorYGarage();
        ColocarCocheEnGarage();
        ArmarEstructura();
        ArmarFachadaDelantera();
        ArmarMueblesYObjetos();
        IniciarJugador();
    }

    void ConfigurarAmbienteYPostProcesado()
    {
        RenderSettings.ambientMode = AmbientMode.Flat;
        RenderSettings.ambientLight = new Color(0.11f, 0.13f, 0.17f);

        Light sol = FindFirstObjectByType<Light>();
        if (sol != null && sol.type == LightType.Directional)
        {
            sol.transform.rotation = Quaternion.Euler(35f, -135f, 0f);
            sol.color = new Color(1f, 0.92f, 0.80f);
            sol.intensity = 0.85f;
            sol.shadows = LightShadows.Soft;
        }

        Volume vol = FindFirstObjectByType<Volume>();
        if (vol == null)
        {
            GameObject volGo = new GameObject("PostProcesado");
            vol = volGo.AddComponent<Volume>();
            vol.isGlobal = true;
            vol.profile = ScriptableObject.CreateInstance<VolumeProfile>();
        }

        if (vol.profile != null)
        {
            if (!vol.profile.TryGet(out Bloom bloom))
                bloom = vol.profile.Add<Bloom>(true);
            bloom.intensity.Override(0.42f);
            bloom.threshold.Override(1.05f);

            if (!vol.profile.TryGet(out Tonemapping tone))
                tone = vol.profile.Add<Tonemapping>(true);
            tone.mode.Override(TonemappingMode.ACES);
        }
    }

    void CrearMateriales()
    {
        Texture2D texMaderaPiso = TexturaMadera(new Color(0.42f, 0.25f, 0.12f), new Color(0.26f, 0.14f, 0.06f), true);
        matPiso = CrearMaterialConTextura(texMaderaPiso, CrearNormalMap(texMaderaPiso, 1.8f), 0.52f, 0.0f);

        Texture2D texPared = TexturaEstuco(new Color(0.91f, 0.89f, 0.84f));
        Texture2D bumpPared = CrearNormalMap(texPared, 0.9f);
        matPared = CrearMaterialConTextura(texPared, bumpPared, 0.12f, 0.0f);

        Texture2D texAcento = TexturaEstuco(new Color(0.20f, 0.29f, 0.35f));
        matParedAcento = CrearMaterialConTextura(texAcento, bumpPared, 0.18f, 0.0f);

        matTecho = CrearMaterialConTextura(TexturaEstuco(new Color(0.96f, 0.96f, 0.96f)), null, 0.05f, 0.0f);

        Texture2D texMueble = TexturaMadera(new Color(0.36f, 0.20f, 0.09f), new Color(0.22f, 0.11f, 0.05f), false);
        matMadera = CrearMaterialConTextura(texMueble, CrearNormalMap(texMueble, 1.3f), 0.55f, 0.0f);

        Texture2D texOscura = TexturaMadera(new Color(0.15f, 0.08f, 0.04f), new Color(0.09f, 0.05f, 0.02f), false);
        matMaderaOscura = CrearMaterialConTextura(texOscura, null, 0.42f, 0.0f);

        Texture2D texConcreto = TexturaConcreto(new Color(0.54f, 0.55f, 0.57f));
        matConcreto = CrearMaterialConTextura(texConcreto, CrearNormalMap(texConcreto, 1.2f), 0.18f, 0.0f);

        matTela = CrearMaterialConTextura(TexturaTela(new Color(0.56f, 0.20f, 0.16f), new Color(0.76f, 0.70f, 0.60f)), null, 0.06f, 0.0f);
        matCortina = CrearMaterialConTextura(TexturaTela(new Color(0.84f, 0.80f, 0.73f), new Color(0.68f, 0.63f, 0.55f)), null, 0.05f, 0.0f);
        matCesped = CrearMaterialConTextura(TexturaEstuco(new Color(0.18f, 0.38f, 0.13f)), null, 0.08f, 0.0f);
        matFollaje = CrearMaterialConTextura(TexturaEstuco(new Color(0.12f, 0.32f, 0.10f)), null, 0.1f, 0.0f);

        matCeramica = CrearMaterialSolido(new Color(0.97f, 0.97f, 0.98f), 0.90f, 0.0f);
        matMetal = CrearMaterialSolido(new Color(0.78f, 0.80f, 0.83f), 0.85f, 0.88f);
        matPlastico = CrearMaterialSolido(new Color(0.94f, 0.94f, 0.94f), 0.55f, 0.0f);
        matPantalla = CrearMaterialSolido(new Color(0.05f, 0.06f, 0.08f), 0.94f, 0.1f);
        matLiquidoVino = CrearMaterialSolido(new Color(0.38f, 0.02f, 0.06f), 0.92f, 0.0f);
        matQuemador = CrearMaterialSolido(new Color(0.08f, 0.08f, 0.09f), 0.25f, 0.0f);

        matLibro1 = CrearMaterialSolido(new Color(0.15f, 0.28f, 0.48f), 0.3f, 0.0f);
        matLibro2 = CrearMaterialSolido(new Color(0.52f, 0.16f, 0.14f), 0.3f, 0.0f);

        matVidrio = CrearMaterialTransparente(new Color(0.82f, 0.94f, 1.0f, 0.28f), 0.96f);
        matVino = CrearMaterialTransparente(new Color(0.05f, 0.22f, 0.08f, 0.88f), 0.85f);
    }

    Shader ObtenerShaderBase()
    {
        return Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
    }

    Material CrearMaterialSolido(Color col, float brillo, float metalico)
    {
        Material mat = new Material(ObtenerShaderBase());
        mat.color = col;
        AjustarBrillo(mat, brillo);
        AjustarMetalico(mat, metalico);
        return mat;
    }

    Material CrearMaterialConTextura(Texture2D tex, Texture2D normalMap, float brillo, float metalico)
    {
        Material mat = new Material(ObtenerShaderBase());
        mat.mainTexture = tex;
        if (normalMap != null)
        {
            mat.EnableKeyword("_NORMALMAP");
            mat.SetTexture("_BumpMap", normalMap);
            mat.SetFloat("_BumpScale", 0.75f);
        }
        AjustarBrillo(mat, brillo);
        AjustarMetalico(mat, metalico);
        return mat;
    }

    Material CrearMaterialTransparente(Color color, float brillo)
    {
        Shader urp = Shader.Find("Universal Render Pipeline/Lit");
        Material mat;
        if (urp != null)
        {
            mat = new Material(urp);
            mat.SetFloat("_Surface", 1);
            mat.SetFloat("_Blend", 0);
            mat.SetInt("_SrcBlend", (int)BlendMode.SrcAlpha);
            mat.SetInt("_DstBlend", (int)BlendMode.OneMinusSrcAlpha);
            mat.SetInt("_ZWrite", 0);
            mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            mat.renderQueue = 3000;
        }
        else
        {
            mat = new Material(Shader.Find("Standard"));
            mat.SetFloat("_Mode", 3);
            mat.SetInt("_SrcBlend", (int)BlendMode.SrcAlpha);
            mat.SetInt("_DstBlend", (int)BlendMode.OneMinusSrcAlpha);
            mat.SetInt("_ZWrite", 0);
            mat.EnableKeyword("_ALPHABLEND_ON");
            mat.renderQueue = 3000;
        }
        mat.color = color;
        AjustarBrillo(mat, brillo);
        return mat;
    }

    void AjustarBrillo(Material m, float val)
    {
        if (m.HasProperty("_Smoothness")) m.SetFloat("_Smoothness", val);
        if (m.HasProperty("_Glossiness")) m.SetFloat("_Glossiness", val);
    }

    void AjustarMetalico(Material m, float val)
    {
        if (m.HasProperty("_Metallic")) m.SetFloat("_Metallic", val);
    }

    Texture2D TexturaMadera(Color c1, Color c2, bool tablones)
    {
        int size = 256;
        Texture2D tex = new Texture2D(size, size);
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float onda = Mathf.Sin(y * 0.15f + Mathf.PerlinNoise(x * 0.04f, y * 0.04f) * 6f) * 0.5f + 0.5f;
                float veta = onda * 0.65f + Mathf.PerlinNoise(x * 0.08f, y * 0.45f) * 0.35f;
                Color col = Color.Lerp(c1, c2, veta);
                if (tablones && (y % 32 == 0 || (x % 128 == 0 && (y / 32) % 2 == 0)))
                    col *= 0.52f;
                tex.SetPixel(x, y, col);
            }
        }
        tex.Apply();
        tex.wrapMode = TextureWrapMode.Repeat;
        return tex;
    }

    Texture2D TexturaEstuco(Color baseCol)
    {
        int size = 256;
        Texture2D tex = new Texture2D(size, size);
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float n = Mathf.PerlinNoise(x * 0.10f, y * 0.10f) * 0.06f + Mathf.PerlinNoise(x * 0.42f, y * 0.42f) * 0.04f;
                tex.SetPixel(x, y, baseCol - new Color(n, n, n, 0));
            }
        }
        tex.Apply();
        return tex;
    }

    Texture2D TexturaConcreto(Color baseCol)
    {
        int size = 256;
        Texture2D tex = new Texture2D(size, size);
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float grano = Mathf.PerlinNoise(x * 0.25f, y * 0.25f) * 0.09f;
                Color col = baseCol - new Color(grano, grano, grano, 0);
                if (x % 64 == 0 || y % 64 == 0)
                    col *= 0.78f;
                tex.SetPixel(x, y, col);
            }
        }
        tex.Apply();
        tex.wrapMode = TextureWrapMode.Repeat;
        return tex;
    }

    Texture2D TexturaTela(Color c1, Color c2)
    {
        int size = 128;
        Texture2D tex = new Texture2D(size, size);
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                bool borde = x < 10 || x > size - 10 || y < 10 || y > size - 10;
                float trama = ((x + y) % 3 == 0) ? 0.88f : 1.0f;
                tex.SetPixel(x, y, (borde ? c2 : c1) * trama);
            }
        }
        tex.Apply();
        return tex;
    }

    Texture2D CrearNormalMap(Texture2D fuente, float fuerza)
    {
        int w = fuente.width;
        int h = fuente.height;
        Texture2D normal = new Texture2D(w, h, TextureFormat.RGBA32, true);
        for (int y = 0; y < h; y++)
        {
            for (int x = 0; x < w; x++)
            {
                float izq = fuente.GetPixel((x - 1 + w) % w, y).grayscale;
                float der = fuente.GetPixel((x + 1) % w, y).grayscale;
                float aba = fuente.GetPixel(x, (y - 1 + h) % h).grayscale;
                float arr = fuente.GetPixel(x, (y + 1) % h).grayscale;
                Vector3 n = new Vector3((izq - der) * fuerza, (aba - arr) * fuerza, 1f).normalized;
                normal.SetPixel(x, y, new Color(n.x * 0.5f + 0.5f, n.y * 0.5f + 0.5f, n.z * 0.5f + 0.5f, 1f));
            }
        }
        normal.Apply();
        return normal;
    }

    Mesh CrearMallaCopa()
    {
        Vector2[] perfil = new Vector2[]
        {
            new Vector2(0.000f, 0.000f),
            new Vector2(0.036f, 0.000f),
            new Vector2(0.036f, 0.005f),
            new Vector2(0.006f, 0.012f),
            new Vector2(0.005f, 0.075f),
            new Vector2(0.012f, 0.085f),
            new Vector2(0.042f, 0.115f),
            new Vector2(0.044f, 0.145f),
            new Vector2(0.038f, 0.172f),
            new Vector2(0.035f, 0.172f),
            new Vector2(0.040f, 0.145f),
            new Vector2(0.038f, 0.118f),
            new Vector2(0.000f, 0.092f)
        };

        int segs = 24;
        int rings = perfil.Length;
        Vector3[] verts = new Vector3[rings * (segs + 1)];
        int[] tris = new int[(rings - 1) * segs * 6];

        for (int r = 0; r < rings; r++)
        {
            for (int s = 0; s <= segs; s++)
            {
                float ang = (float)s / segs * Mathf.PI * 2f;
                verts[r * (segs + 1) + s] = new Vector3(Mathf.Cos(ang) * perfil[r].x, perfil[r].y, Mathf.Sin(ang) * perfil[r].x);
            }
        }

        int idx = 0;
        for (int r = 0; r < rings - 1; r++)
        {
            for (int s = 0; s < segs; s++)
            {
                int a = r * (segs + 1) + s;
                int b = a + segs + 1;
                tris[idx++] = a;
                tris[idx++] = b;
                tris[idx++] = a + 1;
                tris[idx++] = a + 1;
                tris[idx++] = b;
                tris[idx++] = b + 1;
            }
        }

        Mesh m = new Mesh();
        m.vertices = verts;
        m.triangles = tris;
        m.RecalculateNormals();
        return m;
    }

    void CrearAudios()
    {
        audiosApagadores = new AudioClip[4];

        audiosApagadores[0] = CrearSonido("SonidoApagador1", 0.08f, (t) =>
            Mathf.Sin(2 * Mathf.PI * 1400f * t) * Mathf.Exp(-t * 55f));

        audiosApagadores[1] = CrearSonido("SonidoApagador2", 0.12f, (t) =>
            Mathf.Sin(2 * Mathf.PI * 220f * t) * Mathf.Exp(-t * 35f));

        audiosApagadores[2] = CrearSonido("SonidoApagador3", 0.18f, (t) =>
        {
            float freq = t < 0.09f ? 660f : 990f;
            return Mathf.Sin(2 * Mathf.PI * freq * t) * 0.5f * Mathf.Exp(-(t % 0.09f) * 20f);
        });

        audiosApagadores[3] = CrearSonido("SonidoApagador4", 0.16f, (t) =>
            (Mathf.Sign(Mathf.Sin(2 * Mathf.PI * 320f * t)) * 0.4f + Mathf.Sin(2 * Mathf.PI * 850f * t) * 0.4f) * Mathf.Exp(-t * 25f));

        audioPaso = CrearSonido("SonidoPaso", 0.09f, (t) =>
            Mathf.Sin(2 * Mathf.PI * 95f * t) * Mathf.Exp(-t * 45f) * 0.35f);

        audioPuerta = CrearSonido("SonidoPuerta", 0.25f, (t) =>
            Mathf.Sin(2 * Mathf.PI * (140f + t * 180f) * t) * Mathf.Exp(-t * 14f) * 0.45f);
    }

    AudioClip CrearSonido(string nombre, float duracion, System.Func<float, float> onda)
    {
        int sampleRate = 44100;
        int samples = Mathf.CeilToInt(sampleRate * duracion);
        float[] data = new float[samples];
        for (int i = 0; i < samples; i++)
        {
            float t = (float)i / sampleRate;
            data[i] = Mathf.Clamp(onda(t), -1f, 1f);
        }
        AudioClip clip = AudioClip.Create(nombre, samples, 1, sampleRate, false);
        clip.SetData(data, 0);
        return clip;
    }

    void EliminarCollider(GameObject go)
    {
        Collider c = go.GetComponent<Collider>();
        if (c == null) return;
        if (Application.isPlaying)
            Destroy(c);
        else
            DestroyImmediate(c);
    }

    void ArmarExteriorYGarage()
    {
        GameObject ext = new GameObject("ExteriorYPatio");
        ext.transform.parent = transform;

        CrearCubo("TerrenoCesped", ext.transform, new Vector3(0, -0.1f, 0), new Vector3(36f, 0.1f, 36f), matCesped);
        CrearCubo("CaminoEntrada", ext.transform, new Vector3(-3.5f, -0.03f, -8.5f), new Vector3(1.8f, 0.04f, 9f), matConcreto);

        // Garage techado al Este
        GameObject garage = new GameObject("Garage");
        garage.transform.parent = ext.transform;
        CrearCubo("PisoGarage", garage.transform, new Vector3(7.3f, -0.02f, -1.5f), new Vector3(4.4f, 0.06f, 8.5f), matConcreto);
        CrearCubo("AccesoVehicular", garage.transform, new Vector3(7.3f, -0.03f, -9.2f), new Vector3(3.6f, 0.04f, 7.5f), matConcreto);
        CrearCubo("TechoGarage", garage.transform, new Vector3(7.3f, 2.85f, -0.2f), new Vector3(4.6f, 0.18f, 7.6f), matTecho);
        CrearCubo("PilarGarage1", garage.transform, new Vector3(9.4f, 1.42f, -3.8f), new Vector3(0.25f, 2.85f, 0.25f), matPared);
        CrearCubo("PilarGarage2", garage.transform, new Vector3(9.4f, 1.42f, 3.4f), new Vector3(0.25f, 2.85f, 0.25f), matPared);

        // Patio trasero Norte
        CrearCubo("TerrazaPatio", ext.transform, new Vector3(0f, -0.02f, 6.2f), new Vector3(9.6f, 0.06f, 4.2f), matMaderaOscura);
        Vector3 posMesaPatio = new Vector3(1.5f, 0f, 6.2f);
        CrearCilindro("MesaPatio", ext.transform, posMesaPatio + new Vector3(0, 0.74f, 0), new Vector3(1.3f, 0.03f, 1.3f), matCeramica);
        CrearCilindro("PedestalPatio", ext.transform, posMesaPatio + new Vector3(0, 0.37f, 0), new Vector3(0.14f, 0.37f, 0.14f), matMetal);
        CrearSilla(ext.transform, posMesaPatio + new Vector3(-0.85f, 0, 0), 90f);
        CrearSilla(ext.transform, posMesaPatio + new Vector3(0.85f, 0, 0), -90f);
        CrearSilla(ext.transform, posMesaPatio + new Vector3(0, 0, -0.85f), 0f);
        CrearSilla(ext.transform, posMesaPatio + new Vector3(0, 0, 0.85f), 180f);

        // Barda perimetral
        CrearCubo("BardaNorte", ext.transform, new Vector3(0, 1.1f, 14f), new Vector3(28f, 2.2f, 0.25f), matPared);
        CrearCubo("BardaSurIzq", ext.transform, new Vector3(-8.5f, 1.1f, -13f), new Vector3(11f, 2.2f, 0.25f), matPared);
        CrearCubo("BardaSurDer", ext.transform, new Vector3(11.5f, 1.1f, -13f), new Vector3(5f, 2.2f, 0.25f), matPared);
        CrearCubo("BardaEste", ext.transform, new Vector3(14f, 1.1f, 0.5f), new Vector3(0.25f, 2.2f, 27f), matPared);
        CrearCubo("BardaOeste", ext.transform, new Vector3(-14f, 1.1f, 0.5f), new Vector3(0.25f, 2.2f, 27f), matPared);

        CrearArbol(ext.transform, new Vector3(-8.5f, 0, 8.5f));
        CrearArbol(ext.transform, new Vector3(8.5f, 0, 9.5f));
        CrearArbol(ext.transform, new Vector3(-9.5f, 0, -6.5f));
    }

    void ColocarCocheEnGarage()
    {
        GameObject prefabCoche = Resources.Load<GameObject>("Beetle");
        if (prefabCoche != null)
        {
            GameObject coche = Instantiate(prefabCoche, transform);
            coche.name = "VW_New_Beetle";
            coche.transform.localPosition = new Vector3(7.3f, 0.76f, -1.5f);
            coche.transform.localRotation = Quaternion.Euler(-90f, 0f, 0f);
            coche.transform.localScale = Vector3.one;

            BoxCollider col = coche.AddComponent<BoxCollider>();
            col.center = Vector3.zero;
            col.size = new Vector3(1.75f, 4.10f, 1.50f);
        }
    }

    void CrearArbol(Transform parent, Vector3 pos)
    {
        GameObject arbol = new GameObject("Arbol");
        arbol.transform.parent = parent;
        arbol.transform.localPosition = pos;
        CrearCilindro("Tronco", arbol.transform, new Vector3(0, 1.1f, 0), new Vector3(0.35f, 1.1f, 0.35f), matMaderaOscura);
        CrearEsfera("Copa1", arbol.transform, new Vector3(0, 2.6f, 0), new Vector3(2.4f, 2.0f, 2.4f), matFollaje);
        CrearEsfera("Copa2", arbol.transform, new Vector3(0.6f, 2.3f, 0.4f), new Vector3(1.7f, 1.5f, 1.7f), matFollaje);
    }

    void ArmarEstructura()
    {
        GameObject casa = new GameObject("Casa");
        casa.transform.parent = transform;

        CrearCubo("Piso", casa.transform, new Vector3(0, -0.05f, 0), new Vector3(10.2f, 0.1f, 8.2f), matPiso);
        CrearCubo("Techo", casa.transform, new Vector3(0, 3.1f, 0), new Vector3(10.6f, 0.22f, 8.6f), matTecho);

        ConstruirMuroXConVentana("ParedNorte", casa.transform, 4f, -5f, 5f, -2.3f, 2.2f, matParedAcento);
        ConstruirFachadaSurConPuertaYVentanas("ParedSur", casa.transform, -4f, -5f, 5f, -3.5f, 1.1f, matPared);
        ConstruirMuroZConVentana("ParedEste", casa.transform, 5f, -4f, 4f, 1.5f, 2.0f, matPared);
        ConstruirMuroZConVentana("ParedOeste", casa.transform, -5f, -4f, 4f, 1.5f, 2.0f, matPared);
        ConstruirMuroZConPuerta("MuroDivisor", casa.transform, 0.8f, -4f, 4f, 0f, 1.1f, matPared);

        CrearCubo("ZocloNorte", casa.transform, new Vector3(0, 0.06f, 3.88f), new Vector3(9.8f, 0.12f, 0.04f), matMaderaOscura);
        CrearCubo("ZocloEste", casa.transform, new Vector3(4.88f, 0.06f, 0), new Vector3(0.04f, 0.12f, 7.8f), matMaderaOscura);
        CrearCubo("ZocloOeste", casa.transform, new Vector3(-4.88f, 0.06f, 0), new Vector3(0.04f, 0.12f, 7.8f), matMaderaOscura);

        Light luzComedor = CrearLuz("LuzComedor", casa.transform, new Vector3(-2.3f, 2.65f, 1.5f), new Color(1f, 0.88f, 0.72f), 11f, 11f, true, out Renderer focoComedor);
        Light luzSala = CrearLuz("LuzSala", casa.transform, new Vector3(-2.3f, 2.65f, -2.0f), new Color(1f, 0.82f, 0.62f), 10f, 10f, false, out Renderer focoSala);
        Light luzCocina = CrearLuz("LuzCocina", casa.transform, new Vector3(2.9f, 2.65f, 1.8f), new Color(0.90f, 0.96f, 1f), 11f, 11f, true, out Renderer focoCocina);
        Light luzEstudio = CrearLuz("LuzEstudio", casa.transform, new Vector3(2.9f, 2.65f, -2.0f), new Color(0.86f, 0.92f, 1f), 10f, 10f, false, out Renderer focoEstudio);

        AudioClip c0 = audiosApagadores != null ? audiosApagadores[0] : null;
        AudioClip c1 = audiosApagadores != null ? audiosApagadores[1] : null;
        AudioClip c2 = audiosApagadores != null ? audiosApagadores[2] : null;
        AudioClip c3 = audiosApagadores != null ? audiosApagadores[3] : null;

        CrearApagador("ApagadorComedor", casa.transform, new Vector3(-0.3f, 1.3f, 3.87f), Vector3.zero, luzComedor, focoComedor, c0);
        CrearApagador("ApagadorSala", casa.transform, new Vector3(-4.87f, 1.3f, -1.2f), new Vector3(0, 90, 0), luzSala, focoSala, c1);
        CrearApagador("ApagadorCocina", casa.transform, new Vector3(0.93f, 1.3f, 1.2f), new Vector3(0, 90, 0), luzCocina, focoCocina, c2);
        CrearApagador("ApagadorEstudio", casa.transform, new Vector3(0.93f, 1.3f, -1.2f), new Vector3(0, 90, 0), luzEstudio, focoEstudio, c3);
    }

    void ConstruirFachadaSurConPuertaYVentanas(string nombre, Transform parent, float zFijo, float xMin, float xMax, float xPuerta, float anchoP, Material matMuro)
    {
        GameObject g = new GameObject(nombre);
        g.transform.parent = parent;

        float altoMuro = 3.05f;
        float altoP = 2.15f;
        float grosor = 0.24f;

        float xIzqP = xPuerta - anchoP * 0.5f;
        float xDerP = xPuerta + anchoP * 0.5f;

        if (xIzqP > xMin)
            CrearCubo("MuroIzqPuerta", g.transform, new Vector3((xMin + xIzqP) * 0.5f, altoMuro * 0.5f, zFijo), new Vector3(xIzqP - xMin, altoMuro, grosor), matMuro);

        float altoDintelP = altoMuro - altoP;
        CrearCubo("DintelPuerta", g.transform, new Vector3(xPuerta, altoP + altoDintelP * 0.5f, zFijo), new Vector3(anchoP, altoDintelP, grosor), matMuro);
        CrearCubo("JambaIzq", g.transform, new Vector3(xIzqP + 0.03f, altoP * 0.5f, zFijo), new Vector3(0.06f, altoP, grosor + 0.04f), matMaderaOscura);
        CrearCubo("JambaDer", g.transform, new Vector3(xDerP - 0.03f, altoP * 0.5f, zFijo), new Vector3(0.06f, altoP, grosor + 0.04f), matMaderaOscura);
        CrearCubo("Cabezal", g.transform, new Vector3(xPuerta, altoP - 0.03f, zFijo), new Vector3(anchoP, 0.06f, grosor + 0.04f), matMaderaOscura);

        GameObject bisagra = new GameObject("Bisagra");
        bisagra.transform.parent = g.transform;
        bisagra.transform.localPosition = new Vector3(xIzqP + 0.06f, 0f, zFijo);

        float anchoHoja = anchoP - 0.12f;
        GameObject hoja = CrearCubo("HojaPuerta", bisagra.transform, new Vector3(anchoHoja * 0.5f, (altoP - 0.06f) * 0.5f, 0f), new Vector3(anchoHoja, altoP - 0.06f, 0.06f), matMadera);
        GameObject manija = CrearCubo("Manija", hoja.transform, new Vector3(0.38f, -0.05f, 0f), new Vector3(0.12f, 0.04f, 2.2f), matMetal);
        EliminarCollider(manija);

        PuertaInteractiva p = hoja.AddComponent<PuertaInteractiva>();
        p.bisagra = bisagra.transform;
        p.sonidoPuerta = audioPuerta;

        float xV1 = -1.1f;
        float anchoV1 = 1.9f;
        float xIzqV1 = xV1 - anchoV1 * 0.5f;
        float xDerV1 = xV1 + anchoV1 * 0.5f;
        CrearCubo("PilarEntrePuertaYV1", g.transform, new Vector3((xDerP + xIzqV1) * 0.5f, altoMuro * 0.5f, zFijo), new Vector3(xIzqV1 - xDerP, altoMuro, grosor), matMuro);
        AgregarVentanaFrontal(g.transform, "VentanaFrontalSala", zFijo, xV1, anchoV1, 0.85f, 1.55f, grosor, matMuro);

        float xV2 = 2.9f;
        float anchoV2 = 2.1f;
        float xIzqV2 = xV2 - anchoV2 * 0.5f;
        float xDerV2 = xV2 + anchoV2 * 0.5f;
        CrearCubo("PilarCentralFachada", g.transform, new Vector3((xDerV1 + xIzqV2) * 0.5f, altoMuro * 0.5f, zFijo), new Vector3(xIzqV2 - xDerV1, altoMuro, grosor), matMuro);
        AgregarVentanaFrontal(g.transform, "VentanaFrontalEstudio", zFijo, xV2, anchoV2, 0.85f, 1.55f, grosor, matMuro);

        if (xMax > xDerV2)
            CrearCubo("MuroDerFachada", g.transform, new Vector3((xDerV2 + xMax) * 0.5f, altoMuro * 0.5f, zFijo), new Vector3(xMax - xDerV2, altoMuro, grosor), matMuro);
    }

    void AgregarVentanaFrontal(Transform parent, string nombre, float zFijo, float xCentro, float anchoV, float yBaseV, float altoV, float grosor, Material matMuro)
    {
        float altoMuro = 3.05f;
        float yCentroV = yBaseV + altoV * 0.5f;
        float xIzqV = xCentro - anchoV * 0.5f;
        float xDerV = xCentro + anchoV * 0.5f;

        CrearCubo(nombre + "_Antepecho", parent, new Vector3(xCentro, yBaseV * 0.5f, zFijo), new Vector3(anchoV, yBaseV, grosor), matMuro);
        float altoSup = altoMuro - (yBaseV + altoV);
        CrearCubo(nombre + "_Dintel", parent, new Vector3(xCentro, yBaseV + altoV + altoSup * 0.5f, zFijo), new Vector3(anchoV, altoSup, grosor), matMuro);

        CrearCubo(nombre + "_Repisa", parent, new Vector3(xCentro, yBaseV + 0.02f, zFijo - 0.05f), new Vector3(anchoV + 0.14f, 0.06f, grosor + 0.14f), matMaderaOscura);
        CrearCubo(nombre + "_MarcoSup", parent, new Vector3(xCentro, yBaseV + altoV - 0.03f, zFijo), new Vector3(anchoV, 0.06f, grosor + 0.04f), matMaderaOscura);
        CrearCubo(nombre + "_MarcoIzq", parent, new Vector3(xIzqV + 0.03f, yCentroV, zFijo), new Vector3(0.06f, altoV, grosor + 0.04f), matMaderaOscura);
        CrearCubo(nombre + "_MarcoDer", parent, new Vector3(xDerV - 0.03f, yCentroV, zFijo), new Vector3(0.06f, altoV, grosor + 0.04f), matMaderaOscura);
        CrearCubo(nombre + "_Parteluz", parent, new Vector3(xCentro, yCentroV, zFijo), new Vector3(0.05f, altoV, 0.08f), matMaderaOscura);

        GameObject cristal = CrearCubo(nombre + "_Cristal", parent, new Vector3(xCentro, yCentroV, zFijo), new Vector3(anchoV - 0.06f, altoV - 0.06f, 0.02f), matVidrio);
        EliminarCollider(cristal);
    }

    void ArmarFachadaDelantera()
    {
        GameObject fachada = new GameObject("FachadaDelantera");
        fachada.transform.parent = transform;

        CrearCubo("EscalonEntrada", fachada.transform, new Vector3(-3.5f, 0.04f, -4.45f), new Vector3(1.9f, 0.08f, 0.85f), matConcreto);
        CrearCubo("TechoPortico", fachada.transform, new Vector3(-3.5f, 2.52f, -4.75f), new Vector3(2.2f, 0.14f, 1.55f), matMaderaOscura);
        CrearCubo("MolduraPortico", fachada.transform, new Vector3(-3.5f, 2.61f, -4.75f), new Vector3(2.3f, 0.06f, 1.65f), matTecho);
        CrearCubo("ColumnaPorticoIzq", fachada.transform, new Vector3(-4.45f, 1.26f, -5.38f), new Vector3(0.18f, 2.52f, 0.18f), matConcreto);
        CrearCubo("ColumnaPorticoDer", fachada.transform, new Vector3(-2.55f, 1.26f, -5.38f), new Vector3(0.18f, 2.52f, 0.18f), matConcreto);

        Material matFocoExt = CrearMaterialSolido(new Color(1f, 0.93f, 0.78f), 0.95f, 0f);
        matFocoExt.EnableKeyword("_EMISSION");
        matFocoExt.SetColor("_EmissionColor", new Color(1f, 0.85f, 0.60f) * 2.2f);
        GameObject plafon = CrearCilindro("PlafonPortico", fachada.transform, new Vector3(-3.5f, 2.43f, -4.75f), new Vector3(0.24f, 0.03f, 0.24f), matFocoExt);
        EliminarCollider(plafon);

        GameObject luzPorticoObj = new GameObject("LuzPortico");
        luzPorticoObj.transform.parent = fachada.transform;
        luzPorticoObj.transform.localPosition = new Vector3(-3.5f, 2.30f, -4.75f);
        Light luzPortico = luzPorticoObj.AddComponent<Light>();
        luzPortico.type = LightType.Point;
        luzPortico.color = new Color(1f, 0.86f, 0.65f);
        luzPortico.intensity = 7.5f;
        luzPortico.range = 8.5f;

        CrearCubo("ZocaloFrontalIzq", fachada.transform, new Vector3(-4.52f, 0.25f, -4.14f), new Vector3(0.95f, 0.50f, 0.06f), matConcreto);
        CrearCubo("ZocaloFrontalDer", fachada.transform, new Vector3(0.98f, 0.25f, -4.14f), new Vector3(8.05f, 0.50f, 0.06f), matConcreto);

        CrearCubo("BaseJardinera", fachada.transform, new Vector3(-0.9f, 0.22f, -4.55f), new Vector3(2.4f, 0.44f, 0.65f), matConcreto);
        CrearCubo("TierraJardinera", fachada.transform, new Vector3(-0.9f, 0.42f, -4.55f), new Vector3(2.24f, 0.05f, 0.50f), matMaderaOscura);
        CrearEsfera("ArbustoJardinera1", fachada.transform, new Vector3(-1.65f, 0.62f, -4.55f), new Vector3(0.62f, 0.48f, 0.52f), matFollaje);
        CrearEsfera("ArbustoJardinera2", fachada.transform, new Vector3(-0.90f, 0.68f, -4.55f), new Vector3(0.72f, 0.58f, 0.56f), matFollaje);
        CrearEsfera("ArbustoJardinera3", fachada.transform, new Vector3(-0.15f, 0.60f, -4.55f), new Vector3(0.58f, 0.46f, 0.50f), matFollaje);

        CrearMacetaConPlanta(fachada.transform, new Vector3(-4.65f, 0f, -5.85f));
        CrearMacetaConPlanta(fachada.transform, new Vector3(-2.35f, 0f, -5.85f));

        Vector3 posBanca = new Vector3(2.9f, 0f, -4.65f);
        CrearCubo("AsientoBanca", fachada.transform, posBanca + new Vector3(0, 0.44f, 0), new Vector3(1.55f, 0.06f, 0.48f), matMadera);
        CrearCubo("RespaldoBanca", fachada.transform, posBanca + new Vector3(0, 0.72f, 0.20f), new Vector3(1.55f, 0.34f, 0.05f), matMadera);
        CrearCubo("PataBancaIzq", fachada.transform, posBanca + new Vector3(-0.68f, 0.36f, 0), new Vector3(0.08f, 0.72f, 0.44f), matMetal);
        CrearCubo("PataBancaDer", fachada.transform, posBanca + new Vector3(0.68f, 0.36f, 0), new Vector3(0.08f, 0.72f, 0.44f), matMetal);

        CrearCubo("PosteBuzon", fachada.transform, new Vector3(-2.35f, 0.55f, -7.8f), new Vector3(0.08f, 1.10f, 0.08f), matMetal);
        CrearCubo("CajaBuzon", fachada.transform, new Vector3(-2.35f, 1.15f, -7.8f), new Vector3(0.24f, 0.22f, 0.38f), matParedAcento);
        CrearCilindro("TechoBuzon", fachada.transform, new Vector3(-2.35f, 1.26f, -7.8f), new Vector3(0.24f, 0.19f, 0.24f), matParedAcento);

        GameObject plafonGarage = CrearCilindro("PlafonGarage", fachada.transform, new Vector3(7.3f, 2.74f, -1.2f), new Vector3(0.32f, 0.03f, 0.32f), matFocoExt);
        EliminarCollider(plafonGarage);
        GameObject luzGarageObj = new GameObject("LuzGarage");
        luzGarageObj.transform.parent = fachada.transform;
        luzGarageObj.transform.localPosition = new Vector3(7.3f, 2.55f, -1.2f);
        Light luzGarage = luzGarageObj.AddComponent<Light>();
        luzGarage.type = LightType.Point;
        luzGarage.color = new Color(0.95f, 0.97f, 1f);
        luzGarage.intensity = 9f;
        luzGarage.range = 10f;
    }

    void CrearMacetaConPlanta(Transform parent, Vector3 pos)
    {
        CrearCilindro("Maceta", parent, pos + new Vector3(0, 0.22f, 0), new Vector3(0.42f, 0.22f, 0.42f), matCeramica);
        CrearEsfera("PlantaMaceta", parent, pos + new Vector3(0, 0.56f, 0), new Vector3(0.56f, 0.48f, 0.56f), matFollaje);
    }

    void ConstruirMuroXConVentana(string nombre, Transform parent, float zFijo, float xMin, float xMax, float xVentana, float anchoV, Material matMuro)
    {
        GameObject g = new GameObject(nombre);
        g.transform.parent = parent;

        float altoMuro = 3.05f;
        float grosor = 0.24f;
        float yBaseV = 0.95f;
        float altoV = 1.45f;

        float xIzqV = xVentana - anchoV * 0.5f;
        float xDerV = xVentana + anchoV * 0.5f;

        if (xIzqV > xMin)
            CrearCubo("MuroIzq", g.transform, new Vector3((xMin + xIzqV) * 0.5f, altoMuro * 0.5f, zFijo), new Vector3(xIzqV - xMin, altoMuro, grosor), matMuro);
        if (xMax > xDerV)
            CrearCubo("MuroDer", g.transform, new Vector3((xDerV + xMax) * 0.5f, altoMuro * 0.5f, zFijo), new Vector3(xMax - xDerV, altoMuro, grosor), matMuro);

        CrearCubo("Antepecho", g.transform, new Vector3(xVentana, yBaseV * 0.5f, zFijo), new Vector3(anchoV, yBaseV, grosor), matMuro);
        float altoSup = altoMuro - (yBaseV + altoV);
        CrearCubo("Dintel", g.transform, new Vector3(xVentana, yBaseV + altoV + altoSup * 0.5f, zFijo), new Vector3(anchoV, altoSup, grosor), matMuro);

        float yCentroV = yBaseV + altoV * 0.5f;
        CrearCubo("MarcoInf", g.transform, new Vector3(xVentana, yBaseV + 0.03f, zFijo), new Vector3(anchoV, 0.06f, grosor + 0.03f), matMaderaOscura);
        CrearCubo("MarcoSup", g.transform, new Vector3(xVentana, yBaseV + altoV - 0.03f, zFijo), new Vector3(anchoV, 0.06f, grosor + 0.03f), matMaderaOscura);
        CrearCubo("MarcoIzq", g.transform, new Vector3(xIzqV + 0.03f, yCentroV, zFijo), new Vector3(0.06f, altoV, grosor + 0.03f), matMaderaOscura);
        CrearCubo("MarcoDer", g.transform, new Vector3(xDerV - 0.03f, yCentroV, zFijo), new Vector3(0.06f, altoV, grosor + 0.03f), matMaderaOscura);
        CrearCubo("Divisor", g.transform, new Vector3(xVentana, yCentroV, zFijo), new Vector3(0.04f, altoV, 0.06f), matMaderaOscura);

        float zCortina = zFijo - 0.16f;
        GameObject cortinaIzq = CrearCubo("CortinaIzq", g.transform, new Vector3(xIzqV + 0.16f, yCentroV - 0.08f, zCortina), new Vector3(0.34f, altoV + 0.35f, 0.04f), matCortina);
        EliminarCollider(cortinaIzq);
        GameObject cortinaDer = CrearCubo("CortinaDer", g.transform, new Vector3(xDerV - 0.16f, yCentroV - 0.08f, zCortina), new Vector3(0.34f, altoV + 0.35f, 0.04f), matCortina);
        EliminarCollider(cortinaDer);

        GameObject cristal = CrearCubo("Cristal", g.transform, new Vector3(xVentana, yCentroV, zFijo), new Vector3(anchoV - 0.06f, altoV - 0.06f, 0.02f), matVidrio);
        EliminarCollider(cristal);
    }

    void ConstruirMuroZConVentana(string nombre, Transform parent, float xFijo, float zMin, float zMax, float zVentana, float anchoV, Material matMuro)
    {
        GameObject g = new GameObject(nombre);
        g.transform.parent = parent;

        float altoMuro = 3.05f;
        float grosor = 0.24f;
        float yBaseV = 0.95f;
        float altoV = 1.45f;

        float zIzqV = zVentana - anchoV * 0.5f;
        float zDerV = zVentana + anchoV * 0.5f;

        if (zIzqV > zMin)
            CrearCubo("MuroSur", g.transform, new Vector3(xFijo, altoMuro * 0.5f, (zMin + zIzqV) * 0.5f), new Vector3(grosor, altoMuro, zIzqV - zMin), matMuro);
        if (zMax > zDerV)
            CrearCubo("MuroNorte", g.transform, new Vector3(xFijo, altoMuro * 0.5f, (zDerV + zMax) * 0.5f), new Vector3(grosor, altoMuro, zMax - zDerV), matMuro);

        CrearCubo("Antepecho", g.transform, new Vector3(xFijo, yBaseV * 0.5f, zVentana), new Vector3(grosor, yBaseV, anchoV), matMuro);
        float altoSup = altoMuro - (yBaseV + altoV);
        CrearCubo("Dintel", g.transform, new Vector3(xFijo, yBaseV + altoV + altoSup * 0.5f, zVentana), new Vector3(grosor, altoSup, anchoV), matMuro);

        float yCentroV = yBaseV + altoV * 0.5f;
        CrearCubo("MarcoInf", g.transform, new Vector3(xFijo, yBaseV + 0.03f, zVentana), new Vector3(grosor + 0.03f, 0.06f, anchoV), matMaderaOscura);
        CrearCubo("MarcoSup", g.transform, new Vector3(xFijo, yBaseV + altoV - 0.03f, zVentana), new Vector3(grosor + 0.03f, 0.06f, anchoV), matMaderaOscura);
        CrearCubo("MarcoIzq", g.transform, new Vector3(xFijo, yCentroV, zIzqV + 0.03f), new Vector3(grosor + 0.03f, altoV, 0.06f), matMaderaOscura);
        CrearCubo("MarcoDer", g.transform, new Vector3(xFijo, yCentroV, zDerV - 0.03f), new Vector3(grosor + 0.03f, altoV, 0.06f), matMaderaOscura);
        CrearCubo("Divisor", g.transform, new Vector3(xFijo, yCentroV, zVentana), new Vector3(0.06f, altoV, 0.04f), matMaderaOscura);

        float xCortina = xFijo > 0 ? xFijo - 0.16f : xFijo + 0.16f;
        GameObject cortinaSur = CrearCubo("CortinaSur", g.transform, new Vector3(xCortina, yCentroV - 0.08f, zIzqV + 0.15f), new Vector3(0.04f, altoV + 0.35f, 0.32f), matCortina);
        EliminarCollider(cortinaSur);
        GameObject cortinaNorte = CrearCubo("CortinaNorte", g.transform, new Vector3(xCortina, yCentroV - 0.08f, zDerV - 0.15f), new Vector3(0.04f, altoV + 0.35f, 0.32f), matCortina);
        EliminarCollider(cortinaNorte);

        GameObject cristal = CrearCubo("Cristal", g.transform, new Vector3(xFijo, yCentroV, zVentana), new Vector3(0.02f, altoV - 0.06f, anchoV - 0.06f), matVidrio);
        EliminarCollider(cristal);
    }

    void ConstruirMuroZConPuerta(string nombre, Transform parent, float xFijo, float zMin, float zMax, float zPuerta, float anchoP, Material matMuro)
    {
        GameObject g = new GameObject(nombre);
        g.transform.parent = parent;

        float altoMuro = 3.05f;
        float altoP = 2.15f;
        float grosor = 0.24f;

        float zIzqP = zPuerta - anchoP * 0.5f;
        float zDerP = zPuerta + anchoP * 0.5f;

        if (zIzqP > zMin)
            CrearCubo("MuroSur", g.transform, new Vector3(xFijo, altoMuro * 0.5f, (zMin + zIzqP) * 0.5f), new Vector3(grosor, altoMuro, zIzqP - zMin), matMuro);
        if (zMax > zDerP)
            CrearCubo("MuroNorte", g.transform, new Vector3(xFijo, altoMuro * 0.5f, (zDerP + zMax) * 0.5f), new Vector3(grosor, altoMuro, zMax - zDerP), matMuro);

        float altoDintel = altoMuro - altoP;
        CrearCubo("Dintel", g.transform, new Vector3(xFijo, altoP + altoDintel * 0.5f, zPuerta), new Vector3(grosor, altoDintel, anchoP), matMuro);

        CrearCubo("JambaSur", g.transform, new Vector3(xFijo, altoP * 0.5f, zIzqP + 0.03f), new Vector3(grosor + 0.03f, altoP, 0.06f), matMaderaOscura);
        CrearCubo("JambaNorte", g.transform, new Vector3(xFijo, altoP * 0.5f, zDerP - 0.03f), new Vector3(grosor + 0.03f, altoP, 0.06f), matMaderaOscura);
        CrearCubo("Cabezal", g.transform, new Vector3(xFijo, altoP - 0.03f, zPuerta), new Vector3(grosor + 0.03f, 0.06f, anchoP), matMaderaOscura);

        GameObject bisagra = new GameObject("Bisagra");
        bisagra.transform.parent = g.transform;
        bisagra.transform.localPosition = new Vector3(xFijo, 0f, zIzqP + 0.06f);

        float anchoHoja = anchoP - 0.12f;
        GameObject hoja = CrearCubo("HojaPuerta", bisagra.transform, new Vector3(0f, (altoP - 0.06f) * 0.5f, anchoHoja * 0.5f), new Vector3(0.06f, altoP - 0.06f, anchoHoja), matMadera);

        GameObject manija = CrearCubo("Manija", hoja.transform, new Vector3(0f, -0.05f, 0.38f), new Vector3(2.2f, 0.04f, 0.12f), matMetal);
        EliminarCollider(manija);

        PuertaInteractiva p = hoja.AddComponent<PuertaInteractiva>();
        p.bisagra = bisagra.transform;
        p.sonidoPuerta = audioPuerta;
    }

    Light CrearLuz(string nombre, Transform parent, Vector3 pos, Color color, float intensidad, float rango, bool conSombras, out Renderer focoRenderer)
    {
        GameObject cable = CrearCilindro(nombre + "_Cable", parent, pos + new Vector3(0, 0.25f, 0), new Vector3(0.015f, 0.2f, 0.015f), matMaderaOscura);
        EliminarCollider(cable);

        GameObject pantalla = CrearCilindro(nombre + "_Pantalla", parent, pos + new Vector3(0, 0.08f, 0), new Vector3(0.38f, 0.07f, 0.38f), matMaderaOscura);
        EliminarCollider(pantalla);

        Material matFocoIndividual = CrearMaterialSolido(new Color(1f, 0.95f, 0.82f), 0.9f, 0.0f);
        matFocoIndividual.EnableKeyword("_EMISSION");
        matFocoIndividual.SetColor("_EmissionColor", color * 2.4f);

        GameObject foco = CrearEsfera(nombre + "_Foco", parent, pos + new Vector3(0, 0.02f, 0), new Vector3(0.14f, 0.14f, 0.14f), matFocoIndividual);
        EliminarCollider(foco);
        focoRenderer = foco.GetComponent<Renderer>();

        GameObject go = new GameObject(nombre);
        go.transform.parent = parent;
        go.transform.localPosition = pos - new Vector3(0, 0.12f, 0);
        Light l = go.AddComponent<Light>();
        l.type = LightType.Point;
        l.color = color;
        l.intensity = intensidad;
        l.range = rango;
        l.shadows = conSombras ? LightShadows.Soft : LightShadows.None;
        return l;
    }

    void CrearApagador(string nombre, Transform parent, Vector3 pos, Vector3 rot, Light luz, Renderer focoRenderer, AudioClip clip)
    {
        GameObject placa = CrearCubo(nombre, parent, pos, new Vector3(0.16f, 0.24f, 0.05f), matPlastico);
        placa.transform.localEulerAngles = rot;

        GameObject tecla = CrearCubo("Tecla", placa.transform, new Vector3(0, 0, -0.4f), new Vector3(0.35f, 0.45f, 0.5f), matMetal);
        EliminarCollider(tecla);

        BoxCollider col = placa.GetComponent<BoxCollider>();
        col.size = new Vector3(1.8f, 1.6f, 2.5f);

        ApagadorLuz apagador = placa.AddComponent<ApagadorLuz>();
        apagador.luz = luz;
        apagador.focoRenderer = focoRenderer;
        apagador.sonido = clip;
        apagador.tecla = tecla.transform;
    }

    void ArmarMueblesYObjetos()
    {
        GameObject muebles = new GameObject("Muebles");
        muebles.transform.parent = transform;

        GameObject alfombra = CrearCubo("AlfombraComedor", muebles.transform, new Vector3(-2.3f, 0.005f, 1.6f), new Vector3(3.1f, 0.01f, 2.3f), matTela);
        EliminarCollider(alfombra);

        Vector3 posMesa = new Vector3(-2.3f, 0f, 1.6f);
        CrearCubo("Mesa", muebles.transform, posMesa + new Vector3(0, 0.78f, 0), new Vector3(2.2f, 0.08f, 1.2f), matMadera);
        CrearCubo("Pata1", muebles.transform, posMesa + new Vector3(-0.95f, 0.39f, -0.48f), new Vector3(0.1f, 0.78f, 0.1f), matMaderaOscura);
        CrearCubo("Pata2", muebles.transform, posMesa + new Vector3(0.95f, 0.39f, -0.48f), new Vector3(0.1f, 0.78f, 0.1f), matMaderaOscura);
        CrearCubo("Pata3", muebles.transform, posMesa + new Vector3(-0.95f, 0.39f, 0.48f), new Vector3(0.1f, 0.78f, 0.1f), matMaderaOscura);
        CrearCubo("Pata4", muebles.transform, posMesa + new Vector3(0.95f, 0.39f, 0.48f), new Vector3(0.1f, 0.78f, 0.1f), matMaderaOscura);

        CrearSilla(muebles.transform, posMesa + new Vector3(-0.55f, 0, -0.85f), 0f);
        CrearSilla(muebles.transform, posMesa + new Vector3(0.55f, 0, -0.85f), 0f);
        CrearSilla(muebles.transform, posMesa + new Vector3(-0.55f, 0, 0.85f), 180f);
        CrearSilla(muebles.transform, posMesa + new Vector3(0.55f, 0, 0.85f), 180f);

        float altoMesa = 0.82f;
        CrearPlato(muebles.transform, posMesa + new Vector3(-0.55f, altoMesa, -0.35f));
        CrearPlato(muebles.transform, posMesa + new Vector3(0.55f, altoMesa, -0.35f));
        CrearPlato(muebles.transform, posMesa + new Vector3(-0.55f, altoMesa, 0.35f));
        CrearPlato(muebles.transform, posMesa + new Vector3(0.55f, altoMesa, 0.35f));

        CrearCopa(muebles.transform, posMesa + new Vector3(-0.32f, altoMesa, -0.22f));
        CrearCopa(muebles.transform, posMesa + new Vector3(0.78f, altoMesa, -0.22f));
        CrearCopa(muebles.transform, posMesa + new Vector3(-0.78f, altoMesa, 0.22f));
        CrearCopa(muebles.transform, posMesa + new Vector3(0.32f, altoMesa, 0.22f));

        CrearVaso(muebles.transform, posMesa + new Vector3(-0.22f, altoMesa, -0.38f));
        CrearVaso(muebles.transform, posMesa + new Vector3(0.88f, altoMesa, -0.38f));
        CrearVaso(muebles.transform, posMesa + new Vector3(-0.88f, altoMesa, 0.38f));
        CrearVaso(muebles.transform, posMesa + new Vector3(0.22f, altoMesa, 0.38f));

        CrearBotella(muebles.transform, posMesa + new Vector3(-0.10f, altoMesa, 0.02f));
        CrearBotella(muebles.transform, posMesa + new Vector3(0.12f, altoMesa, -0.05f));

        Vector3 posSofa = new Vector3(0.22f, 0f, -2.0f);
        CrearCubo("SofaBase", muebles.transform, posSofa + new Vector3(0, 0.22f, 0), new Vector3(0.85f, 0.44f, 2.1f), matTela);
        CrearCubo("SofaRespaldo", muebles.transform, posSofa + new Vector3(0.32f, 0.62f, 0), new Vector3(0.22f, 0.55f, 2.1f), matTela);
        CrearCubo("SofaBrazo1", muebles.transform, posSofa + new Vector3(0, 0.42f, -0.97f), new Vector3(0.85f, 0.35f, 0.16f), matMaderaOscura);
        CrearCubo("SofaBrazo2", muebles.transform, posSofa + new Vector3(0, 0.42f, 0.97f), new Vector3(0.85f, 0.35f, 0.16f), matMaderaOscura);

        CrearCubo("MesaCentro", muebles.transform, new Vector3(-1.35f, 0.20f, -2.0f), new Vector3(0.60f, 0.40f, 1.15f), matMadera);
        CrearCubo("MuebleTV", muebles.transform, new Vector3(-4.55f, 0.28f, -2.0f), new Vector3(0.55f, 0.56f, 1.8f), matMaderaOscura);
        CrearCubo("PantallaTV", muebles.transform, new Vector3(-4.62f, 1.15f, -2.0f), new Vector3(0.08f, 0.85f, 1.5f), matPantalla);

        Vector3 posBarra = new Vector3(3.1f, 0f, 2.0f);
        CrearCubo("BarraCocina", muebles.transform, posBarra + new Vector3(0, 0.45f, 0), new Vector3(1.6f, 0.9f, 0.75f), matMadera);
        CrearCubo("CubiertaBarra", muebles.transform, posBarra + new Vector3(0, 0.91f, 0), new Vector3(1.66f, 0.04f, 0.81f), matCeramica);
        CrearBotella(muebles.transform, posBarra + new Vector3(-0.3f, 0.93f, 0f));
        CrearCopa(muebles.transform, posBarra + new Vector3(0.1f, 0.93f, 0.1f));
        CrearPlato(muebles.transform, posBarra + new Vector3(0.45f, 0.93f, 0f));

        CrearCubo("CuerpoEstufa", muebles.transform, new Vector3(2.6f, 0.45f, 3.52f), new Vector3(0.85f, 0.90f, 0.72f), matMetal);
        CrearCubo("PuertaHorno", muebles.transform, new Vector3(2.6f, 0.40f, 3.15f), new Vector3(0.72f, 0.52f, 0.03f), matPantalla);
        CrearCilindro("Quemador1", muebles.transform, new Vector3(2.42f, 0.91f, 3.38f), new Vector3(0.18f, 0.015f, 0.18f), matQuemador);
        CrearCilindro("Quemador2", muebles.transform, new Vector3(2.78f, 0.91f, 3.38f), new Vector3(0.18f, 0.015f, 0.18f), matQuemador);
        CrearCilindro("Quemador3", muebles.transform, new Vector3(2.42f, 0.91f, 3.68f), new Vector3(0.18f, 0.015f, 0.18f), matQuemador);
        CrearCilindro("Quemador4", muebles.transform, new Vector3(2.78f, 0.91f, 3.68f), new Vector3(0.18f, 0.015f, 0.18f), matQuemador);
        CrearCubo("CampanaExtractora", muebles.transform, new Vector3(2.6f, 2.25f, 3.55f), new Vector3(0.90f, 0.25f, 0.65f), matMetal);
        CrearCubo("DuctoCampana", muebles.transform, new Vector3(2.6f, 2.70f, 3.70f), new Vector3(0.32f, 0.70f, 0.30f), matMetal);

        CrearCubo("GabineteTarja", muebles.transform, new Vector3(3.55f, 0.45f, 3.52f), new Vector3(0.95f, 0.90f, 0.72f), matMadera);
        CrearCubo("TarjaAcero", muebles.transform, new Vector3(3.55f, 0.91f, 3.52f), new Vector3(0.65f, 0.03f, 0.48f), matMetal);
        CrearCilindro("LlaveAgua", muebles.transform, new Vector3(3.55f, 1.04f, 3.74f), new Vector3(0.03f, 0.12f, 0.03f), matMetal);

        CrearCubo("Refrigerador", muebles.transform, new Vector3(4.42f, 0.95f, 3.45f), new Vector3(0.75f, 1.9f, 0.78f), matMetal);

        Vector3 posEsc = new Vector3(3.6f, 0f, -2.5f);
        CrearCubo("Escritorio", muebles.transform, posEsc + new Vector3(0, 0.74f, 0), new Vector3(1.55f, 0.06f, 0.78f), matMadera);
        CrearCubo("SoporteEsc1", muebles.transform, posEsc + new Vector3(-0.70f, 0.37f, 0), new Vector3(0.08f, 0.74f, 0.72f), matMaderaOscura);
        CrearCubo("SoporteEsc2", muebles.transform, posEsc + new Vector3(0.70f, 0.37f, 0), new Vector3(0.08f, 0.74f, 0.72f), matMaderaOscura);
        CrearSilla(muebles.transform, posEsc + new Vector3(0, 0, 0.65f), 180f);

        CrearCubo("BaseMonitor", muebles.transform, posEsc + new Vector3(0, 0.79f, -0.18f), new Vector3(0.24f, 0.02f, 0.18f), matMetal);
        CrearCubo("CuelloMonitor", muebles.transform, posEsc + new Vector3(0, 0.88f, -0.22f), new Vector3(0.06f, 0.18f, 0.05f), matMetal);
        CrearCubo("Monitor", muebles.transform, posEsc + new Vector3(0, 1.06f, -0.18f), new Vector3(0.72f, 0.42f, 0.04f), matPantalla);
        CrearCubo("Teclado", muebles.transform, posEsc + new Vector3(0, 0.78f, 0.12f), new Vector3(0.44f, 0.02f, 0.15f), matPlastico);
        CrearCubo("Mouse", muebles.transform, posEsc + new Vector3(0.32f, 0.78f, 0.12f), new Vector3(0.07f, 0.025f, 0.11f), matPlastico);

        CrearCubo("Libro1", muebles.transform, posEsc + new Vector3(-0.52f, 0.79f, -0.05f), new Vector3(0.22f, 0.04f, 0.28f), matLibro1);
        CrearCubo("Libro2", muebles.transform, posEsc + new Vector3(-0.50f, 0.83f, -0.04f), new Vector3(0.20f, 0.04f, 0.26f), matLibro2);
        CrearCubo("Libro3", muebles.transform, posEsc + new Vector3(-0.51f, 0.87f, -0.05f), new Vector3(0.19f, 0.035f, 0.25f), matCeramica);
    }

    void CrearSilla(Transform parent, Vector3 pos, float rotY)
    {
        GameObject silla = new GameObject("Silla");
        silla.transform.parent = parent;
        silla.transform.localPosition = pos;
        silla.transform.localEulerAngles = new Vector3(0, rotY, 0);

        CrearCubo("Asiento", silla.transform, new Vector3(0, 0.45f, 0), new Vector3(0.45f, 0.05f, 0.45f), matTela);
        CrearCubo("Respaldo", silla.transform, new Vector3(0, 0.72f, -0.2f), new Vector3(0.45f, 0.5f, 0.05f), matMadera);
        CrearCubo("P1", silla.transform, new Vector3(-0.18f, 0.225f, -0.18f), new Vector3(0.05f, 0.45f, 0.05f), matMaderaOscura);
        CrearCubo("P2", silla.transform, new Vector3(0.18f, 0.225f, -0.18f), new Vector3(0.05f, 0.45f, 0.05f), matMaderaOscura);
        CrearCubo("P3", silla.transform, new Vector3(-0.18f, 0.225f, 0.18f), new Vector3(0.05f, 0.45f, 0.05f), matMaderaOscura);
        CrearCubo("P4", silla.transform, new Vector3(0.18f, 0.225f, 0.18f), new Vector3(0.05f, 0.45f, 0.05f), matMaderaOscura);
    }

    void CrearPlato(Transform parent, Vector3 pos)
    {
        GameObject plato = CrearCilindro("Plato", parent, pos + new Vector3(0, 0.01f, 0), new Vector3(0.26f, 0.01f, 0.26f), matCeramica);
        GameObject fondo = CrearCilindro("FondoPlato", plato.transform, new Vector3(0, 0.6f, 0), new Vector3(0.65f, 0.6f, 0.65f), matCeramica);
        EliminarCollider(fondo);
    }

    void CrearVaso(Transform parent, Vector3 pos)
    {
        CrearCilindro("Vaso", parent, pos + new Vector3(0, 0.055f, 0), new Vector3(0.075f, 0.055f, 0.075f), matVidrio);
    }

    void CrearCopa(Transform parent, Vector3 pos)
    {
        GameObject copa = new GameObject("Copa");
        copa.transform.parent = parent;
        copa.transform.localPosition = pos;

        GameObject cristalCopa = new GameObject("CristalCopa");
        cristalCopa.transform.parent = copa.transform;
        cristalCopa.transform.localPosition = Vector3.zero;
        cristalCopa.AddComponent<MeshFilter>().mesh = mallaCopa;
        cristalCopa.AddComponent<MeshRenderer>().material = matVidrio;

        GameObject vino = CrearCilindro("Vino", copa.transform, new Vector3(0, 0.122f, 0), new Vector3(0.072f, 0.016f, 0.072f), matLiquidoVino);
        EliminarCollider(vino);
    }

    void CrearBotella(Transform parent, Vector3 pos)
    {
        GameObject botella = new GameObject("Botella");
        botella.transform.parent = parent;
        botella.transform.localPosition = pos;

        CrearCilindro("Cuerpo", botella.transform, new Vector3(0, 0.10f, 0), new Vector3(0.085f, 0.10f, 0.085f), matVino);
        CrearEsfera("Hombro", botella.transform, new Vector3(0, 0.20f, 0), new Vector3(0.084f, 0.05f, 0.084f), matVino);
        CrearCilindro("Cuello", botella.transform, new Vector3(0, 0.255f, 0), new Vector3(0.028f, 0.055f, 0.028f), matVino);

        Material matTapa = CrearMaterialSolido(new Color(0.55f, 0.08f, 0.12f), 0.5f, 0f);
        CrearCilindro("Tapa", botella.transform, new Vector3(0, 0.305f, 0), new Vector3(0.030f, 0.015f, 0.030f), matTapa);
    }

    void IniciarJugador()
    {
        if (Camera.main != null)
            Camera.main.gameObject.SetActive(false);

        GameObject jugador = new GameObject("Jugador");
        jugador.transform.position = new Vector3(-3.5f, 1.0f, -7.2f);

        CharacterController cc = jugador.AddComponent<CharacterController>();
        cc.height = 1.75f;
        cc.radius = 0.28f;
        cc.stepOffset = 0.35f;
        cc.center = Vector3.zero;

        AudioSource audio = jugador.AddComponent<AudioSource>();
        audio.playOnAwake = false;

        GameObject camObj = new GameObject("Camara");
        camObj.transform.parent = jugador.transform;
        camObj.transform.localPosition = new Vector3(0, 0.65f, 0);
        Camera cam = camObj.AddComponent<Camera>();
        cam.nearClipPlane = 0.1f;
        cam.allowHDR = true;
        camObj.AddComponent<AudioListener>();
        camObj.tag = "MainCamera";

        ControlJugador ctrl = jugador.AddComponent<ControlJugador>();
        ctrl.camara = camObj.transform;
        ctrl.sonidoPaso = audioPaso;
    }

    GameObject CrearCubo(string nombre, Transform parent, Vector3 pos, Vector3 escala, Material mat)
    {
        GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = nombre;
        go.transform.parent = parent;
        go.transform.localPosition = pos;
        go.transform.localScale = escala;
        go.GetComponent<Renderer>().material = mat;
        return go;
    }

    GameObject CrearCilindro(string nombre, Transform parent, Vector3 pos, Vector3 escala, Material mat)
    {
        GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        go.name = nombre;
        go.transform.parent = parent;
        go.transform.localPosition = pos;
        go.transform.localScale = escala;
        go.GetComponent<Renderer>().material = mat;
        return go;
    }

    GameObject CrearEsfera(string nombre, Transform parent, Vector3 pos, Vector3 escala, Material mat)
    {
        GameObject go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        go.name = nombre;
        go.transform.parent = parent;
        go.transform.localPosition = pos;
        go.transform.localScale = escala;
        go.GetComponent<Renderer>().material = mat;
        return go;
    }
}

public class ApagadorLuz : MonoBehaviour
{
    public Light luz;
    public Renderer focoRenderer;
    public AudioClip sonido;
    public Transform tecla;
    private AudioSource audioSource;
    private bool encendido = true;
    private Color colorEmisionOriginal;

    void Start()
    {
        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 0.7f;

        if (focoRenderer != null && focoRenderer.material.HasProperty("_EmissionColor"))
            colorEmisionOriginal = focoRenderer.material.GetColor("_EmissionColor");
    }

    public void CambiarEstado()
    {
        encendido = !encendido;
        if (luz != null)
            luz.enabled = encendido;

        if (focoRenderer != null)
            focoRenderer.material.SetColor("_EmissionColor", encendido ? colorEmisionOriginal : Color.black);

        if (tecla != null)
            tecla.localEulerAngles = new Vector3(encendido ? -15f : 15f, 0, 0);

        if (sonido != null && audioSource != null)
            audioSource.PlayOneShot(sonido);
    }
}

public class PuertaInteractiva : MonoBehaviour
{
    public Transform bisagra;
    public AudioClip sonidoPuerta;
    private AudioSource audioSource;
    private bool abierta = false;
    private float anguloObjetivo = 0f;
    private float anguloActual = 0f;

    void Start()
    {
        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 0.7f;
    }

    void Update()
    {
        if (bisagra != null && Mathf.Abs(anguloActual - anguloObjetivo) > 0.1f)
        {
            anguloActual = Mathf.Lerp(anguloActual, anguloObjetivo, Time.deltaTime * 7f);
            bisagra.localEulerAngles = new Vector3(0, anguloActual, 0);
        }
    }

    public void AlternarPuerta()
    {
        abierta = !abierta;
        anguloObjetivo = abierta ? 88f : 0f;
        if (sonidoPuerta != null && audioSource != null)
            audioSource.PlayOneShot(sonidoPuerta);
    }
}

public class ControlJugador : MonoBehaviour
{
    public Transform camara;
    public AudioClip sonidoPaso;
    public float velocidadCaminar = 4.8f;
    public float velocidadCorrer = 8.0f;
    public float sensibilidad = 2.2f;

    private CharacterController controller;
    private AudioSource audioSource;
    private float rotX = 0f;
    private float rotY = 0f;
    private float velY = 0f;
    private float tiempoPaso = 0f;
    private ApagadorLuz apagadorActual;
    private PuertaInteractiva puertaActual;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        audioSource = GetComponent<AudioSource>();
        rotY = transform.eulerAngles.y;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
        else if (Input.GetMouseButtonDown(0) && Cursor.lockState != CursorLockMode.Locked)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        if (Cursor.lockState == CursorLockMode.Locked)
        {
            float mouseX = Input.GetAxis("Mouse X") * sensibilidad;
            float mouseY = Input.GetAxis("Mouse Y") * sensibilidad;

            rotY += mouseX;
            rotX = Mathf.Clamp(rotX - mouseY, -85f, 85f);

            transform.rotation = Quaternion.Euler(0f, rotY, 0f);
            camara.localRotation = Quaternion.Euler(rotX, 0f, 0f);
        }

        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");

        float teclaH = (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow) ? 1f : 0f)
                     - (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow) ? 1f : 0f);
        float teclaV = (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow) ? 1f : 0f)
                     - (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow) ? 1f : 0f);

        float inputX = Mathf.Abs(teclaH) > 0.01f ? teclaH : h;
        float inputZ = Mathf.Abs(teclaV) > 0.01f ? teclaV : v;

        Vector3 frentePlano = Vector3.ProjectOnPlane(camara.forward, Vector3.up).normalized;
        Vector3 derechaPlano = Vector3.ProjectOnPlane(camara.right, Vector3.up).normalized;
        Vector3 direccion = (frentePlano * inputZ + derechaPlano * inputX);
        if (direccion.sqrMagnitude > 1f)
            direccion.Normalize();

        float velActual = Input.GetKey(KeyCode.LeftShift) ? velocidadCorrer : velocidadCaminar;
        Vector3 movimientoHorizontal = direccion * velActual;

        if (controller.isGrounded && velY < 0f)
            velY = -2f;
        if (controller.isGrounded && Input.GetKeyDown(KeyCode.Space))
            velY = 4.6f;

        velY += Physics.gravity.y * Time.deltaTime;

        controller.Move((movimientoHorizontal + Vector3.up * velY) * Time.deltaTime);

        if (controller.isGrounded && movimientoHorizontal.magnitude > 0.35f)
        {
            tiempoPaso += Time.deltaTime * (Input.GetKey(KeyCode.LeftShift) ? 1.45f : 1f);
            if (tiempoPaso >= 0.42f)
            {
                tiempoPaso = 0f;
                if (sonidoPaso != null) audioSource.PlayOneShot(sonidoPaso);
            }
        }
        else
        {
            tiempoPaso = 0.25f;
        }

        apagadorActual = null;
        puertaActual = null;
        Ray ray = new Ray(camara.position, camara.forward);
        if (Physics.Raycast(ray, out RaycastHit hit, 3.5f))
        {
            apagadorActual = hit.collider.GetComponent<ApagadorLuz>();
            puertaActual = hit.collider.GetComponent<PuertaInteractiva>();

            if (Input.GetKeyDown(KeyCode.E) || Input.GetMouseButtonDown(0))
            {
                if (apagadorActual != null) apagadorActual.CambiarEstado();
                else if (puertaActual != null) puertaActual.AlternarPuerta();
            }
        }
    }

    void OnGUI()
    {
        float cx = Screen.width * 0.5f;
        float cy = Screen.height * 0.5f;
        bool interactuable = apagadorActual != null || puertaActual != null;
        GUI.color = interactuable ? Color.green : Color.white;
        GUI.Box(new Rect(cx - 3, cy - 3, 6, 6), "");

        if (interactuable)
        {
            GUIStyle estilo = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleCenter,
                fontSize = 16,
                fontStyle = FontStyle.Bold
            };
            string texto = apagadorActual != null ? "[E] o Clic: Encender / Apagar luz" : "[E] o Clic: Abrir / Cerrar puerta";
            GUI.Label(new Rect(cx - 160, cy + 15, 320, 30), texto, estilo);
        }
    }
}