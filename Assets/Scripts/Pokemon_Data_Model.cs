using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[System.Serializable]
public class Pokemon_Data_Model
{
  public string name;
  public Sprites sprites;

  public StatEntry[] stats;

  // lista de moves (cada item contém 'move' com 'name' e 'url')
  public MoveEntry[] moves;

  // abilities (mantido separado)
  public AbilityEntry[] abilities;

  public int GetHp()
    {
        foreach(var stat in stats)
        {
            if (stat.stat !=null && stat.stat.name == "hp")
            {
                return stat.base_stat;
            }
        }
        return 0;
    }
    







    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
[System.Serializable]
    public class Sprites
    {
        
        public string front_default;

    }
     [System.Serializable]
    public class StatEntry
    {
        public int base_stat;
        public Stat stat;

    }
[System.Serializable]
public class Stat
{
    public string name;
    public string url;
}

[System.Serializable]
public class AbilityEntry
{
    public Ability ability;
}

[System.Serializable]
public class Ability
{
    public string name;
    public string url;
}

[System.Serializable]
public class MoveEntry
{
    public Move move;
}

[System.Serializable]
public class Move
{
    public string name;
    
    public string url;
    
}


[System.Serializable]
public class MoveDetail
{
    public string name; // slug
    public int pp;      // quantidade de PP
    public NameEntry[] names;
    public MoveType type;
}

[System.Serializable]
public class NameEntry
{
    public string name;
    public Language language;
}

[System.Serializable]
public class Language
{
    public string name; // "en", "es", etc.
}
[System.Serializable]
public class MoveType
{
    public string name;
    public string url;
}