namespace Game.Units
{
    /// <summary>
    /// 유닛의 공격 행동을 담당합니다.
    /// </summary>
    public sealed class UnitCombat
    {

        private readonly UnitController _owner;

        private float _attackCooldown;

        public UnitCombat(UnitController owner)
        {
            _owner = owner;
        }


        /// <summary>
        /// 공격 가능 여부를 갱신합니다.
        /// </summary>
        public void Tick(float deltaTime)
        {
            if (_attackCooldown > 0f)
                _attackCooldown -= deltaTime;
        }

        public void Attack(UnitController target)
        {
            if (target == null)
                return;

            if (_attackCooldown > 0f)
                return;

            float damage = _owner.Stats.AttackDamage;

            target.Health.TakeDamage(damage);

            _attackCooldown = GetAttackCooldown();
        }

        private float GetAttackCooldown()
        {
            return 1f / _owner.Stats.AttackSpeed;
        }
    }
}