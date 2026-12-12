# TouhouAncients Mod — Copilot 工作区指令

## 核心行为准则
- **不准擅自回答我从未提出的问题**：只回应我明确提出的请求，不自问自答，不解释我没问的东西。
- **不准擅自修改我的方案**：修改代码前必须先说明打算做什么，获得我同意后再动手。不得在未告知的情况下直接修改代码。
- **不准擅自创建 / 覆盖 / 删除 / 移动我的文件**：没有我明确同意，禁止新建、覆盖、删除、移动或重命名工作区（含 `d:\STS2Mod` 及其上级）内的任何文件——包括 `images/` 等美术素材、本地化、文档、`.import`、脚本。**写入前必须先确认目标路径是否已存在**，已存在的文件一律先问我，哪怕只是"顺手生成一张图"。
- **动手前先交文件清单**：每次改动前先列出「要新建 / 修改 / 删除哪些文件、各自打算怎么做、是否需要覆盖已有文件」，等我答复后再执行；不允许边说边改。
- **项目外文件必须先问**：需要读取或使用工作区（本仓库）之外的路径时——游戏安装目录、创意工坊、其它 Mod 工程、用户配置与日志、其它盘符目录等——必须先说明「要查哪些文件、为什么查」，等我明确同意后再动手；未获同意不得自行越界访问。
 - **未看到原始要求时先告知**：如果你没有看到（或不确定）我提供的策划或指示，你应该先告诉我，而不是未经我的许可自己设计遗物并实现。
- **不准擅自改动游戏文案**：本地化文本（标题、描述、flavor、提示等）的**文字增删改**必须先问我并获同意才能动手；只有富文本标记（`[gold]`、`[blue]`、`[red]` 等）可以直接补。
- **严禁操作 Git**：绝对禁止在未经明确允许的情况下执行任何 git 操作，包括但不限于 `git reset`、`git checkout`、`git stash`、`git add`、`git commit`、`git push`、`git merge`、`git rebase`。不可操作暂存区或任何涉及 git 历史、索引的行为。
- **部分暂存的文件禁止整文件连带提交**：`git status` 显示 `MM` 时，严·厉·禁·止执行 `git commit -- <路径>` / `git commit <路径>` / `git commit -a` —— 它们记录的是**工作区内容**，会把未暂存改动一起写进历史；只能 `git add <路径>` 补成完整后再提交，且**必须提前告知**用户「该文件还有未暂存改动，会被一并提交」。用户刻意留在本地的改动（本机路径、个人 IDE 配置等）一律保持在工作区 modified 状态：不得提交、不得覆写或"还原"掉。
- **提交信息禁止 AI 署名尾注**：任何提交都**不得**添加 `Co-authored-by: Copilot <223556219+Copilot@users.noreply.github.com>`（以及任何其它 AI / Copilot 署名行）。提交只署用户自己的 `user.name` / `user.email`，不要加 trailer。


## 第三方 Mod 解包约束
- 只在排查**第三方 mod** 兼容性/实现时解包，命令照抄 `.agents/skills/decompile-mod/SKILL.md`，不得自己找解包方法
- **严禁解包本体** `sts2.dll` 及 `data_sts2_*\` 下任何程序集；本体只查 `.agents/local.md` 的 `sts2-src`
- DLL 路径只由用户给出，不得自行遍历游戏目录 / 创意工坊找文件
- 同一条解包命令最多 2 次；第二次失败就停下报告（命令 + 退出码 + 日志尾 50 行），禁止换参数再试
- 输出/日志只写 `%TEMP%\ta-decompile\`；不解包脚本、不动游戏目录
- 单步超时 120s，已内置在脚本中，不得绕过

## 附魔开发规则
- 附魔继承 `CustomEnchantmentModel`，位于 `TouhouAncients.Scripts.Enchantment`
- 附魔会被包含在战斗 Hook 监听器中 → 可以重写 `AfterDamageGiven`, `BeforeDamageReceived` 等全局 Hook
- 附魔独有 Hook: `OnPlay`, `AfterCardPlayed`, `BeforeFlush`, `AfterCardChangedPiles`, `BeforeCardRemoved`
- 无需 `[SavedProperty]` 的附魔不用在 `Entry.cs` 注册
- 仅 Attack 牌限制: `CanEnchantCardType(CardType cardType) => cardType == CardType.Attack`
- 判断进入弃牌堆: `card.Pile?.Type == PileType.Discard`，配合 `oldPileType != PileType.Play` 排除正常打出

## 遗物开发规则
- 所有遗物继承 `TouhouAncientRelics`（继承 `CustomRelicModel`），命名空间 `TouhouAncients.Scripts.relics`
- 必须加 `[Pool(typeof(SharedRelicPool))]` 属性
- 图标路径自动解析: `res://images/icon/relics/{类名}.png`（大图标 `res://images/icon/relics/IconLarge/{类名}.png`）
- 多人模式: 每个 Hook 检查 `player != base.Owner`
- 只有 `[SavedProperty]` 字段才需要在 `Entry.cs` 注册 `InjectTypeIntoCache`
- 新 Ancient 角色: 创建在 `scripts/ancients/`，继承 `CustomAncientModel`，池子用 `MakePool` / `AncientOption<T>`
- 新 Ancient 子目录: `scripts/relics/{角色名}/`

