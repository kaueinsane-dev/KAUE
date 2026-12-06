using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// FASE 1 - Arquivo 3: Casa abandonada, construída por código em runtime,
/// só com primitivas (Cube / Cylinder). Leve para celular, sem modelos externos.
/// 
/// PLANTA - casa de 18 x 12 m, pé-direito de 3 m por andar:
/// TÉRREO (y = 0):
///   Sala ......... oeste, x -9 a -2, z -6 a 2
///   Cozinha ...... leste, x 3 a 9, z -6 a 2
///   Corredor ..... centro, x -2 a 3, z -6 a 6, liga tudo
///   Quarto 1 ..... x -2 a 3, z 2 a 6 (atrás do corredor)
///   Banheiro ..... x -9 a -2, z 2 a 6
///   Porta de entrada ao sul, em x 0, z 6
/// ANDAR DE CIMA (y = 3):
///   Quarto 2 ..... lado oeste, com escada no lado leste
/// SÓTÃO (y = 6): cômodo único com caixas, escada no lado oeste
/// PORÃO (y = -3): cômodo único com caixas, escada no lado oeste do térreo
/// 
/// Portas abrem com E no PC (Door.cs) e com o botão INTERAGIR no celular.
/// Sem criaturas, sem jumpscare, sem sustos, sem finais.
/// Compatível com Unity 2022.3 LTS. Depende só de Door.cs e BatteryPickup.cs.
/// </summary>
public class HouseBuilder : MonoBehaviour
{
    [Header("Altura dos pisos")]
    public float groundY = 0f;
    public float upperY = 3f;
    public float atticY = 6f;
    public float basementY = -3f;

    [Header("Som de porta rangendo - Fase 2, Arquivo 3")]
    public AudioClip doorCreakSound;

    private Dictionary<string, Material> materials = new Dictionary<string, Material>();
    private int batteryIndex = 0;

    private void Start()
    {
        BuildHouse();
    }

    // ================= MATERIAIS =================

    // O shader "Standard" NÃO entra no APK se nenhum material do projeto
    // o referencia no Editor — e aqui todos os materiais são criados em
    // runtime. Sem ele, Shader.Find("Standard") devolve null e a casa
    // inteira fica invisível (tela preta no celular). Por isso o fallback:
    // tenta Standard, depois "Legacy Shaders/Diffuse" (que sempre entra
    // no build), e por último o shader do material padrão de um cubo.
    private static Shader cachedShader;
    public static Shader GetSafeShader()
    {
        if (cachedShader != null) return cachedShader;
        cachedShader = Shader.Find("Standard");
        if (cachedShader == null) cachedShader = Shader.Find("Legacy Shaders/Diffuse");
        if (cachedShader == null)
        {
            GameObject tmp = GameObject.CreatePrimitive(PrimitiveType.Cube);
            cachedShader = tmp.GetComponent<Renderer>().sharedMaterial.shader;
            GameObject.Destroy(tmp);
        }
        return cachedShader;
    }

    private Material Mat(string name, Color color, float metallic = 0f, float smoothness = 0.4f)
    {
        if (materials.ContainsKey(name)) return materials[name];
        Material m = new Material(GetSafeShader());
        m.name = name;
        m.color = color;
        m.SetFloat("_Metallic", metallic);
        m.SetFloat("_Glossiness", smoothness);
        materials[name] = m;
        return m;
    }

    // ================= PRIMITIVAS =================

    private GameObject Box(string name, Vector3 pos, Vector3 size, Material mat, Transform parent)
    {
        GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = name;
        go.transform.SetParent(parent);
        go.transform.localPosition = pos;
        go.transform.localScale = size;
        go.transform.localRotation = Quaternion.identity;
        Renderer r = go.GetComponent<Renderer>();
        if (r != null && mat != null) r.material = mat;
        return go;
    }

