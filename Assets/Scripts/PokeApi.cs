using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Networking;
using TMPro;
using System;
using UnityEngine.UI;


public class PokeApi : MonoBehaviour
{
    



    public SpriteRenderer pokemon_Sprite;

    public SpriteRenderer enemy_Pokemon_Sprite;
    public Text move1;
    public Text move2;
    public Text move3;
    public Text move4;
    public Text pokemon_Name;
    public Text enemy_Pokemon_Name;
    public Text abillity_pp;
    public Text abillitt_Type;

    
    public Text[] moveTexts;

   
    private Dictionary<string, MoveDetail> moveCache = new Dictionary<string, MoveDetail>();
    

    
    public TextMeshPro textMesh;
    // Start is called before the first frame update
    void Start()
    {

        string url_Move1 = "https://pokeapi.co/api/v2/ability/7/";
        string url = "https://pokeapi.co/api/v2/pokemon/132";
        Get(url,
        (string error) =>
        {
          Debug.Log("Error:" + error);  
          //textMesh.SetText("Error" + error);
        },(json) =>
        {
            var pokemon = JsonUtility.FromJson<Pokemon_Data_Model>(json);
            if (pokemon != null)
            {
                Debug.Log("Name: "+ pokemon.name);
                pokemon_Name.text = pokemon.name.ToUpper();
                int hp =  pokemon.GetHp();

                // placeholders
                SetMoveText(0, "-");
                SetMoveText(1, "-");
                SetMoveText(2, "-");
                SetMoveText(3, "-");

                int count = Mathf.Min(4, pokemon.moves?.Length ?? 0);
                for (int i = 0; i < count; i++)
                {
                    var moveUrl = pokemon.moves[i]?.move?.url;
                    int idx = i; 
                    if (string.IsNullOrEmpty(moveUrl))
                    {
                        SetMoveText(idx, "-");
                        continue;
                    }
                    Debug.Log($"Requesting move idx {idx} url: {moveUrl}");

                    if (moveCache.TryGetValue(moveUrl, out MoveDetail cached))
                    {
                        Debug.Log($"Using cached move for idx {idx}: {cached.name} (pp={cached.pp})");
                        SetMoveText(idx, FormatMoveText(cached));
                        continue;
                    }

                    Get(moveUrl,
                        (err) => {
                            Debug.LogWarning($"Move load error for {moveUrl}: " + err);
                            SetMoveText(idx, "Unknown");
                        },
                        (moveJson) => {
                            Debug.Log($"Move JSON received for idx {idx}: {(moveJson.Length > 200 ? moveJson.Substring(0,200) + "..." : moveJson)}");
                            var md = JsonUtility.FromJson<MoveDetail>(moveJson);
                            Debug.Log($"Parsed MoveDetail for idx {idx}: name={md?.name}, pp={md?.pp}, namesCount={(md?.names!=null? md.names.Length.ToString():"null")}");
                            moveCache[moveUrl] = md;
                            SetMoveText(idx, FormatMoveText(md));
                        }
                    );
                }
            }
            else
            {
                Debug.Log("Failed to parse JSON.");
            }

            Debug.Log("Received :" + json);
            //textMesh.SetText(json);

        }

        );

        Get(url_Move1,
        (string error) =>
        {
          Debug.Log("Error:" + error);  
          //textMesh.SetText("Error" + error);
        },(string text) =>
        {
            Debug.Log("Received :" + text);
            //textMesh.SetText(text);
            

            
        }

        );
        
        string enemy_pokemonUrl = "https://raw.githubusercontent.com/PokeAPI/sprites/master/sprites/pokemon/151.png";

        string pokemonSpriteUrl = "https://raw.githubusercontent.com/PokeAPI/sprites/master/sprites/pokemon/versions/generation-iii/firered-leafgreen/back/shiny/132.png";

        Get_Sprite(pokemonSpriteUrl,
        (string error) =>
        {
            Debug.Log("Error: " + error);
        },
        (Texture2D texture2D) =>
        {
            Debug.Log("Success!");
            Sprite sprite = Sprite.Create(texture2D,new Rect(0,0,texture2D.width,texture2D.height),new Vector2(.5f,.5f),50);

            pokemon_Sprite.sprite = sprite;

            
            
        });
        
        Get_Sprite(enemy_pokemonUrl,
        (string error) =>
        {
            Debug.Log("Error: " + error);
        },
        (Texture2D texture2D) =>
        {
            Debug.Log("Success!");
            Sprite sprite = Sprite.Create(texture2D,new Rect(0,0,texture2D.width,texture2D.height),new Vector2(.5f,.5f),50);

            enemy_Pokemon_Sprite.sprite = sprite;
            
        });

        string enemy_pokemon_name_url = "https://pokeapi.co/api/v2/pokemon/mew";
        Get(enemy_pokemon_name_url,
        (string error) =>
        {
          Debug.Log("Error:" + error);  
          //textMesh.SetText("Error" + error);
        },(json) =>
        {
            var pokemon = JsonUtility.FromJson<Pokemon_Data_Model>(json);
            if (pokemon != null)
            {
                Debug.Log("Name: "+ pokemon.name);
                enemy_Pokemon_Name.text = pokemon.name.ToUpper();
                int hp =  pokemon.GetHp();

                // placeholders
                SetMoveText(0, "-");
                SetMoveText(1, "-");
                SetMoveText(2, "-");
                SetMoveText(3, "-");

                int count = Mathf.Min(4, pokemon.moves?.Length ?? 0);
                for (int i = 0; i < count; i++)
                {
                    var moveUrl = pokemon.moves[i]?.move?.url;
                    int idx = i; 
                    if (string.IsNullOrEmpty(moveUrl))
                    {
                        SetMoveText(idx, "-");
                        continue;
                    }
                    Debug.Log($"Requesting move idx {idx} url: {moveUrl}");

                    if (moveCache.TryGetValue(moveUrl, out MoveDetail cached))
                    {
                        Debug.Log($"Using cached move for idx {idx}: {cached.name} (pp={cached.pp})");
                        SetMoveText(idx, FormatMoveText(cached));
                        continue;
                    }
    
    
    }            }
            else
            {
                Debug.Log("Failed to parse JSON.");
            }

            Debug.Log("Received :" + json);
            //textMesh.SetText(json);

        }

        );

    }

