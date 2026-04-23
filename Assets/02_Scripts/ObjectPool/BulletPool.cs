namespace _02_Scripts.ObjectPool
{
    public class BulletPool : ObjectPool<Bullet>
    {
        public static BulletPool Instance; //, Instance는 관례적으로 I대문자


        public override void Awake()
        {
            base.Awake();

            Instance = this;
        }
    }
}