    private GameObject BoxWorld(string name, Vector3 pos, Vector3 size, Material mat)
    {
        GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = name;
        go.transform.SetParent(transform);
        go.transform.position = pos;
        go.transform.localScale = size;
        go.transform.localRotation = Quaternion.identity;
        Renderer r = go.GetComponent<Renderer>();
        if (r != null && mat != null) r.material = mat;
        return go;
    }

    private void Wall(Vector3 pos, Vector3 size)
    {
        BoxWorld("Parede", pos, size, Mat("parede", new Color(0.32f, 0.30f, 0.28f)));
    }

    private void FloorSlab(Vector3 center, Vector3 size, Material mat, string name)
    {
        BoxWorld(name, center, size, mat);
    }

    private void AddLight(Vector3 pos, Color color, float intensity, float range)
    {
        GameObject go = new GameObject("LuzFraca");
        go.transform.SetParent(transform);
        go.transform.position = pos;
        Light l = go.AddComponent<Light>();
        l.type = LightType.Point;
        l.color = color;
        l.intensity = intensity;
        l.range = range;
    }

    // ================= CASA =================

    private void BuildHouse()
    {
        // Fase 4: casa mais escura e assustadora, com neblina mais densa.
        // Luz ambiente 0.12 (era 0.04): escuro de terror, mas dá pra ver.
        RenderSettings.ambientLight = new Color(0.12f, 0.12f, 0.13f);
        RenderSettings.fog = true;
        RenderSettings.fogColor = new Color(0.02f, 0.02f, 0.03f);
        RenderSettings.fogDensity = 0.02f;

        Material floorWood = Mat("madeira", new Color(0.35f, 0.24f, 0.14f), 0f, 0.3f);
        Material floorDark = Mat("pisoEscuro", new Color(0.20f, 0.20f, 0.22f));

        BuildBasement(floorDark);
        BuildGroundFloor(floorWood);
        BuildUpperFloor(floorWood);
        BuildAttic(floorWood);
        BuildStairs();
        BuildDoors();
        BuildFurniture();
        BuildLights();
        BuildBatteryPickups();
        BuildKeyPickups();
        BuildNotes();
        BuildPlayerSpawn();
    }

    private void BuildPlayerSpawn()
    {
        // Ponto de nascimento do Kaue: na entrada, virado para dentro da casa.
        // No Unity, arraste o Player para cá, ou coloque o Player em (0, 0, 4.5).
        GameObject spawn = new GameObject("PlayerSpawn");
        spawn.transform.SetParent(transform);
        spawn.transform.position = new Vector3(0f, 0.1f, 4.5f);
        spawn.transform.rotation = Quaternion.Euler(0f, 180f, 0f);
    }

    private void BuildBasement(Material floorMat)
    {
        // PORÃO: cômodo único, piso em y = -3, teto em y = 0.
        FloorSlab(new Vector3(0f, basementY - 0.1f, 0f), new Vector3(18f, 0.2f, 12f), floorMat, "PisoPorao");
        Wall(new Vector3(0f, -1.5f, -6f), new Vector3(18.4f, 3f, 0.2f));
        Wall(new Vector3(0f, -1.5f, 6f), new Vector3(18.4f, 3f, 0.2f));
        Wall(new Vector3(-9f, -1.5f, 0f), new Vector3(0.2f, 3f, 12f));
        Wall(new Vector3(9f, -1.5f, 0f), new Vector3(0.2f, 3f, 12f));
        // Caixas empilhadas no porão.
        BoxWorld("CaixaPorao1", new Vector3(5f, -2.5f, -4f), new Vector3(1f, 1f, 1f), Mat("caixa", new Color(0.4f, 0.32f, 0.2f)));
        BoxWorld("CaixaPorao2", new Vector3(5f, -1.5f, -4f), new Vector3(0.8f, 1f, 0.8f), Mat("caixa", new Color(0.4f, 0.32f, 0.2f)));
        BoxWorld("CaixaPorao3", new Vector3(-5f, -2.5f, 4f), new Vector3(1.2f, 1f, 1f), Mat("caixa", new Color(0.4f, 0.32f, 0.2f)));
    }

