using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using GameControl.Damage;
using UnityEngine.EventSystems;
using UnityEngine.Events;

public class enemy : MonoBehaviour, IDamagable, IPointerClickHandler
{
    int HP;

    [SerializeField] stateManager newStateManager;
    [SerializeField] int maxHP;
    [SerializeField] Image hpBar;
    [SerializeField] TextMeshProUGUI HPshower;

    public static UnityEvent<MonoBehaviour> OnClick = new UnityEvent<MonoBehaviour>();

    private void OnEnable()
    {
        HP = maxHP;
        hpBar.fillAmount = 1;
        HPshower.text = "" + HP;
    }

    private void Start()
    {
        
        
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        newStateManager.OnClicked();
    }

    public void OnHit(Hit _hit) {
        HP-= _hit._damage;
        OnHPCHange(HP);
    }

    public void OnHPCHange(float hp)
    {
        Debug.Log("Current HP = "+HP);
        FillHPBar();
    }

    void FillHPBar()
    {
        hpBar.fillAmount = (float)HP / maxHP;
        HPshower.text = ""+HP;
    }

    IEnumerator HPlose()
    {
        while (HP > 0) {
            yield return new WaitForSeconds(1f);
            HP--;
            OnHPCHange(HP);
        }
    }
}
