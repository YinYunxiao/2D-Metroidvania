# 2D Metroidvania 游戏项目

## 项目概述

基于 Unity 2022.3 开发的 2D 银河恶魔城（Metroidvania）类型游戏，实现了完整的角色控制系统、敌人AI、技能系统、装备系统和游戏状态管理。项目采用面向对象设计模式，具有良好的代码架构和可扩展性。

## 核心功能

### 1. 角色控制系统
- **状态机架构**：采用有限状态机（FSM）管理角色状态，支持状态间的平滑切换
- **移动系统**：基础移动、跳跃、冲刺、墙滑、墙跳等动作
- **攻击系统**：三段连击系统，支持连击计时和伤害加成
- **物理交互**：基于 Physics2D 的地面检测、墙壁检测和攻击范围检测

```csharp
// 状态机初始化示例
idleState = new PlayerIdleState(this, stateMachine, "Idle");
moveState = new PlayerMoveState(this, stateMachine, "Move");
jumpState = new PlayerJumpState(this, stateMachine, "Jump");
```

### 2. 敌人AI系统
- **敌人管理**：动态生成敌人，支持最大数量限制和死亡清理
- **敌人状态机**：独立的敌人状态管理，支持巡逻、追击、攻击等行为
- **战斗交互**：支持伤害计算、击退效果、元素效果（冰冻、燃烧）

### 3. 技能系统
- **技能基类**：统一的技能接口，支持冷却时间、持续时间、解锁状态管理
- **技能类型**：
  - **冲刺（Dash）**：快速位移技能，可触发分身效果
  - **分身（Clone）**：创建玩家分身，协同攻击
  - **投掷剑（ThrowSword）**：远程攻击技能
  - **连击投掷（ThrowSwordCombo）**：强化版投掷技能
  - **冻结敌人（FreezeEnemy）**：控制类技能，冻结周围敌人

### 4. 装备与物品系统
- **装备类型**：武器、护甲、药水等，每种装备具有独特效果
- **属性系统**：支持基础值、装备修改器、物品修改器的多层属性计算
- **物品效果**：装备触发效果，如攻击时附加伤害、受伤时减伤等
- **物品掉落**：敌人死亡掉落物品，玩家拾取机制

```csharp
// 属性计算示例
public float GetValue()
{
    value = baseValue;
    foreach (float modifier in equipmentModifiers)
        value += modifier;
    foreach (float modifier in baseModifiers)
        value *= modifier;
    return value;
}
```

### 5. 游戏状态管理
- **状态机架构**：游戏全局状态管理，支持播放、暂停状态切换
- **存档系统**：游戏数据序列化与反序列化（JSON格式）
- **UI管理**：暂停界面、技能界面、装备界面等

## 技术架构

### 设计模式
- **单例模式**：PlayerManager、SkillManager、Inventory等全局管理器
- **状态模式**：PlayerStateMachine、EnemyStateMachine、GameStateMachine
- **继承多态**：Character基类派生Player和Enemy，支持扩展

### 核心类结构
```
Character (基类)
├── Player (玩家)
│   ├── PlayerStateMachine
│   ├── PlayerStats
│   └── PlayerFX
└── Enemy (敌人)
    ├── EnemyStateMachine
    ├── EnemyStats
    └── EnemyFX

Skill (技能基类)
├── Dash
├── Clone
├── ThrowSword
├── ThrowSwordCombo
└── FreezeEnemy

GameState (游戏状态基类)
├── GamePlayingState
└── GamePauseState
```

### 关键技术点
- **物理系统**：Rigidbody2D + Physics2D射线检测，实现精确的碰撞和交互
- **动画系统**：Animator状态机驱动角色动画，支持动画事件触发
- **属性系统**：可扩展的Stats类，支持动态属性修改和计算
- **事件系统**：基于Unity事件和委托的松耦合通信

## 项目结构

```
Assets/
├── Script/
│   ├── Character/          # 角色相关脚本
│   │   ├── Player/         # 玩家控制、状态、动画
│   │   ├── Enemy/          # 敌人AI、状态、生成
│   │   └── Character.cs    # 角色基类
│   ├── Skills/             # 技能系统
│   ├── Controllers/        # 特殊控制器（冰火、雷电）
│   ├── Inventroy/          # 物品与装备系统
│   ├── UI/                 # 用户界面
│   ├── Save&Load/          # 存档系统
│   ├── GameState/          # 游戏状态管理
│   └── Weapon/             # 武器系统
├── Scenes/                 # 游戏场景
├── Graphics/               # 图形资源
├── Prefabs/                # 预制体
└── Resources/              # 动态加载资源
```

## 开发环境

- **引擎版本**：Unity 2022.3.62f3c1
- **编程语言**：C#
- **目标平台**：PC（Windows）
- **物理引擎**：Unity Physics2D
- **动画系统**：Unity Animator

## 项目亮点

1. **清晰的架构设计**：采用状态机模式，代码结构清晰，易于维护和扩展
2. **完整的战斗系统**：包含连击、技能、装备效果等完整的战斗机制
3. **可扩展的属性系统**：支持多层属性修改，便于添加新装备和效果
4. **良好的代码组织**：模块化设计，各系统职责明确，耦合度低
5. **丰富的游戏机制**：包含移动、战斗、技能、装备、存档等完整游戏功能


## 如何运行

1. 使用 Unity 2022.3 或更高版本打开项目
2. 打开 `Assets/Scenes/GameScene.unity` 场景
3. 点击 Play 按钮运行游戏

## 操作说明

- **移动**：A/D 键或方向键
- **跳跃**：空格键
- **冲刺**：Shift 键
- **攻击**：鼠标左键
- **使用药水**：Q 键
- **暂停**：ESC 键

## 项目总结

本项目展示了完整的2D游戏开发流程，从角色控制到战斗系统，从技能设计到装备管理。通过状态机模式和面向对象设计，实现了清晰、可扩展的游戏架构。项目涵盖了游戏开发的核心要素，包括物理交互、动画控制、状态管理、UI系统等，是一个功能完整、架构清晰的2D Metroidvania游戏项目。