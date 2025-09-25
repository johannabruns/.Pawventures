using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

// Procedurally spawns and animates UI clouds for a dynamic background.
public class CloudSpawner : MonoBehaviour
{
    [Header("References")]
    public RectTransform canvasRect;
    public Image cloudTemplate;
    public Sprite[] cloudSprites;
    public RectTransform[] spawnPoints;

    [Header("Cloud Behavior")]
    public int cloudsPerSpawnPoint = 2;
    public Vector2 speedRange = new Vector2(20f, 60f);
    public Vector2 sizeRange = new Vector2(0.8f, 1.5f);

    private List<Cloud> clouds = new List<Cloud>();

    void Start()
    {
        // Spawn initial clouds at each spawn point.
        foreach (RectTransform spawnPoint in spawnPoints)
        {
            for (int i = 0; i < cloudsPerSpawnPoint; i++)
            {
                SpawnCloudAt(spawnPoint);
            }
        }
    }

    void Update()
    {
        // Animate each active cloud.
        foreach (var cloud in clouds)
        {
            cloud.Update();
        }
    }

    // Instantiates and configures a new cloud.
    void SpawnCloudAt(RectTransform spawnPoint)
    {
        Image newCloud = Instantiate(cloudTemplate, canvasRect);
        newCloud.gameObject.SetActive(true);
        newCloud.sprite = cloudSprites[Random.Range(0, cloudSprites.Length)];

        RectTransform rt = newCloud.GetComponent<RectTransform>();
        float speed = Random.Range(speedRange.x, speedRange.y);
        float scale = Random.Range(sizeRange.x, sizeRange.y);

        rt.anchoredPosition = spawnPoint.anchoredPosition;
        rt.localScale = new Vector3(scale, scale, 1f);

        clouds.Add(new Cloud(rt, speed, rt.anchoredPosition.y));
    }

    // Represents a single animated cloud.
    class Cloud
    {
        private RectTransform rt;
        private float speed, baseY, swayAmplitude, swayFrequency, timeOffset;

        public Cloud(RectTransform rt, float speed, float baseY)
        {
            this.rt = rt;
            this.speed = speed;
            this.baseY = baseY;
            this.swayAmplitude = Random.Range(3f, 8f);
            this.swayFrequency = Random.Range(0.5f, 1.5f);
            this.timeOffset = Random.Range(0f, 100f);
        }

        public void Update()
        {
            // Horizontal movement + vertical sine wave for a gentle sway.
            Vector2 pos = rt.anchoredPosition;
            pos.x += speed * Time.deltaTime;
            pos.y = baseY + Mathf.Sin((Time.time + timeOffset) * swayFrequency) * swayAmplitude;
            rt.anchoredPosition = pos;

            // Wrap around screen when the cloud is out of view.
            float canvasWidth = rt.parent.GetComponent<RectTransform>().rect.width;
            if (pos.x > canvasWidth / 2f + 300f) // Buffer to ensure it's fully off-screen.
            {
                pos.x = -canvasWidth / 2f - 300f;
                rt.anchoredPosition = pos;
            }
        }
    }
}