    private void BuildGroundFloor(Material floorMat)
    {
        // Piso térreo em lajes, deixando o vão da escada do porão (x -8 a -6, z 3 a 6).
        FloorSlab(new Vector3(-4.5f, -0.1f, -3f), new Vector3(9f, 0.2f, 6f), floorMat, "PisoTerreo_A");
        FloorSlab(new Vector3(4.5f, -0.1f, -3f), new Vector3(9f, 0.2f, 6f), floorMat, "PisoTerreo_B");
        FloorSlab(new Vector3(-3f, -0.1f, 3f), new Vector3(6f, 0.2f, 6f), floorMat, "PisoTerreo_C");
        FloorSlab(new Vector3(-8.5f, -0.1f, 3f), new Vector3(1f, 0.2f, 6f), floorMat, "PisoTerreo_D");
        FloorSlab(new Vector3(4.5f, -0.1f, 3f), new Vector3(9f, 0.2f, 6f), floorMat, "PisoTerreo_E");

        // Paredes externas do térreo (y 0 a 3).
        Wall(new Vector3(0f, 1.5f, -6f), new Vector3(18.4f, 3f, 0.2f)); // norte
        // Sul (z = 6) com vão da porta de entrada em x -0.6 a 0.6.
        Wall(new Vector3(-4.8f, 1.5f, 6f), new Vector3(8.4f, 3f, 0.2f));
        Wall(new Vector3(4.8f, 1.5f, 6f), new Vector3(8.4f, 3f, 0.2f));
        Wall(new Vector3(0f, 2.6f, 6f), new Vector3(1.2f, 0.8f, 0.2f)); // verga da porta
        Wall(new Vector3(-9f, 1.5f, 0f), new Vector3(0.2f, 3f, 12f)); // oeste
        Wall(new Vector3(9f, 1.5f, 0f), new Vector3(0.2f, 3f, 12f)); // leste

        // Paredes internas do térreo, com vãos de porta.
        // x = -2, z -6 a 2, vão em z = -2 (sala / corredor).
        Wall(new Vector3(-2f, 1.5f, -4.5f), new Vector3(0.2f, 3f, 3f));
        Wall(new Vector3(-2f, 1.5f, 0.5f), new Vector3(0.2f, 3f, 3f));
        Wall(new Vector3(-2f, 2.6f, -2f), new Vector3(0.2f, 0.8f, 1.2f));
        // x = 3, z -2 a 6, vão em z = 2 (cozinha / quarto 1).
        Wall(new Vector3(3f, 1.5f, -0.5f), new Vector3(0.2f, 3f, 3f));
        Wall(new Vector3(3f, 1.5f, 3.5f), new Vector3(0.2f, 3f, 3f));
        Wall(new Vector3(3f, 2.6f, 2f), new Vector3(0.2f, 0.8f, 1.2f));
        // z = 2, x -2 a 3, vão em x = 0 (quarto 1 / banheiro e corredor).
        Wall(new Vector3(-1.25f, 1.5f, 2f), new Vector3(1.5f, 3f, 0.2f));
        Wall(new Vector3(1.75f, 1.5f, 2f), new Vector3(2.5f, 3f, 0.2f));
        Wall(new Vector3(0f, 2.6f, 2f), new Vector3(1.2f, 0.8f, 0.2f));
        // Fase 2: parede do banheiro em z = 2, x -9 a -2, com vão em x = -5.5.
        // Sem ela, o banheiro ficava aberto para a sala e a porta trancada não faria sentido.
        Wall(new Vector3(-7.55f, 1.5f, 2f), new Vector3(2.9f, 3f, 0.2f));
        Wall(new Vector3(-3.45f, 1.5f, 2f), new Vector3(2.9f, 3f, 0.2f));
        Wall(new Vector3(-5.5f, 2.6f, 2f), new Vector3(1.2f, 0.8f, 0.2f));

        // Janelas escuras nas paredes externas (Fase 1: sem vidro, só o vão escuro).
        BoxWorld("JanelaSala", new Vector3(-9f, 1.8f, -3f), new Vector3(0.1f, 1.2f, 1.6f), Mat("janela", new Color(0.05f, 0.08f, 0.12f)));
        BoxWorld("JanelaCozinha", new Vector3(9f, 1.8f, -3f), new Vector3(0.1f, 1.2f, 1.6f), Mat("janela", new Color(0.05f, 0.08f, 0.12f)));
    }

