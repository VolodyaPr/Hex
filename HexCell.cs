using UnityEngine;

public class HexCell : MonoBehaviour
{
    public int Q { get; private set; }
    public int R { get; private set; }

    public Vector2Int Coord => new Vector2Int(Q, R);

    private MeshRenderer meshRenderer;
    private MaterialPropertyBlock propBlock;
    private static readonly int BaseColor = Shader.PropertyToID("_BaseColor");

    private Color originalColor = Color.white;
    private Color currentSelectedColor = Color.yellow;
    private bool isSelected = false;
    private bool isReachable = false;
    private bool isAttackable = false;
    private bool isAttackRange = false;
    private bool isFriendly = false;

    void Awake()
    {
        meshRenderer = GetComponent<MeshRenderer>();
        propBlock = new MaterialPropertyBlock();

        if (meshRenderer.sharedMaterial != null && meshRenderer.sharedMaterial.HasProperty(BaseColor))
        {
            originalColor = meshRenderer.sharedMaterial.GetColor(BaseColor);
        }
    }

    public void Init(int q, int r)
    {
        Q = q;
        R = r;
    }



    // Метод для расчета расстояния в гексах до другой клетки
    public int DistanceTo(HexCell other)
    {
        // Переводим текущие координаты (q, r) со смещением в кубические координаты
        int x1 = Q - (R - (R & 1)) / 2;
        int z1 = R;
        int y1 = -x1 - z1;

        int x2 = other.Q - (other.R - (other.R & 1)) / 2;
        int z2 = other.R;
        int y2 = -x2 - z2;

        return Mathf.Max(Mathf.Abs(x1 - x2), Mathf.Abs(y1 - y2), Mathf.Abs(z1 - z2));
    }


    public void SetSelected(bool selected, Color? colorOverride = null)
    {
        isSelected = selected;
        if (isSelected && colorOverride.HasValue) currentSelectedColor = colorOverride.Value;
        UpdateColor();
    }

    public void SetReachable(bool reachable)
    {
        isReachable = reachable;
        UpdateColor();
    }

    public void SetAttackable(bool attackable)
    {
        isAttackable = attackable;
        UpdateColor();
    }

    public void SetFriendly(bool friendly)
    {
        isFriendly = friendly;
        UpdateColor();
    }

    public void SetAttackRange(bool range)
    {
        isAttackRange = range;
        UpdateColor();
    }

    private void UpdateColor()
    {
        meshRenderer.GetPropertyBlock(propBlock);

        if (isSelected)
            propBlock.SetColor(BaseColor, currentSelectedColor);

        else if (isReachable && isAttackRange)
            propBlock.SetColor(BaseColor, new Color(0.5f, 1f, 0f));

        else if (isReachable)
            propBlock.SetColor(BaseColor, Color.green);

        else if (isAttackable)
            propBlock.SetColor(BaseColor, Color.red);

        else if (isFriendly)
            propBlock.SetColor(BaseColor, new Color(0.2f, 0.6f, 1f));

        else if (isAttackRange)
            propBlock.SetColor(BaseColor, new Color(1f, 0.6f, 0f));

        else
            propBlock.SetColor(BaseColor, originalColor);

        meshRenderer.SetPropertyBlock(propBlock);
    }

    public Unit OccupiedUnit { get; private set; }

    public void SetUnit(Unit unit)
    {
        OccupiedUnit = unit;
    }

    public bool IsOccupied()
    {
        return OccupiedUnit != null;
    }
}