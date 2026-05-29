using UnityEngine;

// Этот скрипт вешается на дочерний объект врага (не на Canvas!)
// Он сам создаёт Canvas в мировом пространстве и рисует бар над спрайтом
public class EnemyHPBar : MonoBehaviour
{
    [SerializeField] private EnemyEntity enemyEntity;
    [SerializeField] private Sprite[] hpSprites;       // 0 = полное HP, последний = пустое
    [SerializeField] private Vector3 offset = new Vector3(0f, 1f, 0f); // смещение над спрайтом
    [SerializeField] private Vector2 barSize = new Vector2(1.5f, 0.4f); // размер бара в юнитах мира

    private UnityEngine.UI.Image _hpImage;
    private GameObject _canvasGO;

    private void Start()
    {
        CreateWorldCanvas();

        if (enemyEntity != null)
        {
            enemyEntity.OnHPChanged += EnemyEntity_OnHPChanged;
            enemyEntity.OnDeath += EnemyEntity_OnDeath;
        }

        UpdateSprite(1f);
    }

    private void CreateWorldCanvas()
    {
        // Создаём Canvas в World Space прямо на объекте врага
        _canvasGO = new GameObject("EnemyHPCanvas");
        _canvasGO.transform.SetParent(transform);
        _canvasGO.transform.localPosition = offset;
        _canvasGO.transform.localRotation = Quaternion.identity;
        _canvasGO.transform.localScale = Vector3.one * 0.01f; // масштаб: 1 юнит = 100 пикселей

        var canvas = _canvasGO.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.WorldSpace;
        canvas.sortingLayerName = "Default"; // поменяй на свой слой если нужно
        canvas.sortingOrder = 10;

        var rt = _canvasGO.GetComponent<RectTransform>();
        rt.sizeDelta = barSize * 100f; // переводим в пиксели canvas

        // Создаём Image внутри Canvas
        var imageGO = new GameObject("HPImage");
        imageGO.transform.SetParent(_canvasGO.transform, false);

        _hpImage = imageGO.AddComponent<UnityEngine.UI.Image>();

        var imageRT = imageGO.GetComponent<RectTransform>();
        imageRT.anchorMin = Vector2.zero;
        imageRT.anchorMax = Vector2.one;
        imageRT.offsetMin = Vector2.zero;
        imageRT.offsetMax = Vector2.zero;
    }

    private void EnemyEntity_OnHPChanged(object sender, EnemyEntity.OnHPChangedArgs e)
    {
        UpdateSprite(e.NormalizedHP);
    }

    private void EnemyEntity_OnDeath(object sender, System.EventArgs e)
    {
        if (_canvasGO != null)
            _canvasGO.SetActive(false);
    }

    private void UpdateSprite(float normalizedHP)
    {
        if (hpSprites == null || hpSprites.Length == 0 || _hpImage == null) return;

        int index = Mathf.RoundToInt((1f - normalizedHP) * (hpSprites.Length - 1));
        index = Mathf.Clamp(index, 0, hpSprites.Length - 1);
        _hpImage.sprite = hpSprites[index];
    }

    private void OnDestroy()
    {
        if (enemyEntity != null)
        {
            enemyEntity.OnHPChanged -= EnemyEntity_OnHPChanged;
            enemyEntity.OnDeath -= EnemyEntity_OnDeath;
        }
    }
}