    private void BuildUpperFloor(Material floorMat)
    {
        // Piso do andar de cima (y = 3), com vão da escada em x 6 a 8, z -6 a -2.
        FloorSlab(new Vector3(-4.5f, 2.9f, 0f), new Vector3(9f, 0.2f, 12f), floorMat, "PisoAndar_A");
        FloorSlab(new Vector3(3f, 2.9f, 0f), new Vector3(6f, 0.2f, 12f), floorMat, "PisoAndar_B");
        FloorSlab(new Vector3(7.5f, 2.9f, 2f), new Vector3(3f, 0.2f, 8f), floorMat, "PisoAndar_C");
        FloorSlab(new Vector3(8.5f, 2.9f, -4f), new Vector3(1f, 0.2f, 4f), floorMat, "PisoAndar_D");

        // Paredes externas do andar de cima (y 3 a 6).
        Wall(new Vector3(0f, 4.5f, -6f), new Vector3(18.4f, 3f, 0.2f));
        Wall(new Vector3(0f, 4.5f, 6f), new Vector3(18.4f, 3f, 0.2f));
        Wall(new Vector3(-9f, 4.5f, 0f), new Vector3(0.2f, 3f, 12f));
        Wall(new Vector3(9f, 4.5f, 0f), new Vector3(0.2f, 3f, 12f));
        // Parede interna do quarto 2: x = 0, z -6 a 0, vão em z = -3.
        Wall(new Vector3(0f, 4.5f, -5f), new Vector3(0.2f, 3f, 2f));
        Wall(new Vector3(0f, 4.5f, -1f), new Vector3(0.2f, 3f, 2f));
        Wall(new Vector3(0f, 5.6f, -3f), new Vector3(0.2f, 0.8f, 1.2f));
    }

    private void BuildAttic(Material floorMat)
    {
        // SÓTÃO: piso em y = 6, com vão da escada em x -7 a -5, z -6 a -2.
        FloorSlab(new Vector3(2f, 5.9f, 0f), new Vector3(14f, 0.2f, 12f), floorMat, "PisoSotao_A");
        FloorSlab(new Vector3(-7f, 5.9f, 2f), new Vector3(4f, 0.2f, 8f), floorMat, "PisoSotao_B");
        FloorSlab(new Vector3(-8f, 5.9f, -4f), new Vector3(2f, 0.2f, 4f), floorMat, "PisoSotao_C");
        // Teto / telhado do sótão.
        FloorSlab(new Vector3(0f, 9.1f, 0f), new Vector3(18.4f, 0.2f, 12.4f), Mat("telhado", new Color(0.18f, 0.15f, 0.14f)), "TetoSotao");

        // Paredes do sótão (y 6 a 9).
        Wall(new Vector3(0f, 7.5f, -6f), new Vector3(18.4f, 3f, 0.2f));
        Wall(new Vector3(0f, 7.5f, 6f), new Vector3(18.4f, 3f, 0.2f));
        Wall(new Vector3(-9f, 7.5f, 0f), new Vector3(0.2f, 3f, 12f));
        Wall(new Vector3(9f, 7.5f, 0f), new Vector3(0.2f, 3f, 12f));
        // Caixas no sótão.
        BoxWorld("CaixaSotao1", new Vector3(4f, 6.5f, 3f), new Vector3(1f, 1f, 1f), Mat("caixa", new Color(0.4f, 0.32f, 0.2f)));
        BoxWorld("CaixaSotao2", new Vector3(-3f, 6.5f, -4f), new Vector3(1.2f, 1f, 0.9f), Mat("caixa", new Color(0.4f, 0.32f, 0.2f)));
    }