    private void Get(string url,Action<string> onError,Action<string> onSuccess)
    {
        StartCoroutine(GetString(url,onError,onSuccess));
    }

     private void Get_Sprite(string url,Action<string> onError,Action<Texture2D> onSuccess)
    {
        StartCoroutine(GetSprite(url,onError,onSuccess));
    }





    private IEnumerator GetString(string url,Action<string> onError,Action<string>onSucces)
    {
        using(UnityWebRequest unityWebRequest = UnityWebRequest.Get(url))
        {
            yield return unityWebRequest.SendWebRequest();

            if (unityWebRequest.result != UnityWebRequest.Result.Success)
            {
                onError(unityWebRequest.error);
                //Debug.Log(unityWebRequest.error);
                
            }
            else
            {
                //Debug.Log("Received:" + unityWebRequest.downloadHandler.text );
                //textMesh.SetText(unityWebRequest.downloadHandler.text);
                onSucces(unityWebRequest.downloadHandler.text);
            }
        }
    }



    private IEnumerator GetSprite(string url,Action<string> onError,Action<Texture2D>onSucces)
    {
        using(UnityWebRequest unityWebRequest = UnityWebRequestTexture.GetTexture(url))
        {
            yield return unityWebRequest.SendWebRequest();

            if (unityWebRequest.result != UnityWebRequest.Result.Success)
            {
                onError(unityWebRequest.error);
                //Debug.Log(unityWebRequest.error);
                
            }
            else
            {
                //Debug.Log("Received:" + unityWebRequest.downloadHandler.text );
                //textMesh.SetText(unityWebRequest.downloadHandler.text);
                DownloadHandlerTexture downloadHandlerTexture = unityWebRequest.downloadHandler as DownloadHandlerTexture;
                onSucces(downloadHandlerTexture.texture);
            }
        }
    }

    

    private string FormatMoveText(MoveDetail md)
    {
        if (md == null) return "-";
        string displayName = md.name;
        abillity_pp.text = ":" + md.pp.ToString();
        
        if (md.names != null)
        {
            foreach (var n in md.names)
            {
                if (n?.language?.name == "en")
                {
                    displayName = n.name;
                    break;
                }
            }
        }
        string type = md.type?.name ?? "-";
        
        abillitt_Type.text = ":" + type;
        return $"{displayName}" ;
    }

    private void SetMoveText(int index, string text)
    {
        if (moveTexts != null && index >= 0 && index < moveTexts.Length)
        {
            moveTexts[index].text = text;
            return;
        }
        switch (index)
        {
            case 0: if (move1 != null) move1.text = text; break;
            case 1: if (move2 != null) move2.text = text; break;
            case 2: if (move3 != null) move3.text = text; break;
            case 3: if (move4 != null) move4.text = text; break;
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
