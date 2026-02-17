using System.IO;
using UnityEngine;

/// <summary>
/// Gère la persistance des données : lit et écrit un fichier JSON
/// dans Application.persistentDataPath (chemin géré par Unity par plateforme).
///
/// Chemin typique :
///   Windows  → %AppData%\LocalLow\<Company>\<Game>\playerData.json
///   Android  → /data/data/<package>/files/playerData.json
///   iOS      → /var/mobile/.../Documents/playerData.json
/// </summary>
public static class SaveSystem
{
    private const string FILE_NAME = "playerData.json";

    private static string FilePath => Path.Combine(Application.persistentDataPath, FILE_NAME);

    // Sauvegarde

    /// <summary>
    /// Écrit les données du joueur sur disque au format JSON.
    /// Appelé automatiquement par PlayerProgressManager, mais peut être
    /// déclenché manuellement en cas de besoin (ex. : avant de quitter).
    /// </summary>
    public static void Save(PlayerData data)
    {
        try
        {
            string json = JsonUtility.ToJson(data, prettyPrint: true);
            File.WriteAllText(FilePath, json);
            Debug.Log($"[SaveSystem] Sauvegarde réussie → {FilePath}");
        }
        catch (System.Exception e)
        {
            Debug.LogError($"[SaveSystem] Erreur lors de la sauvegarde : {e.Message}");
        }
    }

    // Chargement

    /// <summary>
    /// Charge les données depuis le fichier JSON.
    /// Retourne un nouveau PlayerData (données vierges) si le fichier n'existe pas.
    /// </summary>
    public static PlayerData Load()
    {
        if (!File.Exists(FilePath))
        {
            Debug.Log("[SaveSystem] Aucune sauvegarde trouvée — création d'un nouveau profil.");
            return new PlayerData();
        }

        try
        {
            string json = File.ReadAllText(FilePath);
            PlayerData data = JsonUtility.FromJson<PlayerData>(json);
            Debug.Log($"[SaveSystem] Chargement réussi depuis {FilePath}");
            return data;
        }
        catch (System.Exception e)
        {
            Debug.LogError($"[SaveSystem] Fichier corrompu, réinitialisation : {e.Message}");
            return new PlayerData();
        }
    }

    // Utilitaires

    /// <summary>
    /// Supprime le fichier de sauvegarde (pour reset ou debug).
    /// </summary>
    public static void DeleteSave()
    {
        if (File.Exists(FilePath))
        {
            File.Delete(FilePath);
            Debug.Log("[SaveSystem] Sauvegarde supprimée.");
        }
    }

    /// <summary>
    /// Vérifie si une sauvegarde existe.
    /// </summary>
    public static bool SaveExists() => File.Exists(FilePath);
}