    private void BuildStairs()
    {
        Material stepMat = Mat("degrau", new Color(0.30f, 0.22f, 0.14f));
        // Térreo -> andar de cima: x 7, sobe em +Z, de z = -6 para z = -2.
        BuildStairRun(new Vector3(7f, 0f, -5.8f), Vector3.forward, 12, 0.25f, 0.32f, 1.8f, stepMat);
        // Térreo -> porão: x -7, desce em +Z, de z = 3 para z = 6, y 0 até -3.
        BuildStairRunDown(new Vector3(-7f, 0f, 3.2f), Vector3.forward, 12, 0.25f, 0.25f, 1.8f, stepMat);
        // Andar de cima -> sótão: x -6, sobe em +Z, de z = -6 para z = -2.
        BuildStairRun(new Vector3(-6f, 3f, -5.8f), Vector3.forward, 12, 0.25f, 0.32f, 1.8f, stepMat);
    }

    private void BuildStairRun(Vector3 start, Vector3 dir, int steps, float stepH, float stepD, float width, Material mat)
    {
        for (int i = 0; i < steps; i++)
        {
            Vector3 pos = start + dir * (stepD * i);
            pos.y = start.y + stepH * i + stepH / 2f;
            Vector3 size = dir.z != 0f
                ? new Vector3(width, stepH, stepD + 0.05f)
                : new Vector3(stepD + 0.05f, stepH, width);
            BoxWorld("Degrau_" + i, pos, size, mat);
        }
    }

    private void BuildStairRunDown(Vector3 start, Vector3 dir, int steps, float stepH, float stepD, float width, Material mat)
    {
        for (int i = 0; i < steps; i++)
        {
            Vector3 pos = start + dir * (stepD * i);
            pos.y = start.y - stepH * i - stepH / 2f;
            Vector3 size = new Vector3(width, stepH, stepD + 0.05f);
            BoxWorld("DegrauPorao_" + i, pos, size, mat);
        }
    }

    private void BuildDoors()
    {
        // Todas abrem com Interagir na Fase 1, sem chave.
        // Porta de entrada (sul), sala, cozinha, quarto 1 e quarto 2.
        CreateDoor(new Vector3(0f, 0f, 6f), 0f, "PortaEntrada");
        CreateDoor(new Vector3(-2f, 0f, -2f), 90f, "PortaSala");
        CreateDoor(new Vector3(3f, 0f, 2f), 90f, "PortaCozinha");
        CreateDoor(new Vector3(0f, 3f, -3f), 90f, "PortaQuarto2");
        CreateDoor(new Vector3(0f, 0f, 2f), 0f, "PortaQuarto1");
        // Fase 2, Arquivo 3: porta errada de exemplo. Ao abrir a PortaQuarto2,
        // dá um susto (som + tela tremendo). Para mudar qual porta é a errada,
        // marque isWrongDoor em outra porta no Inspector ou aqui no código.
        SetWrongDoor("PortaQuarto2");

        // Fase 2: portas trancadas.
        // Porão: no topo da escada do porão, em x -7, z 2.9.
        CreateLockedDoor(new Vector3(-7f, 0f, 2.9f), 0f, "PortaPorao", "chave_porao", "Chave do Porão");
        // Sótão: na base da escada do sótão, no andar de cima, em x -6, z -5.9.
        CreateLockedDoor(new Vector3(-6f, 3f, -5.9f), 0f, "PortaSotao", "chave_sotao", "Chave do Sótão");
        // Banheiro: na parede nova do banheiro, em x -5.5, z 2.
        CreateLockedDoor(new Vector3(-5.5f, 0f, 2f), 0f, "PortaBanheiro", "chave_banheiro", "Chave do Banheiro");
    }

