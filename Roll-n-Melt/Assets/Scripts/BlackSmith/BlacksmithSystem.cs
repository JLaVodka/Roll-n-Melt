using UnityEngine;
using System.Collections.Generic;

public class BlacksmithSystem : MonoBehaviour
{
    // Referencia al Canvas de herrería,  que usted tiene  que crear como un menu para escoger lo que se quiera crear
    public GameObject blacksmithCanvas;

    public enum Quality
    {
        Trash,
        Usable,
        Decent,
        Good,
        Excellent,
        Masterpiece
    }

    // Tipos de objetos que se pueden crear
    public enum WeaponType
    {
        Sword,
        Hammer,
        Pickaxe
        // En el futuro puede agregar: Axe, Spear, Bow, Glaive, no me acuerdo cual mas xd
    }

    // Clase para materiales
    [System.Serializable]
    public class MaterialTier
    {
        public string materialName;
        public int Tier;
        public int diceSides; // 2,4,6,8,10,20
        public int amountRequired;
    }

    public List<MaterialTier> materials = new List<MaterialTier>();

    // Martillo actual (por defecto d20)
    //private int hammerMin = 1;
    //private int hammerMax = 20;
    //Bono por calidad, en el futuro se puede agregar un bono por cada calidad, pero por ahora lo dejo asi para probar
    private int qualityBonus;

    void Start()
    {
        InitializeMaterials();
        blacksmithCanvas.SetActive(false);

        // En el futuro:
        // SetHammerRange(playerHammerMin, playerHammerMax);
        // Esto es para que el martillo que se use mejore las herramientas
    }

    void InitializeMaterials()
    {
        // Añadimos los materiales
        materials.Add(new MaterialTier { materialName = "Tin", Tier = 1, diceSides = 2, amountRequired = 5 });
        materials.Add(new MaterialTier { materialName = "Copper", Tier = 2, diceSides = 4, amountRequired = 10 });
        materials.Add(new MaterialTier { materialName = "Iron", Tier = 3, diceSides = 6, amountRequired = 15 });
        materials.Add(new MaterialTier { materialName = "Steel", Tier = 4, diceSides = 12, amountRequired = 20 });
        materials.Add(new MaterialTier { materialName = "Mythril", Tier = 5, diceSides = 20, amountRequired = 25 });
    }

    // BOTÓN para abrir herrería, tiene que crear un boton encima del yunque que al dar click o interactuar con la e, 
    // llame este metodo,
    public void OpenBlacksmith()
    {
        blacksmithCanvas.SetActive(true);
        Debug.Log("Herrería abierta");
    }
    public void CloseBlacksmith() //Este cierra el canvas
    {
        blacksmithCanvas.SetActive(false);
    }

    // Método general para crear objeto, este lo crea en consola, toca crear un inventario y una clase para los objetos
    public void CraftItem(WeaponType itemType, int materialTierIndex)  //cree un boton que llame esto con un item de base como para probar, solo pone el tipo y  el tier
    {
        MaterialTier material = materials[materialTierIndex - 1];

        int forgeRoll = RollDice(1, 20); // Dado de 20 caras para el martillo
        int finalForgeRoll = CalculateFinalForgeRoll(material.diceSides, forgeRoll, qualityBonus);

        Debug.Log($"Martillo tiró: {forgeRoll} + Bono de calidad martillo: {qualityBonus}, Total = {finalForgeRoll} !!");
        Debug.Log($"Daño final del objeto: {finalForgeRoll}");
        Debug.Log($"Creaste un(a) {itemType} de {material.materialName}");
        // FUTURO, cuando se cree el inventario y la clase de cada objeto:
        // Weapon newWeapon = new Weapon(finalDamage, material, itemType);
        // inventory.Add(newWeapon);
    }

    private int DetermineQuality(int finalForgeRoll)
    {

        if (finalForgeRoll < 4) return (int)Quality.Trash;
        else if (finalForgeRoll < 8) return (int)Quality.Usable;
        else if (finalForgeRoll < 12) return (int)Quality.Decent;
        else if (finalForgeRoll < 16) return (int)Quality.Good;
        else if (finalForgeRoll < 20) return (int)Quality.Excellent;
        else return (int)Quality.Masterpiece;
    }

    private int GetQualityBonus(Quality quality)
    {
        switch (quality)
        {
            case Quality.Trash: return -1;
            case Quality.Usable: return 0;
            case Quality.Decent: return 1;
            case Quality.Good: return 2;
            case Quality.Excellent: return 3;
            case Quality.Masterpiece: return 5;
            default: return 0;
        }
    }

    int RollDice(int min, int max)
    {
        return Random.Range(min, max + 1);
    }

    int CalculateFinalForgeRoll(int diceSides, int hammerRoll, int qualityBonus)
    {
        int minDamage = Mathf.Clamp(hammerRoll, 1, diceSides);
        int maxDamage = diceSides + qualityBonus;

        if (hammerRoll >= diceSides)
        {
            return diceSides;
        }

        return Random.Range(minDamage, maxDamage + 1);
    }

    public void OpenBlacksmithMenu()
    {
        blacksmithCanvas.SetActive(true);
    }

    public void CloseBlacksmithMenu()
    {
        blacksmithCanvas.SetActive(false);
    }


    // Método para cambiar martillo (desde Player después,  cuando haya inventario, aunque puede probarlo llamandolo desde otro lado y cambiando min y max)
    /*public void SetHammerRange(int min, int max)
    {
        hammerMin = min;
        hammerMax = max;

        Debug.Log($"Martillo actual: {hammerMin}d{hammerMax}");
    }*/

    // BOTONES UI,  decidi  mejor dejarle estos botones  de prueba xd, para que vea como se hace
    /*public void CraftSwordTier1() => CraftItem(WeaponType.Sword, 1);
    public void CraftSwordTier2() => CraftItem(WeaponType.Sword, 2);
    public void CraftHammerTier1() => CraftItem(WeaponType.Hammer, 1);
    public void CraftPickaxeTier1() => CraftItem(WeaponType.Pickaxe, 1);*/
}
