using UnityEngine;
using UnityEngine.UI;

public class BarTimer : MonoBehaviour
{
    [Header("[== REFERENCES ==]")]
    [SerializeField] private Image barLeft;
    [SerializeField] private Image barRight;

    public void SetFillAmount(float amount) => setFillAmount(amount);
    public void SetColor(Color color) => setColor(color);

    private void Start()
    {
        barLeft.type = barRight.type = Image.Type.Filled;
        barLeft.fillMethod = barRight.fillMethod = Image.FillMethod.Horizontal;
    }

    private void setFillAmount(float amount)
        => barLeft.fillAmount = barRight.fillAmount = amount;
    
    private void setColor(Color color)
        => barLeft.color = barRight.color = color;
}