    private void CreateLockedDoor(Vector3 pos, float rotY, string name, string keyId, string keyName)
    {
        CreateDoor(pos, rotY, name);
        GameObject doorRoot = transform.Find(name) != null ? transform.Find(name).gameObject : null;
        if (doorRoot == null) return;
        Door door = doorRoot.GetComponentInChildren<Door>();
        if (door != null)
        {
            door.isLocked = true;
            door.requiredKeyId = keyId;
            door.requiredKeyName = keyName;
        }
    }

    private void SetWrongDoor(string name)
    {
        Transform doorRoot = transform.Find(name);
        if (doorRoot == null) return;
        Door door = doorRoot.GetComponentInChildren<Door>();
        if (door != null)
        {
            door.isWrongDoor = true;
        }
    }

    private void CreateDoor(Vector3 pos, float rotY, string name)
    {
        Material wood = Mat("porta", new Color(0.28f, 0.18f, 0.10f));
        GameObject root = new GameObject(name);
        root.transform.SetParent(transform);
        root.transform.position = pos;
        root.transform.rotation = Quaternion.Euler(0f, rotY, 0f);

        // Batentes e verga.
        Box(name + "_BatenteE", new Vector3(-0.6f, 1.05f, 0f), new Vector3(0.12f, 2.1f, 0.15f), wood, root.transform);
        Box(name + "_BatenteD", new Vector3(0.6f, 1.05f, 0f), new Vector3(0.12f, 2.1f, 0.15f), wood, root.transform);
        Box(name + "_Verga", new Vector3(0f, 2.15f, 0f), new Vector3(1.32f, 0.12f, 0.15f), wood, root.transform);

        // Dobradiça (pivot) na lateral esquerda, painel deslocado +0.55 em X.
        GameObject pivot = new GameObject(name + "_Pivot");
        pivot.transform.SetParent(root.transform);
        pivot.transform.localPosition = new Vector3(-0.55f, 0f, 0f);
        pivot.transform.localRotation = Quaternion.identity;

        GameObject panel = GameObject.CreatePrimitive(PrimitiveType.Cube);
        panel.name = name + "_Painel";
        panel.transform.SetParent(pivot.transform);
        panel.transform.localPosition = new Vector3(0.55f, 1.05f, 0f);
        panel.transform.localScale = new Vector3(1.1f, 2.1f, 0.08f);
        panel.transform.localRotation = Quaternion.identity;
        Renderer r = panel.GetComponent<Renderer>();
        if (r != null) r.material = wood;

        Door door = panel.AddComponent<Door>();
        door.pivot = pivot.transform;
        door.creakSound = doorCreakSound;
        // ID limpo, sem "_Painel": "PortaSotao", não "PortaSotao_Painel".
        // Sem isto, o StoryManager não reconhecia a Porta do Sótão e o
        // final "Você escapou" nunca disparava (erro da revisão da Fase 2).
        door.doorId = name;
    }