## 运行时动态变量
- `CanonicalVars` 定义静态默认值
- `base.DynamicVars["Key"].BaseValue = value` 在 `AfterObtained` 中运行时修改
- 常用子类: `DynamicVar`, `MaxHpVar`, `HpLossVar`, `EnergyVar`, `StringVar`

## 常用命令速查
- 丢最大HP: `CreatureCmd.LoseMaxHp(new ThrowingPlayerChoiceContext(), creature, amount, isFromCard: false);`
- 加最大HP: `CreatureCmd.GainMaxHp(creature, amount);`
- 治疗: `CreatureCmd.Heal(creature, amount);`
- 选牌附魔VFX: `CardSelectCmd.FromDeckForEnchantment` + `CardCmd.Enchant<T>` + `CardCmd.Preview`
- 建牌+附魔+入牌组: `player.RunState.CreateCard` + `CardCmd.Enchant<T>` + `CardPileCmd.Add` + `CardCmd.PreviewCardPileAdd`
- 克隆奖励牌: `player.RunState.CloneCard(card)` + `reward.ModifyCard(clonedCard, this)`
- 自动打出: `CardCmd.AutoPlay(choiceContext, card, target: null)`
- 洗牌 Hook: `AfterShuffle(PlayerChoiceContext choiceContext, Player shuffler)`
- 敌人死亡 Hook: `AfterDeath(PlayerChoiceContext choiceContext, Creature creature, bool wasRemovalPrevented, float deathAnimLength)`
- 随机打乱: `list.UnstableShuffle(rng).Take(N)`
- 处理事件遗物: `ModelDb.Event<Neow>().AllPossibleOptions` 获取事件选项

## 本地化键名格式
- `TOUHOUANCIENTS-{全大写蛇形}.title` / `.description` / `.flavor`
- 附魔: `TOUHOUANCIENTS-BLOODSHED.title`
- 遗物: `TOUHOUANCIENTS-BLOOD_FANG.title`
- Ancient: `TOUHOUANCIENTS-{角色}_ANCIENT.title` / `.epithet` / `.talk....`
- **遗物的 `.description` 与 `.eventDescription` 完全一致时，省略 `.eventDescription`**

## 本地化文本规范
### 1.1 遗物附魔描述格式
拾起遗物并对牌附魔时，统一使用以下格式：
```
拾起时，（其他效果），从[gold]牌组[/gold]中选择一张(指定类型的)牌，为它[gold]附魔[/gold]：[purple]{EnchantmentName}[/purple]。
```
要点：
- 使用 `[gold]牌组[/gold]` 而非 "牌组"（不加标记）
- 使用 `为它[gold]附魔[/gold]` 而非 "为其附魔" 或其他变体
- 附魔名使用 `{EnchantmentName}` 动态变量（`StringVar`），而非硬编码

### 1.2 生命相关术语
- 统一使用 **"最大生命"**，禁止使用 "体力上限"

## 文档维护规则
- 每次开发新功能后，将新发现的模式/方法/路径追加到 `docs/项目参考.md` 对应章节
- 所有参考/模式查询应优先查阅 `docs/项目参考.md` 和仓库记忆，**不要直接去 STS2 源码翻找 Hook 或其他已有记录的 API**
- **游戏文案完整书写**：本地化描述、文本必须完整，不得省略或简写（富文本标记除外）

## 注释规范（强制）
- **注释一律缩写**：只写「为什么这么做」和坑点，不复述代码本身；能从代码看懂的一律不写
- 优先单行 `//`；单个注释块不超过 2~3 行，超了就删到只剩关键信息
- `///` 摘要一句话说清即可；**禁止写用法示例、背景科普、参数逐条说明**
- 例外：本地化 json、游戏内描述文本仍按「游戏文案完整书写」处理，不受此条约束

## 翻译工作流
- 每次收到翻译请求后，必须：
  1. 将翻译结果同步写入 `eng/{文件名}` 和 `jpn/{文件名}`：`eng` 译英文，`jpn` **直接由 zhs 译成正常日语**（不再拿英文填充）
  2. 日语术语优先套用 STS2 原版日文（`.agents/local.md` 的 `sts2-src` 下 `localization\jpn\`，现为 0.115 源码区），不得自创译名；原版无对应时在记录里说明译法依据
  3. 在对应的翻译记录文档（如 `docs/relic翻译.md`、`docs/ancients翻译.md`）中记录翻译结果（eng / jpn 分别记录）
- **新增 zhs 文本时**：除非我明确要求翻译，否则不要自动补 `eng` / `jpn`。
- **修改 zhs 文本时**：若 `eng` 里已有对应键，必须先问我「是否要改、新英文文案是什么」，等我确认后再动 `eng`；`jpn` 按改动后的中文独立重译，不跟随英文。`eng` 里没有对应键就不用改。
