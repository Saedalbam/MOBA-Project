# MOBA Project

## 프로젝트 개요

본 프로젝트는 MOBA 장르에서 사용되는 **Champion**, **Minion**, **Tower**를 객체지향적으로 설계한 과제입니다.

과제의 요구사항을 만족하는 것뿐만 아니라, 실제 프로젝트에서 유지보수와 기능 확장을 고려한 구조를 목표로 설계하였습니다.

우선적으로 고려한 사항은 다음과 같습니다.

* 공통 로직의 재사용
* 클래스의 책임 분리(SRP)
* Composition 기반 설계
* UI와 게임 로직의 의존성 제거
* 데이터와 로직의 분리

---

# 설계 목표

이번 프로젝트는 아래와 같은 방향으로 설계를 진행했습니다.

## 1. 공통 기능의 재사용

Champion, Minion, Tower는 모두 하나의 Unit이므로

* 체력
* 공격
* 이동
* 상태 관리

와 같은 공통 기능은 Base Unit에서 관리하도록 설계하였습니다.

각 유닛은 자신의 고유한 규칙만 구현하도록 하여 중복을 최소화했습니다.

예를 들어

* Champion : 일정 시간 후 부활
* Minion : 게임 시간에 따라 공격력 결정 후 사망 시 제거
* Tower : 사망 시 영구 파괴

와 같은 규칙만 각각 구현하도록 구성하였습니다.

---

## 2. Composition 기반 설계

공격, 체력, 이동, 스탯은 하나의 클래스에서 모두 처리하지 않고 각각의 역할로 분리했습니다.

예를 들어

```
Unit
 ├── UnitStats
 ├── UnitHealth
 ├── UnitCombat
 ├── NavigationAgent
 └── LaneFollower
```

각 시스템이 하나의 책임만 가지도록 구성하여 유지보수가 쉽도록 설계했습니다.

---

## 3. 데이터와 로직 분리

유닛의 능력치는 코드 내부에서 직접 관리하지 않고 데이터 객체를 통해 관리하도록 구성했습니다.

```
ChampionData

MinionData

TowerData

↓

StatCalculator

↓

UnitStats
```

이를 통해 밸런스 조정 시 코드 수정 없이 데이터만 변경할 수 있도록 고려했습니다.

---

# 프로젝트 구조

```
Scripts

├── Camera
│
├── Lane
│
├── Navigation
│
├── Spawn
│
├── Wave
│
├── Unit
│
├── UI
│
└── Pool
```

## Camera

카메라 추적 기능을 담당합니다.

---

## Lane

Lane과 Waypoint를 관리하며 유닛이 지정된 경로를 따라 이동하도록 구성하였습니다.

---

## Navigation

Grid 기반 이동을 담당합니다.

* Grid 생성
* Path Finding
* Navigation Agent
* Debug Visualizer

등을 분리하여 구성했습니다.

---

## Spawn

WaveSystem으로부터 생성 요청을 받아 미니언을 생성합니다.

Object Pool을 사용하여 불필요한 Instantiate / Destroy를 최소화하도록 설계했습니다.

---

## Wave

게임 진행 시간에 따라 Wave를 관리합니다.

Wave 데이터와 실제 생성 로직을 분리하여 관리했습니다.

---

## Unit

프로젝트의 핵심 시스템입니다.

각 Unit은

* 이동
* 공격
* 체력
* 능력치

등을 각각의 클래스로 분리하여 관리합니다.

---

## UI

HPBar를 포함한 UI 시스템입니다.

UI는 게임 로직을 직접 참조하지 않도록 구성했습니다.

---

# 클래스 책임

## Champion

Champion은 사망 시 일정 시간이 지나면 다시 부활합니다.

부활은 Champion만의 규칙이므로 Base Unit에는 포함하지 않았습니다.

---

## Minion

Minion은 생성 시 BattleManager의 현재 게임 시간을 기준으로 공격력을 결정합니다.

공격력 계산은 별도의 계산 클래스를 통해 수행하도록 구성하여 Minion이 계산 로직을 직접 가지지 않도록 설계했습니다.

사망 시에는 Object Pool로 반환됩니다.

---

## Tower

Tower는 파괴되면 다시 생성되지 않습니다.

사망 시 영구 제거되는 규칙만 담당하도록 구성했습니다.

---

# HPBar 설계

HPBar는 Unit이 UI를 직접 참조하지 않는 구조를 목표로 설계했습니다.

```
UnitHealth

↓

HPChanged Event

↓

HPBar

↓

UI 갱신
```

Unit은 자신의 HP만 관리하며 UI의 존재를 알지 않습니다.

HPBar는 UnitHealth가 제공하는 현재 HP 정보를 구독하여 화면을 갱신합니다.

이를 통해

* 게임 로직과 UI 분리
* 테스트 용이성
* UI 교체 시 게임 코드 수정 없음

이라는 장점을 얻을 수 있습니다.

---

# 전체 실행 흐름

```
BattleManager

↓

WaveSystem

↓

MinionSpawner

↓

ObjectPool

↓

Unit 생성

↓

LaneFollower

↓

NavigationAgent

↓

적 탐색

↓

Combat

↓

Health

↓

사망 처리
```

---

# 설계 시 고려한 사항

## 객체의 책임 분리

하나의 클래스가 여러 역할을 수행하지 않도록 구성했습니다.

예를 들어

* 공격은 Combat
* 체력은 Health
* 능력치는 Stats
* 이동은 Navigation

으로 각각의 책임을 분리했습니다.

---

## 확장성

향후

* Boss
* Neutral Unit

등이 추가되더라도 기존 구조를 최대한 재사용할 수 있도록 설계했습니다.

새로운 Unit은 기존 공통 기능을 이용하면서 자신만의 규칙만 구현하도록 의도했습니다.

---

## 성능 고려

미니언은 게임 중 반복적으로 생성 및 제거되는 객체이므로 Object Pool을 사용하여 GC 발생과 Instantiate/Destroy 비용을 줄이도록 설계했습니다.

Navigation 또한 Grid 기반으로 구성하여 경로 탐색을 일관된 방식으로 수행할 수 있도록 했습니다.

---

# 범위에서 제외한 내용

구조 설계를 확인하기 위한 목적으로 제작하였으며 

과도한 추상화보다는 현재 프로젝트에 적합한 수준의 설계를 우선했습니다.

---

# 마무리

**유지보수성과 확장성을 고려한 객체지향 설계**를 목표로 하였습니다.

실제 프로젝트에서는 새로운 유닛이나 기능이 지속적으로 추가되는 경우가 많기 때문에, 공통 기능을 재사용하면서 각 객체가 자신의 책임만 수행하는 구조를 만드는 데 중점을 두었습니다.