    private void BuildFurniture()
    {
        Material wood = Mat("movel", new Color(0.32f, 0.22f, 0.13f));
        Material fabric = Mat("tecido", new Color(0.25f, 0.22f, 0.28f));
        Material white = Mat("louca", new Color(0.75f, 0.75f, 0.72f));

        // SALA: sofá + mesa.
        BoxWorld("Sofa", new Vector3(-6f, 0.5f, -4f), new Vector3(2.4f, 1f, 1f), fabric);
        BoxWorld("MesaSala", new Vector3(-6f, 0.4f, -1.5f), new Vector3(1.6f, 0.8f, 0.9f), wood);
        // COZINHA: bancada + mesa.
        BoxWorld("BancadaCozinha", new Vector3(7f, 0.5f, -4f), new Vector3(3f, 1f, 0.8f), white);
        BoxWorld("MesaCozinha", new Vector3(6f, 0.4f, 1f), new Vector3(1.8f, 0.8f, 1f), wood);
        // QUARTO 1: cama.
        BoxWorld("CamaQuarto1", new Vector3(1f, 0.4f, 4.5f), new Vector3(1.6f, 0.8f, 2.2f), fabric);
        // BANHEIRO: banheira simples.
        BoxWorld("Banheira", new Vector3(-6f, 0.4f, 4.5f), new Vector3(1.8f, 0.8f, 0.9f), white);
        // QUARTO 2 (andar de cima): cama + prateleira.
        BoxWorld("CamaQuarto2", new Vector3(-5f, 3.4f, 3f), new Vector3(1.6f, 0.8f, 2.2f), fabric);
        BoxWorld("PrateleiraQuarto2", new Vector3(-5f, 4.2f, -5f), new Vector3(2f, 0.15f, 0.5f), wood);
        // CORREDOR: prateleira.
        BoxWorld("PrateleiraCorredor", new Vector3(0f, 1.2f, -5.5f), new Vector3(2f, 0.15f, 0.5f), wood);
    }

    private void BuildLights()
    {
        // Luzes da casa: mais fortes que na Fase 4, para dar pra enxergar
        // no celular (antes 0.3-0.45 era fraco demais e a casa sumia no escuro).
        Color warm = new Color(1f, 0.85f, 0.6f);
        AddLight(new Vector3(-6f, 2.5f, -2f), warm, 1.2f, 9f); // sala
        AddLight(new Vector3(6f, 2.5f, 0f), warm, 1.1f, 9f); // cozinha
        AddLight(new Vector3(0f, 2.5f, 0f), warm, 1f, 8f); // corredor
        AddLight(new Vector3(1f, 2.5f, 4f), warm, 1f, 7f); // quarto 1
        AddLight(new Vector3(-6f, 2.5f, 4f), new Color(0.7f, 0.85f, 1f), 0.9f, 7f); // banheiro
        AddLight(new Vector3(-5f, 5.5f, 3f), warm, 1.1f, 9f); // quarto 2
        AddLight(new Vector3(0f, -0.5f, 0f), warm, 1f, 9f); // porão
        AddLight(new Vector3(0f, 8.5f, 0f), warm, 1f, 9f); // sótão
    }

    private void BuildBatteryPickups()
    {
        // 7 pilhas espalhadas pela casa, para a lanterna do Arquivo 2.
        CreateBatteryPickup(new Vector3(-6f, 0.6f, -4f)); // sala
        CreateBatteryPickup(new Vector3(6f, 0.6f, 3f)); // cozinha
        CreateBatteryPickup(new Vector3(-5f, 0.6f, 4f)); // banheiro
        CreateBatteryPickup(new Vector3(1f, 0.6f, -4f)); // corredor
        CreateBatteryPickup(new Vector3(0f, -2.4f, 0f)); // porão
        CreateBatteryPickup(new Vector3(0f, 6.6f, 0f)); // sótão
        CreateBatteryPickup(new Vector3(5f, 3.6f, 4f)); // quarto 2
    }

    private void BuildKeyPickups()
    {
        // Fase 2: 3 chaves, em cômodos que o Kaue alcança sem chave.
        // Chave do Banheiro na sala, perto da mesa.
        CreateKeyPickup(new Vector3(-6f, 0.6f, -1.5f), "chave_banheiro", "Chave do Banheiro");
        // Chave do Porão no quarto 1, perto da cama.
        CreateKeyPickup(new Vector3(1f, 0.6f, 4.5f), "chave_porao", "Chave do Porão");
        // Chave do Sótão no quarto 2, no andar de cima.
        CreateKeyPickup(new Vector3(-5f, 3.6f, 3f), "chave_sotao", "Chave do Sótão");
    }

