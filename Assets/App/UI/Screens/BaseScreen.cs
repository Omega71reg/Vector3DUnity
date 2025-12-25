using UnityEngine;

public abstract class BaseScreen : MonoBehaviour
{
    public virtual void OnEnter()
    {
        // Вызывается при показе экрана
    }

    public virtual void OnExit()
    {
        // Вызывается при скрытии экрана
    }

    public virtual bool CanGoNext()
    {
        return true;
    }

    public virtual bool CanGoBack()
    {
        return true;
    }
}
