namespace Origine
{
    public abstract class Presenter<T> : PresenterBase where T : Presenter<T>
    {
        public static T Instance { get; private set; }

        public Presenter()
        {
            Instance ??= this as T;
        }
    }

    public abstract class PresenterBase : Entity
    {
        public bool Enabled { get; protected set; } = false;

        // 初始化的优先级
        public virtual int Priority => 100;

        public virtual void Initialize()
        {
            Enabled = true;
        }

        public virtual void AfterInitialize()
        {

        }

        public virtual void Reset()
        {
            Enabled = false;
        }
    }
}