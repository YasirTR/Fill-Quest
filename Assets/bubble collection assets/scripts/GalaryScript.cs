using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GalaryScript : MonoBehaviour
{
    public int collecedColorR, collecedColorG, collecedColorB;
    public TextMeshProUGUI CollectedColorRT, CollectedColorGT, CollectedColorBT;
    public TextMeshProUGUI[] ButtonsText;
    public List<int> neededColorR, neededColorG, neededColorB;
    public Image[] colorImages;

    [System.Serializable]
    public class GameData
    {
        public List<int> R = new List<int>();
        public List<int> G = new List<int>();
        public List<int> B = new List<int>();

    }


    void Start()
    {
        collecedColorR = PlayerPrefs.GetInt("colorR");
        collecedColorG = PlayerPrefs.GetInt("colorG");
        collecedColorB = PlayerPrefs.GetInt("colorB");


        CollectedColorRT.text = collecedColorR.ToString();
        CollectedColorGT.text = collecedColorG.ToString();
        CollectedColorBT.text = collecedColorB.ToString();
        colorImages[0].sprite = Resources.Load<Sprite>("drop "+PlayerPrefs.GetInt("drop") );
        colorImages[1].sprite = Resources.Load<Sprite>("drop " + PlayerPrefs.GetInt("drop"));
        colorImages[2].sprite = Resources.Load<Sprite>("drop " + PlayerPrefs.GetInt("drop"));
        //SaveData(false );
        LoadData();
        setText();

    }
    public void SetImage()
    {
        colorImages[0].sprite = Resources.Load<Sprite>("drop " + PlayerPrefs.GetInt("drop"));
        colorImages[1].sprite = Resources.Load<Sprite>("drop " + PlayerPrefs.GetInt("drop"));
        colorImages[2].sprite = Resources.Load<Sprite>("drop " + PlayerPrefs.GetInt("drop"));
    }
    public void SaveData(bool clear)
    {
        string savePath = Path.Combine(Application.persistentDataPath, "game_save.json");
        GameData dataToSave = new GameData();
        if (clear)
        {
            dataToSave.R = neededColorR;
            dataToSave.G = neededColorG;
            dataToSave.B = neededColorB;
        }
        

        // 1. Veri nesnesini JSON dizesine çevir
        string json = JsonUtility.ToJson(dataToSave);

        // 2. JSON dizesini dosyaya yaz
        File.WriteAllText(savePath, json);
    }

    public void LoadData()
    {
        string savePath = Path.Combine(Application.persistentDataPath, "game_save.json");
        if (File.Exists(savePath))
        {
            // 1. Dosyadan JSON dizesini oku
            string json = File.ReadAllText(savePath);

            // 2. JSON dizesini GameData nesnesine çevir
            GameData loadedData = JsonUtility.FromJson<GameData>(json);
            neededColorR = loadedData.R;
            neededColorG = loadedData.G;
            neededColorB = loadedData.B;
            Debug.Log("Veri yüklendi.");
        }
        else
        {
            Debug.LogWarning("Kayýt dosyasý bulunamadý. Yeni veri oluþturuluyor.");
            // Kayýt yoksa yeni boþ bir GameData nesnesi döndür
        }
    }


    public void setText()
    {
        string textR = "";
        string textG = "";
        string textB = "";
        for (int i = 0; ButtonsText.Length > i; i++)
        {
            if (neededColorR[i] <= 0)
            {
                textR = " ";
            }
            else
            {
                textR = "Red: " + neededColorR[i];
            }

            if (neededColorG[i] <= 0)
            {
                textG = " ";
            }
            else
            {
                textG = "Green: " + neededColorG[i];
            }
            if (neededColorB[i] <= 0)
            {
                textB = " ";
            }
            else
            {
                textB = "Blue: " + neededColorB[i];
            }
            ButtonsText[i].text = textR + " " + textG + " " + textB;
            if (textR +textG + textB == "   ")
            {
                ButtonsText[i].text = "Collected";
            }
        }
        PlayerPrefs.SetInt("colorR", collecedColorR);
        PlayerPrefs.SetInt("colorG", collecedColorG);
        PlayerPrefs.SetInt("colorB", collecedColorB);
        SaveData(true);
        CollectedColorRT.text = collecedColorR.ToString();
        CollectedColorGT.text = collecedColorG.ToString();
        CollectedColorBT.text = collecedColorB.ToString();
    }

    public void Draw(int id)
    {

        if (collecedColorR > 0 && neededColorR[id] > 0)
        {
            if (neededColorR[id] - collecedColorR <= 0)
            {

                collecedColorR -= neededColorR[id];
                neededColorR[id] = 0;


            }
            else
            {
                neededColorR[id] -= collecedColorR;
                collecedColorR = 0;
            }

        }
        if (collecedColorG > 0 && neededColorG[id] > 0)
        {
            if (neededColorG[id] - collecedColorG <= 0)
            {
                collecedColorG -= neededColorG[id];
                neededColorG[id] = 0;
            }
            else
            {
                neededColorG[id] -= collecedColorG;
                collecedColorG = 0;
            }

        }
        if (collecedColorB > 0 && neededColorB[id] > 0)
        {
            if (neededColorB[id] - collecedColorB <= 0)
            {
                collecedColorB -= neededColorB[id];
                neededColorB[id] = 0;
            }
            else
            {
                neededColorB[id] -= collecedColorB;
                collecedColorB = 0;
            }

        }
        setText();
        int index = 0;
        if (neededColorR[index] == 0 && neededColorG[index] == 0 && neededColorB[index] == 0)
        {
            neededColorR[index] = -1;
            neededColorG[index] = -1;
            neededColorB[index] = -1;
            int tip = PlayerPrefs.GetInt("tips");
            PlayerPrefs.SetInt("tips", tip + 2);
        }
        index = 1;
        if (neededColorR[index] == 0 && neededColorG[index] == 0 && neededColorB[index] == 0)
        {
            neededColorR[index] = -1;
            neededColorG[index] = -1;
            neededColorB[index] = -1;
            int addnew = PlayerPrefs.GetInt("newtups");

            PlayerPrefs.SetInt("newtups", addnew + 2);
        }
        index = 2;
        if (neededColorR[index] == 0 && neededColorG[index] == 0 && neededColorB[index] == 0)
        {
            neededColorR[index] = -1;
            neededColorG[index] = -1;
            neededColorB[index] = -1;
            int undo = PlayerPrefs.GetInt("undo");
            PlayerPrefs.SetInt("undo", undo + 5);
        }
        index = 3;
        if (neededColorR[index] == 0 && neededColorG[index] == 0 && neededColorB[index] == 0)
        {
            neededColorR[index] = -1;
            neededColorG[index] = -1;
            neededColorB[index] = -1;
            int undo = PlayerPrefs.GetInt("undo");
            PlayerPrefs.SetInt("undo", undo + 5);
            int tip = PlayerPrefs.GetInt("tips");
            PlayerPrefs.SetInt("tips", tip + 5);
        }
        index = 4;
        if (neededColorR[index] == 0 && neededColorG[index] == 0 && neededColorB[index] == 0)
        {
            neededColorR[index] = -1;
            neededColorG[index] = -1;
            neededColorB[index] = -1;
            int undo = PlayerPrefs.GetInt("undo");
            PlayerPrefs.SetInt("undo", undo + 4);
            int addnew = PlayerPrefs.GetInt("newtups");

            PlayerPrefs.SetInt("newtups", addnew + 3);
        }
        index = 5;
        if (neededColorR[index] == 0 && neededColorG[index] == 0 && neededColorB[index] == 0)
        {
            neededColorR[index] = -1;
            neededColorG[index] = -1;
            neededColorB[index] = -1;
            int tip = PlayerPrefs.GetInt("tips");
            PlayerPrefs.SetInt("tips", tip + 5);
            int addnew = PlayerPrefs.GetInt("newtups");

            PlayerPrefs.SetInt("newtups", addnew + 5);
        }
    }
    /*      
     * int tip = PlayerPrefs.GetInt("tips");
            int addnew = PlayerPrefs.GetInt("newtups");
            int undo = PlayerPrefs.GetInt("undo");
            int energy = PlayerPrefs.GetInt("energy");

            PlayerPrefs.SetInt("tips", tip+1);
            PlayerPrefs.SetInt("newtups", addnew + 1);
            PlayerPrefs.SetInt("undo", undo + 1);
            PlayerPrefs.SetInt("energy", energy + 1);
     */
    // Update is called once per frame
    void Update()
    {

    }
}
