using UnityEngine;

public class SpawnPrefab : MonoBehaviour
{
    // インスペクターから元となるプレハブを割り当てるための変数
    [SerializeField] private GameObject objectPrefab;

    void Start()
    {
        for (int i=0;i<21;i++) 
        {
            for (int j = 0; j < 12; j++)
            {
                // 配置したい位置（座標）を設定
                Vector3 spawnPosition = new Vector3(j - 5, i - 11, 0);

                // オブジェクトの回転を設定（Quaternion.identity は「回転なし」という意味）
                Quaternion spawnRotation = Quaternion.identity;

                // プレハブを指定位置・指定角度で生成！
                GameObject clonedObject = Instantiate(objectPrefab, spawnPosition, spawnRotation);

                // (任意) 生成後に名前を変えることも可能
                clonedObject.name = "0 " + i + " " + j;
            }
        } 
        
        for(int i=0;i<4;i++)
        {
            for (int j = 0; j < 4; j++)
            {
                Vector3 spawnPosition = new Vector3(j - 11, i + 6, 0);
                Quaternion spawnRotation = Quaternion.identity;
                GameObject clonedObject = Instantiate(objectPrefab, spawnPosition, spawnRotation);
                clonedObject.name = "1 " + i + " " + j;

            }
        }
        
        for(int i=0;i<4;i++)
        {
            for (int j = 0; j < 4; j++)
            {
                Vector3 spawnPosition = new Vector3(j + 11, i + 6, 0);
                Quaternion spawnRotation = Quaternion.identity;
                GameObject clonedObject = Instantiate(objectPrefab, spawnPosition, spawnRotation);
                clonedObject.name = "2 " + i + " " + j;
            }
        }
}
}