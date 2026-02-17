using System;
using System.Collections.Generic;

[Serializable]
public class PlayerData
{
    // XP & Niveau
    public int totalXP = 0;
    public int level   = 1;
    public int skillPoints = 0;

    // Elements debloques
    public bool fireUnlocked        = false;
    public bool waterUnlocked       = false;
    public bool electricityUnlocked = false;

    //Attaques speciales debloquees
    // Feu
    public bool fireSpecial1Unlocked = false;
    public bool fireSpecial2Unlocked = false;

    // Eau
    public bool waterSpecial1Unlocked = false;
    public bool waterSpecial2Unlocked = false;

    // Electricite
    public bool electricitySpecial1Unlocked = false;
    public bool electricitySpecial2Unlocked = false;

    //Statistiques
    public int totalGamesPlayed = 0;
    public int totalEnemiesKilled = 0;
}
