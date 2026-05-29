using UnityEngine;
using UnityEngine.UI;

public class HPBar : MonoBehaviour
{
    [SerializeField] private PlayerEntity playerEntity;
    [SerializeField] private Image hpImage;
    [SerializeField] private Sprite[] hpSprites; // 0 = полное HP, последний = пустое

    private void Start()
    {
        if (playerEntity != null)
            playerEntity.OnHPChanged += PlayerEntity_OnHPChanged;

        UpdateSprite(1f); // начинаем с полным HP
    }

    private void PlayerEntity_OnHPChanged(object sender, PlayerEntity.OnHPChangedArgs e)
    {
        UpdateSprite(e.NormalizedHP);
    }

    private void UpdateSprite(float normalizedHP)
    {
        if (hpSprites == null || hpSprites.Length == 0) return;

        // normalizedHP: 1.0 = полное, 0.0 = пустое
        int index = Mathf.RoundToInt((1f - normalizedHP) * (hpSprites.Length - 1));
        index = Mathf.Clamp(index, 0, hpSprites.Length - 1);
        hpImage.sprite = hpSprites[index];
    }

    private void OnDestroy()
    {
        if (playerEntity != null)
            playerEntity.OnHPChanged -= PlayerEntity_OnHPChanged;
    }
}