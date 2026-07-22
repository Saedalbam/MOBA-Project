namespace Game.Units
{
    /// <summary>
    /// 게임 내 유닛의 종류를 정의합니다.
    /// </summary>
    public enum UnitType
    {
        Champion,

        // 타워, 넥서스 등 공격 가능한 구조물.
        Structure,

        Minion,

        // 일반 정글 몬스터.
        Jungle,

        // 드래곤, 바론 등 주요 오브젝트 몬스터.
        JungleBoss,
    }
}