    private void BuildNotes()
    {
        // Fase 2, Arquivo 4: 4 bilhetes contando por que a casa está amaldiçoada.
        // Todos em cômodos que o Kaue alcança sem chave, para não travar o jogo.
        // Bilhete 1 na sala, perto do sofá.
        CreateNote(new Vector3(-4f, 0.6f, -4f), "bilhete_1", "Bilhete 1 - A Chegada");
        // Bilhete 2 no quarto 1, do outro lado da cama (a chave está em x 1).
        CreateNote(new Vector3(-1f, 0.6f, 4.5f), "bilhete_2", "Bilhete 2 - Os Sussurros");
        // Bilhete 3 na mesa da cozinha.
        CreateNote(new Vector3(6f, 0.9f, 1f), "bilhete_3", "Bilhete 3 - O Vigia");
        // Bilhete 4 no quarto 2, longe da Chave do Sótão (que está em x -5).
        CreateNote(new Vector3(-7f, 3.6f, 0f), "bilhete_4", "Bilhete 4 - A Fuga");
    }

    private void CreateNote(Vector3 pos, string noteId, string noteTitle)
    {
        GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = "Bilhete_" + noteId;
        go.transform.SetParent(transform);
        go.transform.position = pos;
        // Correção da revisão da Fase 2: bilhete maior (0.45 x 0.6), para
        // ser fácil de mirar com o raycast a 2,6 m no celular.
        go.transform.localScale = new Vector3(0.45f, 0.03f, 0.6f);
        Renderer r = go.GetComponent<Renderer>();
        if (r != null)
        {
            Material m = new Material(GetSafeShader());
            m.color = new Color(0.95f, 0.92f, 0.8f);
            m.SetColor("_EmissionColor", new Color(0.3f, 0.28f, 0.2f));
            m.EnableKeyword("_EMISSION");
            r.material = m;
        }
        NoteInteractable note = go.AddComponent<NoteInteractable>();
        note.noteId = noteId;
        note.noteTitle = noteTitle;
        // O texto vem do StoryManager, pelo noteId. Deixe noteText vazio aqui.
        note.noteText = "";
    }

    private void CreateKeyPickup(Vector3 pos, string keyId, string keyName)
    {
        GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = "Chave_" + keyId;
        go.transform.SetParent(transform);
        go.transform.position = pos;
        go.transform.localScale = new Vector3(0.35f, 0.1f, 0.15f);
        Renderer r = go.GetComponent<Renderer>();
        if (r != null)
        {
            Material m = new Material(GetSafeShader());
            m.color = new Color(0.9f, 0.75f, 0.2f);
            m.SetFloat("_Metallic", 0.8f);
            m.SetColor("_EmissionColor", new Color(0.5f, 0.4f, 0.1f));
            m.EnableKeyword("_EMISSION");
            r.material = m;
        }
        KeyPickup pickup = go.AddComponent<KeyPickup>();
        pickup.keyId = keyId;
        pickup.keyDisplayName = keyName;
    }

    private void CreateBatteryPickup(Vector3 pos)
    {
        batteryIndex++;
        GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        go.name = "Pilha_" + batteryIndex;
        go.transform.SetParent(transform);
        go.transform.position = pos;
        go.transform.localScale = new Vector3(0.35f, 0.35f, 0.35f);
        Renderer r = go.GetComponent<Renderer>();
        if (r != null)
        {
            Material m = new Material(GetSafeShader());
            m.color = new Color(0.2f, 0.9f, 0.3f);
            m.SetColor("_EmissionColor", new Color(0.1f, 0.5f, 0.15f));
            m.EnableKeyword("_EMISSION");
            r.material = m;
        }
        BatteryPickup pickup = go.AddComponent<BatteryPickup>();
        pickup.pickupId = "pilha_" + batteryIndex.ToString("00");
        pickup.batteryAmount = 50f;
    }
}
