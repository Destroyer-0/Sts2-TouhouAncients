# monsters.json / encounters.json / cards.json / powers.json 翻译记录（怪物相关）

> 翻译依据：`zhs/*.json` → `eng/*.json`（英文）与 `jpn/*.json`（日语，以 zhs 为源独立翻译）
> 规则参考：`.agents/skills/translate/SKILL.md`、`docs/翻译术语表.md`

---

## 博丽灵梦（怪物 + 挑战遭遇 + 状态卡牌 + 固有能力）

### 怪物：`TOUHOUANCIENTS-HAKUREI_REIMU_MONSTER`

#### 中文原文
```json
"TOUHOUANCIENTS-HAKUREI_REIMU_MONSTER.name": "博丽灵梦",
"TOUHOUANCIENTS-HAKUREI_REIMU_MONSTER.moves.DREAM_SEAL.title": "梦想封印",
"TOUHOUANCIENTS-HAKUREI_REIMU_MONSTER.moves.OCTAGONAL_BINDING_ARRAY.title": "八方鬼缚阵",
"TOUHOUANCIENTS-HAKUREI_REIMU_MONSTER.moves.SEALING_NEEDLE.title": "封魔针",
"TOUHOUANCIENTS-HAKUREI_REIMU_MONSTER.moves.TENBU_HURRICANE_KICK.title": "阴阳玉",
"TOUHOUANCIENTS-HAKUREI_REIMU_MONSTER.moves.SUBSPACE_ACUPRESSURE.title": "降神",
"TOUHOUANCIENTS-HAKUREI_REIMU_MONSTER.moves.FANTASY_NATURE.title": "梦想天生"
```

#### 英文翻译
| 字段 | 翻译 |
|------|------|
| `.name` | `Reimu Hakurei` |
| `.moves.DREAM_SEAL.title` | `Dream Seal` |
| `.moves.OCTAGONAL_BINDING_ARRAY.title` | `Octagonal Binding Array` |
| `.moves.SEALING_NEEDLE.title` | `Sealing Needle` |
| `.moves.TENBU_HURRICANE_KICK.title` | `Yin-Yang Orb` |
| `.moves.SUBSPACE_ACUPRESSURE.title` | `Divine Descent` |
| `.moves.FANTASY_NATURE.title` | `Fantasy Nature` |

### 遭遇：`TOUHOUANCIENTS-HAKUREI_REIMU_ENCOUNTER`

#### 中文原文
```json
"TOUHOUANCIENTS-HAKUREI_REIMU_ENCOUNTER.title": "博丽灵梦",
"TOUHOUANCIENTS-HAKUREI_REIMU_ENCOUNTER.loss": "即便没有符卡规则，[gold]{encounter}[/gold]的实力依然不容置喙。"
```

#### 英文翻译
| 字段 | 翻译 |
|------|------|
| `.title` | `Reimu Hakurei` |
| `.loss` | `Even without the spell card rules, the strength of [gold]{encounter}[/gold] is beyond question.` |

### 状态卡牌：`TOUHOUANCIENTS-DREAM_SEAL_WABI` / `TOUHOUANCIENTS-DREAM_SEAL_SABI`

#### 中文原文
```json
"TOUHOUANCIENTS-DREAM_SEAL_WABI.title": "梦想封印·侘",
"TOUHOUANCIENTS-DREAM_SEAL_WABI.description": "你在本回合失去[blue]1[/blue]点[gold]敏捷[/gold]。如果这张牌在你的手中，你不能打出技能牌。",
"TOUHOUANCIENTS-DREAM_SEAL_WABI.descriptionUpgraded": "你在本回合失去[blue]{Amount:diff()}[/blue]点[gold]敏捷[/gold]。如果这张牌在你的手中，你不能打出技能牌。",
"TOUHOUANCIENTS-DREAM_SEAL_SABI.title": "梦想封印·寂",
"TOUHOUANCIENTS-DREAM_SEAL_SABI.description": "你在本回合失去[blue]1[/blue]点[gold]力量[/gold]。如果这张牌在你的手中，你不能打出攻击牌。",
"TOUHOUANCIENTS-DREAM_SEAL_SABI.descriptionUpgraded": "你在本回合失去[blue]{Amount:diff()}[/blue]点[gold]力量[/gold]。如果这张牌在你的手中，你不能打出攻击牌。"
```

#### 英文翻译
| 字段 | 翻译 |
|------|------|
| `DREAM_SEAL_WABI.title` | `Dream Seal: Wabi` |
| `DREAM_SEAL_WABI.description` | `Lose [blue]1[/blue] [gold]Dexterity[/gold] this turn. While this card is in your [gold]Hand[/gold], you cannot play Skill cards.` |
| `DREAM_SEAL_WABI.descriptionUpgraded` | `Lose [blue]{Amount:diff()}[/blue] [gold]Dexterity[/gold] this turn. While this card is in your [gold]Hand[/gold], you cannot play Skill cards.` |
| `DREAM_SEAL_SABI.title` | `Dream Seal: Sabi` |
| `DREAM_SEAL_SABI.description` | `Lose [blue]1[/blue] [gold]Strength[/gold] this turn. While this card is in your [gold]Hand[/gold], you cannot play Attack cards.` |
| `DREAM_SEAL_SABI.descriptionUpgraded` | `Lose [blue]{Amount:diff()}[/blue] [gold]Strength[/gold] this turn. While this card is in your [gold]Hand[/gold], you cannot play Attack cards.` |

### 固有能力：`TOUHOUANCIENTS-INDISCRIMINATE_SUBJUGATION_POWER`

#### 中文原文
```json
"TOUHOUANCIENTS-INDISCRIMINATE_SUBJUGATION_POWER.title": "无差别降伏",
"TOUHOUANCIENTS-INDISCRIMINATE_SUBJUGATION_POWER.description": "每使用梦想天生以外的技能造成7次未被格挡的伤害，下一次意图切换至梦想天生。",
"TOUHOUANCIENTS-INDISCRIMINATE_SUBJUGATION_POWER.smartDescription": "每使用梦想天生以外的技能造成[blue]{Amount}[/blue]次未被格挡的伤害，下一次意图切换至[gold]梦想天生[/gold]。"
```

#### 英文翻译
| 字段 | 翻译 |
|------|------|
| `.title` | `Indiscriminate Subjugation` |
| `.description` | `After dealing [blue]7[/blue] instances of unblocked damage with any skill other than Fantasy Nature, switch the next intent to Fantasy Nature.` |
| `.smartDescription` | `After dealing [blue]{Amount}[/blue] instances of unblocked damage with any skill other than Fantasy Nature, switch the next intent to [gold]Fantasy Nature[/gold].` |

### Neta / 文化梗说明
- **「梦想天生」（Fantasy Nature）** — 东方 Project 灵梦的经典符卡，此处使用官方英译。
- **「梦想封印」（Dream Seal）** — 灵梦的基础符卡，术语表中已存在（cards.json），保持一致。
- **「封魔针」（Sealing Needle）** — 与灵梦遗物「封魔针」译名一致。
- **「无差别降伏」** — 灵梦的固有能力名，取自其战斗风格"不分敌我地退治"。
- **侘/寂（Wabi/Sabi）** — 取自日本美学概念"侘寂"，保留日语罗马音作为英文标题。
- **「倒映」「残影」「翱翔」「无实体」** — 使用 STS2 原版 Power 译名（Reflect / Blur / Soar / Intangible）。

---

## 增量更新（2026-08-06，基于提交 c188fbc 之后）

### 依神姐妹怪物键名变更

> `TOUHOUANCIENTS-YORIGAMI_JOON.*` / `TOUHOUANCIENTS-YORIGAMI_SHION.*` → 加 `_MONSTER` 后缀（`YORIGAMI_JOON_MONSTER.*`、`YORIGAMI_SHION_MONSTER.*`），英文值不变。

### 雾雨魔理沙怪物：补全

| 键 | 中文 | English |
|------|------|---------|
| `KIRISAME_MARISA_MONSTER.name` | 雾雨魔理沙 | Marisa Kirisame |
| `KIRISAME_MARISA_MONSTER.moves.ESCAPE_VELOCITY.title` | 逃逸速度 | Escape Velocity |
| `KIRISAME_MARISA_MONSTER.moves.STELLAR_FANTASY.title` | 星尘幻想 | Stellar Fantasy |
| `KIRISAME_MARISA_MONSTER.moves.BLACK_HOLE_EDGE.title` | 黑洞边缘 | Black Hole Edge |
| `KIRISAME_MARISA_MONSTER.moves.FUNGUS_EXPERT.title` | 菌菇培育 | Mushroom Cultivation |
| `KIRISAME_MARISA_MONSTER.moves.FUNGUS_EXPERT.banter` | 蘑菇是怎么也吃不腻的！ | I never get tired of mushrooms! |
| `KIRISAME_MARISA_MONSTER.moves.MASTER_SPARK_CHARGE.title` | 极限火花·蓄力 | Master Spark: Charge |
| `KIRISAME_MARISA_MONSTER.moves.MASTER_SPARK_CHARGE.banter` | [gold]嘿嘿，[jitter]要来喽~[/jitter][/gold] | [gold]Hehe, [jitter]here it comes~[/jitter][/gold] |
| `KIRISAME_MARISA_MONSTER.moves.MASTER_SPARK.title` | 极限火花 | Master Spark |

### 奇幻蘑菇：键名变更 + 补全

| 键 | 中文 | English |
|------|------|---------|
| `FANTASY_MUSHROOM_MONSTER.name` | 奇幻蘑菇 | Fantasy Mushroom |
| `FANTASY_MUSHROOM_MONSTER.moves.HEAL.title` | 生长 | Grow |

### 遭遇补全（encounters.json）

| 键 | title | loss |
|------|-------|------|
| KIRISAME_MARISA_ENCOUNTER | Marisa Kirisame | {character} fell before the dazzling, overwhelming firepower of [gold]{encounter}[/gold]. |
| WATARI_NINA_ENCOUNTER | Nina Watari | {character} lost the will to fight amid the conspiracy theories touted by [gold]{encounter}[/gold]. |
| KOTIYA_SANAE_ENCOUNTER | Sanae Kochiya | {character} failed to bring about a miracle great enough to overcome [aqua]the living god[/aqua] [gold]{encounter}[/gold]. |
| REMILIA_SCARLET_ENCOUNTER | Remilia Scarlet | {character}'s fate was conquered by the majesty of [red]{encounter}[/red]. |
| KOMEJI_SATORI_ENCOUNTER | Satori Komeji | [gold]{encounter}[/gold] saw through every intention of {character}. |
| HINANAWI_TENSHI_ENCOUNTER | Tenshi Hinanawi | {character} lowered their proud head before [gold]{encounter}[/gold]. |
| INABA_TEWI_ENCOUNTER | Tewi Inaba | {character} stepped right into a trap long prepared by [gold]{encounter}[/gold]. |
| KIJIN_SEIJA_ENCOUNTER | Seija Kijin | [gold]{encounter}[/gold] flipped the scales tipping toward {character}'s victory. |
| MEDICINE_MELANCHOLY_ENCOUNTER | Medicine Melancholy | {character} slumbers in [gold]{encounter}[/gold]'s sea of lily of the valley. |
| HOURAISAN_KAGUYA_ENCOUNTER | Kaguya Houraisan | {character} fell to their knees before the allure and riddles of [gold]{encounter}[/gold]. |
| HOURAISAN_KAGUYA_ENCOUNTER.loss.mokou | （妹红彩蛋） | Just a single grain in the [gold]endless fate of deadly duels[/gold]. |
| SAIGYOUJI_YUYUKO_ENCOUNTER | Yuyuko Saigyouji | [gold]{encounter}[/gold] brought [purple]death[/purple] itself to {character}. |
| JUNKO_ENCOUNTER | Junko | {character} submitted to the absolute power of [gold]{encounter}[/gold]. |
| TOUTETSU_YUUMA_ENCOUNTER | Yuuma Toutetsu | [gold]{encounter}[/gold] melted {character} into the sea of oil as just another piece of organic matter. |
| FUTATSUIWA_MAMIZOU_ENCOUNTER | Mamizou Futatsuiwa | {character} was spun dizzy by the tricks of [gold]{encounter}[/gold] and her underlings. |

### 能力更新（powers.json）

| 键 | 变更 |
|------|------|
| UNFORTUNATE_POWER | 数值 5/10 → 6/6，`{Amount2}` → `{Amount}`（zhs 同改） |
| MAGICIAN_POWER（新增） | 普通的魔法使 → Ordinary Magician：When preparing to fire [gold][jitter]Master Spark[/jitter][/gold], each mushroom on the field grants Marisa [blue]10[/blue] [gold]Vigor[/gold].\n[gold]The most important thing in danmaku is firepower [sine]Da☆Ze[/sine]![/gold] |

### 普通的魔法使（2026-09-08 新增回血效果，eng/jpn 同步）
- 效果新增：准备发射极限火花时，场上每存在一个蘑菇，魔理沙恢复生命并提供活力（生命数值按幕：2 幕 7 / 3 幕 16）
- zhs 措辞由「场上的每个蘑菇为魔理沙提供活力」改为「场上每存在一个蘑菇，魔理沙恢复生命并获得活力」
- 新增动态变量 `{Heal}`（每蘑菇恢复值，`MagicianPower` 新增 `Heal` 动态变量，运行时按幕设置）
| 字段 | 翻译 |
|------|------|
| `.description` | `When preparing to fire [gold][jitter]Master Spark[/jitter][/gold], for each mushroom on the field, Marisa heals [blue]7[/blue] HP and gains [blue]10[/blue] [gold]Vigor[/gold].\n[gold]The most important thing in danmaku is firepower [sine]Da☆Ze[/sine]![/gold]` |
| `.smartDescription` | `When preparing to fire [gold][jitter]Master Spark[/jitter][/gold], for each mushroom on the field, Marisa heals [blue]{Heal}[/blue] HP and gains [blue]{Amount}[/blue] [gold]Vigor[/gold].\n[gold]"The most important thing in danmaku is firepower [sine]Da☆Ze[/sine]!"[/gold]` |
| I_WILL_RETURN_IT_POWER（新增） | 我会还给你的！→ I'll Return It!：When preparing to fire [gold][jitter]Master Spark[/jitter][/gold], return the stolen cards.\n"Heheh, just take them once I'm dead and gone." |
| FUNGAL_POWER（改名） | 菌类 → 共生 → 孢子喷发 → Spore Eruption：On death, add [blue]3[/blue] [gold]Spore Mind[/gold]s into the player's [gold]Discard Pile[/gold].（孢子心灵 → Spore Mind，与 MUSHROOM_BENTO 遗物一致） |

### 怪物图鉴"先古之民"分区标题（新增）

| 键 | 中文 | English |
|------|------|---------|
| `ANCIENT_SECTION.title` | 先古之民 | Ancients |

---

## 增量更新（2026-08-07，基于提交 6414515d 之后）

### 雾雨魔理沙怪物：新增技能台词

| 键 | 中文 | English |
|------|------|---------|
| `KIRISAME_MARISA_MONSTER.moves.ESCAPE_VELOCITY.banter` | 我会还给你的！ | I'll return it! |

### 能力更新（powers.json）

| 键 | 变更 |
|------|------|
| `I_WILL_RETURN_IT_POWER.title` | 我会还给你的！→ **魔理沙偷走了重要的东西** → Marisa Stole the Precious Thing（ZUN 名曲英文名） |
| `INDISCRIMINATE_SUBJUGATION_POWER.smartDescription` | `{Amount}` → `{HitsLeft}`（zhs 同改，仅变量名替换） |

### 状态卡牌更新（cards.json）

| 键 | 变更 |
|------|------|
| `DREAM_SEAL_WABI.description` | `[blue]1[/blue]` → `[blue]{Amount}[/blue]`；删除 `descriptionUpgraded` |
| `DREAM_SEAL_SABI.description` | `[blue]1[/blue]` → `[blue]{Amount}[/blue]`；删除 `descriptionUpgraded` |

---

## 增量更新（2026-08-12）

### 博丽灵梦怪物：技能改名 + 战斗逻辑调整

| 键 | 变更 |
|------|------|
| `HAKUREI_REIMU_MONSTER.moves.TENBU_HURRICANE_KICK.title` | 天霸风神脚 → 阴阳玉 → Yin-Yang Orb（zhs 已改，eng/jpn 同步） |
| `HAKUREI_REIMU_MONSTER.moves.SUBSPACE_ACUPRESSURE.title` | 亚空点穴 → 降神 → Divine Descent（zhs 已改，eng/jpn 同步） |

战斗逻辑（`HakureiReimuMonster.cs`）：

- 阴阳玉：移除进入翱翔效果，仅保留 2 段伤害。
- 降神：移除获得无实体，改为使梦想天生计数减少 3（`IndiscriminateSubjugationPower.DecreaseHitsLeft(3)`），保留获得 2 点力量。
- 梦想天生：意图切换到梦想天生时同步获得翱翔（含首次固定的梦想天生，即战斗开场在 `AfterAddedToRoom` 进入），释放（执行）后移除翱翔。
- 翱翔仅于释放梦想天生时移除；若灵梦被眩晕导致梦想天生未释放，翱翔保持不移除（合理保留，无兜底清理）。

---

## 增量更新（2026-08-21，基于提交 c15dd92 之后，全量同步）

### 博丽灵梦怪物：技能改名（monsters.json）

| 键 | 变更 |
|------|------|
| `HAKUREI_REIMU_MONSTER.moves.SUBSPACE_ACUPRESSURE.title` | 降神 → 降神仪式 → Divine Descent Ritual（zhs 已改，eng/jpn 同步） |

### 新怪物：饕餮尤魔（monsters.json）

| 键 | 中文 | English |
|------|------|---------|
| `TOUTETSU_YUUMA_MONSTER.name` | 饕餮尤魔 | Yuuma Toutetsu |
| `TOUTETSU_YUUMA_MONSTER.moves.FIVE_DIFFICULT_PROBLEMS.title` | 无尽贪婪 | Endless Greed |
| `TOUTETSU_YUUMA_MONSTER.moves.PALE_WHITE_WATERFALL.title` | 饕餮盛宴 | Glutton's Feast |
| `TOUTETSU_YUUMA_MONSTER.moves..title` | 剖心撕肉 | Gutting Hearts, Rending Flesh |
| `TOUTETSU_YUUMA_MONSTER.moves.FALSE_MOON.title` | 剔骨啖髓 | Stripping Bones, Devouring Marrow |
| `TOUTETSU_YUUMA_MONSTER.moves.ETERNAL_NIGHT_RETURN.title` | 混沌炼狱 | Chaos Purgatory |

### 新怪物：西行寺幽幽子（monsters.json）

| 键 | 中文 | English |
|------|------|---------|
| `SAIGYOUJI_YUYUKO_MONSTER.name` | 西行寺幽幽子 | Yuyuko Saigyouji |
| `SAIGYOUJI_YUYUKO_MONSTER.moves.FIVE_DIFFICULT_PROBLEMS.title` | 亡我乡 | Vanished Homeland |
| `SAIGYOUJI_YUYUKO_MONSTER.moves.PALE_WHITE_WATERFALL.title` | 蝶妄想 | Butterfly Delusion |
| `SAIGYOUJI_YUYUKO_MONSTER.moves..title` | 悉皆彷徨 | All-Pervading Wandering |
| `SAIGYOUJI_YUYUKO_MONSTER.moves.FALSE_MOON.title` | 完全墨染的樱花 | Fully Ink-Dyed Cherry Blossoms |
| `SAIGYOUJI_YUYUKO_MONSTER.moves.REPAIR.title` | 西行寺无余涅槃 | Saigyouji's Nirvana Without Remainder |
| `SAIGYOUJI_YUYUKO_MONSTER.moves.FINAL.title` | 反魂蝶·八分咲 | Soul-Returning Butterfly: Eight-Tenths Bloom |

### 辉夜怪物补译（monsters.json，此前 eng/jpn 缺失）

| 键 | 中文 | English |
|------|------|---------|
| `HOURAISAN_KAGUYA_MONSTER.name` | 蓬莱山辉夜 | Kaguya Houraisan |
| `HOURAISAN_KAGUYA_MONSTER.MOKOU_BANTER` | 和你的难题一起见鬼去吧！ | Go to hell with your difficult problems! |
| `HOURAISAN_KAGUYA_MONSTER.moves.FIVE_DIFFICULT_PROBLEMS.title` | 五道难题 | Five Difficult Problems |
| `HOURAISAN_KAGUYA_MONSTER.moves.PALE_WHITE_WATERFALL.title` | 苍白之瀑 | Pale White Waterfall |
| `HOURAISAN_KAGUYA_MONSTER.moves.FALSE_MOON.title` | 虚假之月 | False Moon |
| `HOURAISAN_KAGUYA_MONSTER.moves.ETERNAL_NIGHT_RETURN.title` | 永夜归返 | Eternal Night Return |

### 遭遇补充（encounters.json）

| 键 | 中文 | English |
|------|------|---------|
| `HOURAISAN_KAGUYA_ENCOUNTER.loss.mokou` | 只是那[gold]永无尽头的死斗宿命[/gold]中的一粟而已。 | Just a single grain in the [gold]endless fate of deadly duels[/gold]. |
| `HOURAISAN_KAGUYA_ENCOUNTER.bgm` | 竹取飞翔　～ Lunatic Princess | Flight of the Bamboo Cutter ~ Lunatic Princess |
| `SAIGYOUJI_YUYUKO_ENCOUNTER.youmu` | [gold]{encounter}[/gold]面对{character}并没有放水。 | [gold]{encounter}[/gold] did not go easy on {character}. |

### 卡牌补充（cards.json）

| 键 | 中文 | English |
|------|------|---------|
| `PURE_HELL_OF_BULLETS.selectionScreenPrompt` | 选择要[gold]变化[/gold]的牌。 | Choose cards to [gold]Transform[/gold]. |

### 能力（powers.json）

| 键 | 变更 |
|------|------|
| `PRINCESS_PUZZLE_POWER` | 描述中"为她"→"为[gold]蓬莱山辉夜[/gold]"，补译 title/description/smartDescription → Princess's Puzzle |
| `BLAZING_BODY_POWER` | 补译 title/description/smartDescription → Scorching Body |
| `DECREASE_DRAW_CARDS_NEXT_TURN_POWER` | 新增 title「幻月」→ Phantom Moon；description/smartDescription 参照原版 MIND_ROT（draw fewer card 句式） |

## 增量更新（2026-08-28，基于提交 9e05930 之后）

### 雾雨魔理沙怪物：技能改名（monsters.json）

| 键 | 变更 |
|------|------|
| `KIRISAME_MARISA_MONSTER.moves.BLACK_HOLE_EDGE.title` | 黑洞边缘 → 坍缩魔瓶 → Collapsing Bottle（zhs 已改，eng/jpn 同步） |

### 饕餮尤魔怪物：招式键名重命名（monsters.json）

招式键名从借用辉夜的 `FIVE_DIFFICULT_PROBLEMS` 等改名为独立键名，英文值不变。

| 旧键名 | 新键名 | 中文 | English |
|------|------|------|---------|
| `FIVE_DIFFICULT_PROBLEMS.title` | `GREED.title` | 无尽贪妄 | Endless Greed |
| `PALE_WHITE_WATERFALL.title` | `TOUTETSU_FEAST.title` | 饕餮盛宴 | Glutton's Feast |
| `..title` | `CUT_HERAT.title` | 剖心撕肉 | Gutting Hearts, Rending Flesh |
| `FALSE_MOON.title` | `DRINK_BLOOD.title` | 剔骨啖髓 | Stripping Bones, Devouring Marrow |
| `ETERNAL_NIGHT_RETURN.title` | `CHAOS_HELL.title` | 混沌炼狱 | Chaos Purgatory |

### 辉夜怪物补译（monsters.json）

| 键 | 中文 | English |
|------|------|---------|
| `HOURAISAN_KAGUYA_MONSTER.MOKOU_BANTER2` | 看在其他人的份上……饶你一回。 | For the sake of the others... I'll spare you this once. |

### 新怪物：梅蒂欣·梅兰可莉 + 铃铃（monsters.json）

| 键 | 中文 | English |
|------|------|---------|
| `MEDICINE_MELANCHOLY_MONSTER.name` | 梅蒂欣·梅兰可莉 | Medicine Melancholy |
| `MEDICINE_MELANCHOLY_MONSTER.moves.WHITE_SNOW.title` | 皇后的甜苹果 | The Queen's Sweet Apple |
| `MEDICINE_MELANCHOLY_MONSTER.moves.NIGHTINGALE_ROSE.title` | 夜莺与玫瑰 | The Nightingale and the Rose |
| `MEDICINE_MELANCHOLY_MONSTER.moves.GLORY_THRONY_PATH.title` | 光荣的荆棘路 | The Thorny Road of Glory |
| `MEDICINE_MELANCHOLY_MONSTER.moves.OH_MY_CUTE_LINGLING.title` | 我可爱的铃铃 | My Cute Lily |
| `LINGLING_MONSTER.name` | 铃铃 | Lily |
| `LINGLING_MONSTER.moves.POISON.title` | 神经毒素 | Neurotoxin |

### 能力新增（powers.json）

| 键 | 中文 | English |
|------|------|---------|
| `POISON_DOLL_POWER` | 毒人偶 | Poison Doll |
| `GUARDING_POWER` | 烈毒护身 | Venomous Guard |
| `BLOOD_DISASTER_POWER` | 贪婪祸劫 | Avaricious Calamity |
| `HUNGRY_INSTINCT_POWER` | 饥渴摄食 | Ravenous Feeding |

> **术语说明**：`POISON_DOLL_POWER` 描述中"将[gold]毒素[/gold]加入手牌"的"毒素"指 STS2 状态牌 **Toxic**（参照 `YUAN_HEN` 卡牌 eng `add a [gold]Toxic[/gold]`），而非"中毒 Poison"层数。

### 能力描述更新（powers.json）

| 键 | 变更 |
|------|------|
| `PRINCESS_PUZZLE_POWER` | 能力改为「每道未解谜题减免辉夜失去的生命值」：description 硬编码 `[blue]6[/blue]`；smartDescription 用 `{Amount}`（每道减伤）与 `{HpLossReduction}`（总减伤，键名同原版 `TUNGSTEN_ROD`），eng/jpn 同步 |
| `YUAN_CHOU_POWER` | description/smartDescription 中"来源"→`[gold]{Applier}[/gold]`，eng/jpn 已同步 |

---

## 增量更新（2026-08-31）：梦想封印·侘/寂 → 封魔阵 + 封印侵蚀

### 卡牌重做（cards.json + 代码）

删除状态卡牌 `TOUHOUANCIENTS-DREAM_SEAL_WABI`（梦想封印·侘）与 `TOUHOUANCIENTS-DREAM_SEAL_SABI`（梦想封印·寂），合并为一张新状态牌：

| 键 | 中文 |
|------|------|
| `TOUHOUANCIENTS-SEAL_CIRCLE.title` | 封魔阵 |
| `TOUHOUANCIENTS-SEAL_CIRCLE.description` | `{SealedText}`（由代码动态填充，见下） |
| `TOUHOUANCIENTS-SEAL_CIRCLE.descriptionIdle` | 被消耗时，解除对应卡牌的封印状态。 |
| `TOUHOUANCIENTS-SEAL_CIRCLE.descriptionSealed` | 被消耗时，解除{Card}的封印状态。 |

描述三态（`SealCircle.AddExtraArgsToDescription` 从本地化表读取，覆盖 `SealedText` 变量）：
- 非战斗（图鉴/牌组）：读 `descriptionIdle`。
- 战斗中已配对：读 `descriptionSealed`，`{Card}` 替换为被封印牌名。
- 战斗中未配对（无合法目标）：空白。

悬停显示：战斗中已配对时，`ExtraHoverTips` 用 `HoverTipFactory.FromCard(_sealedCard)` 展示被封印牌的卡面悬停。

### 新侵蚀（afflictions.json）

| 键 | 中文 |
|------|------|
| `TOUHOUANCIENTS-SEALED.title` | 封印 |
| `TOUHOUANCIENTS-SEALED.description` | 无法被打出。其对应的[gold]封魔阵[/gold]被消耗后，解除封印。 |

悬停显示：被封印的牌悬停时，`Sealed.ExtraHoverTips` 显示「无法打出」关键字 + 对应的封魔阵卡牌卡面（`HoverTipFactory.FromCard(_sealCircle)`）。

### 怪物逻辑（HakureiReimuMonster.cs）

- 梦想封印：造成伤害后，向每个目标玩家的**弃牌堆**加入 **3 张封魔阵**（原为抽牌堆各 1 张侘/寂）。
- 每张封魔阵加入弃牌堆时自动配对（`AfterCardEnteredCombat`）：从玩家的抽牌堆/手牌/弃牌堆中随机找一张「无侵蚀、非状态/诅咒/任务」的牌，施加「封印」侵蚀，两两对应。
- 封魔阵进消耗堆时解除对应牌封印；若被封印牌已移出游戏（`HasBeenRemovedFromState`）则跳过。
- 删除 `DreamSealWabi` / `DreamSealSabi` / `ReimuBossDreamSealStatus` 及两个临时 Power。

> **同步状态**：本次仅同步 zhs（用户要求不同步 eng/jpn，eng/jpn 暂保留旧条目）。

## 增量更新（2026-09-05，基于提交 03d562157257de8b5d7cd926ffbc74a48e21fff5）

### 封印侵蚀与封魔阵

| 键名 | English |
|------|---------|
| `TOUHOUANCIENTS-SEALED.title` | Sealed |
| `TOUHOUANCIENTS-SEALED.description` | Gain [red]Unplayable[/red]. When its corresponding [gold]Sealing Circle[/gold] is [gold]Exhausted[/gold], remove [red]Sealed[/red]. |
| `TOUHOUANCIENTS-SEAL_CIRCLE.title` | Sealing Circle |
| `TOUHOUANCIENTS-SEAL_CIRCLE.description` | `{SealedText}` |
| `TOUHOUANCIENTS-SEAL_CIRCLE.descriptionIdle` | When [gold]Exhausted[/gold], remove the [red]Sealed[/red] status from the corresponding card. |
| `TOUHOUANCIENTS-SEAL_CIRCLE.descriptionSealed` | When [gold]Exhausted[/gold], remove the [red]Sealed[/red] status from [gold]{Card}[/gold]. |

### 贪婪祸劫能力

| 键名 | English |
|------|---------|
| `TOUHOUANCIENTS-BLOOD_DISASTER_POWER.description` | For each [blue]1[/blue] [gold]Strength[/gold] you have, HP loss or [gold]Doom[/gold] applied is doubled once.\n[jitter][red]The fear, joy, sorrow, hatred, and resentment of the Blood Pool... It all feels as though it has flowed into my body![/red][/jitter] |

### 鬼人正邪怪物

| 键名 | English |
|------|---------|
| `TOUHOUANCIENTS-KIJIN_SEIJA_MONSTER.moves.FIGHT_FOR_ME.title` | Reforged Tsukumogami |
| `TOUHOUANCIENTS-KIJIN_SEIJA_MONSTER.moves.FIGHT_FOR_ME.banter1` | O forgotten cards, fight for me! |
| `TOUHOUANCIENTS-KIJIN_SEIJA_MONSTER.moves.FIGHT_FOR_ME.banter2` | Let those who abandoned you feel our power! |
| `TOUHOUANCIENTS-KIJIN_SEIJA_MONSTER.moves.FIGHT_FOR_ME.banter3` | Heaven and earth are not benevolent; they treat all things as straw dogs. Those who refuse to accept it, come with me and raise a storm of rebellion! |
| `TOUHOUANCIENTS-KIJIN_SEIJA_MONSTER.moves.DREAM_BOW.title` | Dream Bow of Heaven and Earth |
| `TOUHOUANCIENTS-KIJIN_SEIJA_MONSTER.moves.DECREE_OF_DEFIANCE.title` | Decree of Defiance |
| `TOUHOUANCIENTS-KIJIN_SEIJA_MONSTER.moves.DECREE_OF_DEFIANCE.banter1` | Let this unjust world burn! |
| `TOUHOUANCIENTS-KIJIN_SEIJA_MONSTER.moves.SLIENT_WEEPING.title` | Silent Weeping |
| `TOUHOUANCIENTS-KIJIN_SEIJA_MONSTER.moves.SLIENT_WEEPING.banter1` | Never give up! |
| `TOUHOUANCIENTS-KIJIN_SEIJA_MONSTER.moves.SLIENT_WEEPING.banter2` | It's time for you to show what you can do! |
| `TOUHOUANCIENTS-KIJIN_SEIJA_MONSTER.moves.SLIENT_WEEPING.banter3` | Once you set foot on this path of carnage, there's no turning back! |

## 增量更新（2026-09-19）：辉夜战斗台词

### 台词（monsters.json）

| 键 | 中文 | English |
|------|------|---------|
| `HOURAISAN_KAGUYA_MONSTER.moves.FIVE_DIFFICULT_PROBLEMS.banter1` | 到现在为止，已经使无数人败退的这五个难题。 | These five problems have already sent countless challengers fleeing in defeat. |
| `HOURAISAN_KAGUYA_MONSTER.moves.FIVE_DIFFICULT_PROBLEMS.banter2` | `{PlayerCount:choose(1):你\|你们}能解开几个呢？` | How many of them can you solve? |
| `HOURAISAN_KAGUYA_MONSTER.moves.ETERNAL_NIGHT_RETURN.banter` | 见识操纵永远的力量吧。 | Behold the power that commands eternity. |

### 单/多人称呼的富文本设计

- 原 `{multiplayer:你们|你}` 不是本体启用的 SmartFormat 格式化器（`LocManager.LoadLocFormatters` 只注册了 `choose` / `cond` / `plural` / `ismatch` 等），会触发格式化异常并被 `LocManager.SmartFormat` 捕获后原样返回占位符文本，因此改用 `choose`。
- 写法：`{PlayerCount:choose(1):玩家数为 1 时的文本|其余情况的文本}`，与本体 `{Amount:choose(1):...}`、`{Skills:choose(1):一|{:diff()}}` 保持一致；`choose` 按值的字符串形式比较分支键，不依赖语言文化（不会像 `plural` 那样受 zhs 复数规则影响）。
- 代码侧（`HouraisanKaguyaMonster.FiveDifficultProblemsMove`）传入变量：`line.Add("PlayerCount", base.Creature.CombatState.Players.Count);`。若忘记传变量，`choose` 无法命中分支键 `1`，文本会一直走默认分支（「你们」）。

### 播放时机（HouraisanKaguyaMonster.cs）

| 台词 | 时机 |
|------|------|
| `FIVE_DIFFICULT_PROBLEMS.banter1` | `BeforeCombatStart()`：所有怪物的显示节点生成之后、开战横幅与首回合之前触发，气泡可正常挂在辉夜身上 |
| `FIVE_DIFFICULT_PROBLEMS.banter2` | `FiveDifficultProblemsMove` 开头，每次施放都播放 |
| `ETERNAL_NIGHT_RETURN.banter` | `EternalNightReturnMove` 开头，仅首次播放（`_eternalNightReturnBanterPlayed` 标记；永夜归返在状态机循环中会重复出现） |

### 单人妹红局的差分（HouraisanKaguyaMonster.cs）

以上三条辉夜台词在**单人模式且唯一玩家为妹红**时整体跳过，不创建气泡：

- 判定属性 `ShouldSkipBanter`：`CombatState.Players.Count == 1` 且 `CombatState.Players[0].Character.Id.Entry` 含 `MOKOU`（`StringComparison.OrdinalIgnoreCase`，与 `HouraiPuzzleCard` 的判定一致）。
- 所有播报统一走私有方法 `PlayBanter(LocString line)`，跳过逻辑只在这一处，三条台词的调用点无需各自判断。
- 妹红的彩蛋台词（`MOKOU_BANTER` / `MOKOU_BANTER2`）由 `HouraiPuzzleCard` 单独播放，此处跳过可避免两套台词混播；多人模式下即使队伍里有妹红，辉夜台词仍正常播放。

> jpn 与 eng 内容一致（旧工作流下以英文填充，现改为独立日语翻译）。

## 增量更新（2026-09-26）：灵梦梦想天生台词

### 台词（monsters.json）

| 键 | 中文 | English |
|------|------|---------|
| `HAKUREI_REIMU_MONSTER.moves.FANTASY_NATURE.banter` | 做好被退治的觉悟吧！ | Prepare yourself to be exterminated! |

该条 zhs 早已存在（本次之前 eng/jpn 缺失），本次补齐 eng/jpn；jpn 与 eng 内容一致（旧工作流下以英文填充，现改为独立日语翻译）。

### 播放时机（HakureiReimuMonster.cs）

| 台词 | 时机 |
|------|------|
| `FANTASY_NATURE.banter` | `ForceDreamNatureNext()` 开头，即「无差别降伏」计数归零、意图强制切换至梦想天生时播放一次（气泡时长走 `Custom` 自动计算，不传 `duration`） |

- 第一回合开场那个**固定**的梦想天生**不播**这条台词：它由 `AfterAddedToRoom()` + 状态机初始状态进入，不经过 `ForceDreamNatureNext()`。
- `ForceDreamNatureNext()` 全仓库只有 `IndiscriminateSubjugationPower.TryTrigger()` 一个调用点，因此"只能由无差别降伏触发"这一约束无需额外判断条件。
- 气泡颜色 `VfxColor.White`。

## 增量更新（2026-10-01）

### 封魔阵（SEAL_CIRCLE，描述加入「变化」）

`SealCircle` 现在被**变化**时也解除封印（新增 `AfterTransformedFrom`，与进消耗堆共用 `Sealed.Release()`），zhs 的 `descriptionIdle` / `descriptionSealed` 同步加入「或[gold]变化[/gold]」，eng/jpn 跟进。

| 键名 | 中文 | English |
|------|------|---------|
| `TOUHOUANCIENTS-SEAL_CIRCLE.descriptionIdle` | 被[gold]消耗[/gold]或[gold]变化[/gold]时，解除对应卡牌的封印状态。 | When [gold]Exhausted[/gold] or [gold]Transformed[/gold], remove the [red]Sealed[/red] status from the corresponding card. |
| `TOUHOUANCIENTS-SEAL_CIRCLE.descriptionSealed` | 被[gold]消耗[/gold]或[gold]变化[/gold]时，解除[gold]{Card}[/gold]的封印状态。 | When [gold]Exhausted[/gold] or [gold]Transformed[/gold], remove the [red]Sealed[/red] status from [gold]{Card}[/gold]. |

#### 说明
- 「变化」沿用仓库既有的 `Transform` 关键字写法，被动语态取 `Transformed`，与同句的 `Exhausted` 平行（原版 `2025_03_13` 补丁说明也有 `when the card is Exhausted or Transformed` 的写法）。

jpn 与 eng 保持一致（旧工作流下以英文填充，现改为独立日语翻译）。

### 封印侵蚀（SEALED，描述同步加入「变化」）

zhs 的 `SEALED.description` 同步改为「被消耗**或变化**后」，eng/jpn 跟进。

| 键名 | 中文 | English |
|------|------|---------|
| `TOUHOUANCIENTS-SEALED.description` | 获得[red]不能被打出[/red]。其对应的[gold]封魔阵[/gold]被消耗或变化后，解除[red]封印[/red]。 | Gain [red]Unplayable[/red]. When its corresponding [gold]Sealing Circle[/gold] is [gold]Exhausted[/gold] or [gold]Transformed[/gold], remove [red]Sealed[/red]. |

jpn 与 eng 保持一致（旧工作流下以英文填充，现改为独立日语翻译）。



---

## 增量更新（基准提交 db32c0f 之后）—— 鬼人正邪 / 不语之物

### `KIJIN_SEIJA_MONSTER.mock` 台词调整

| 键名 | 中文 | English |
|------|------|---------|
| `moves.FIGHT_FOR_ME.banter3` | 现在是下克上时间！ | `Now it''s time for an uprising!` |
| `moves.SILENT_WEEPING.banter4` | 就算只有我一人，我也不会停止下克上的！ | `Even if I''m the only one left, I''ll never stop rising up!` |

> 旧 `banter3` 译文（`Heaven and earth are not benevolent; they treat all things as straw dogs...`）作废；「下克上」沿用项目既有译法 `revolt from below` / `overthrow`（`KIJIN_SEIJA_ANCIENT.talk.ANY.5` / `.REGENT.0-2`），此处取更口语的 `uprising` / `rising up`。

### 不语之物（SILENT_OBJECT_MONSTER）

| 键名 | 中文 | English |
|------|------|---------|
| `.name` | 付丧神化卡牌 | `Tsukumogami Card` |
| `.nameStrike` | 打击（付丧神化） | `Strike (Tsukumogami)` |
| `.nameGuard` | 防御（付丧神化） | `Defend (Tsukumogami)` |
| `.moves.STRIKE.title` | 打击 | `Strike` |
| `.moves.GUARD.title` | 防御 | `Defend` |

> 「付丧神化」沿用项目既有 `Tsukumogami`（`TSUKUMOGAMI` 附魔、`FIGHT_FOR_ME.title` = `Reforged Tsukumogami`）；「打击/防御」取原版基础牌名 `Strike` / `Defend`。

jpn 与 eng 保持一致（旧工作流下以英文填充，现改为独立日语翻译）。


---

## 增量更新（基准提交 db32c0f 之后）

### 新侵蚀：魔力躁动 / 叛乱之潮（afflictions.json）

| 键名 | 中文 | English |
|------|------|---------|
| `MANA_RESTLESSNESS.title` | 魔力躁动 | `Mana Restlessness` |
| `MANA_RESTLESSNESS.description` | 当这张牌因[gold]打出[/gold]以外的原因进入[gold]弃牌堆[/gold]或[gold]消耗堆[/gold]时，转变为[purple]叛乱之潮[/purple]。 | `When this card enters your [gold]Discard Pile[/gold] or [gold]Exhaust Pile[/gold] for any reason other than being [gold]played[/gold], it turns into [purple]Rebellion Tide[/purple].` |
| `MANA_RESTLESSNESS.extraCardText` | [jitter]躁动不安[/jitter] | `[jitter]Restless[/jitter]` |
| `REBELLION_TIDE.title` | 叛乱之潮 | `Rebellion Tide` |
| `REBELLION_TIDE.description` | 成为鬼人正邪的征招对象，打出后重置为[purple]魔力躁动[/purple]。 | `Becomes a recruitment target for Seija Kijin; after being played, resets to [purple]Mana Restlessness[/purple].` |
| `REBELLION_TIDE.extraCardText` | 起义的狂徒 | `Rebel Fanatic` |

> 「侵蚀」对应 `Afflicted with` 关键字（`LILY_BELL` / `BLACK_CAT_DOLL` 句式），描述内不出现英文 Afflict 动词时按语义改述。
> 「征召对象」对应正邪招式 `FIGHT_FOR_ME`（`Reforged Tsukumogami`）。

### 天地有用 `REVERSE_HEAVEN_POWER`（powers.json）

| 键名 | English |
|------|---------|
| `.title` | `This Side Down` |
| `.description` | 见 eng/powers.json（`{Cards}` 无，故 `description` 与 `smartDescription` 仅差被移除卡牌清单行） |

> 标题「天地有用」为「天地不仁，以万物为刍狗」的反写，英译取 `This Side Down` 与 flavor 中的 `treating us as straw dogs` 呼应。
> flavor 中的「下克上」沿用既有 `revolt from below`（`KIJIN_SEIJA_ANCIENT.talk.ANY.5`）。

### 弃子的复仇 / 弱者的叛旗（powers.json）

| 键名 | 中文 | English |
|------|------|---------|
| `SILENT_OBJECT_CARD_POWER.title` | 弃子的复仇 | `Revenge of the Forsaken` |
| `SILENT_OBJECT_CARD_2_POWER.title` | 弱者的叛旗 | `Banner of the Weak` |

jpn 与 eng 保持一致（旧工作流下以英文填充，现改为独立日语翻译）。

---

## 增量更新（2026-10-15，因幡帝怪物与梅蒂欣台词）

`INABA_TEWI_MONSTER`（`InabaTewiMonster.cs`）全套键与 `MEDICINE_MELANCHOLY_MONSTER` 的两条 `banter` 此前在 `eng/jpn` 完全缺失，随本次一并补齐；`INTO_THE_TRAP.banter` 为区间内新增。

### 因幡帝 `INABA_TEWI_MONSTER`

| 键名 | 中文 | English |
|------|------|---------|
| `name` | 因幡帝 | `Tewi Inaba` |
| `moves.GREAT_FORTUNE_CREST.title` | 开运大纹 | `Great Fortune Crest` |
| `moves.THREE_BURROWS.title` | 狡兔三窟 | `Three Burrows` |
| `moves.INTO_THE_TRAP.title` | “等价”交换 | `"Equivalent" Exchange` |
| `moves.INTO_THE_TRAP.banter` | 呵呵！现在就是“回收”的时刻了！ | `Heheh! Now it's "recycling" time!` |

> 「开运大纹」为开运纹样，取直译 `Great Fortune Crest`；「狡兔三窟」取典故字面 `Three Burrows`。
> 「“等价”交换」与「“回收”」的引号都是「名为等价、实为敲诈」的反语，英文一并保留引号；「呵呵」与 `INABA_TEWI_ANCIENT` 各句统一用 `Heheh`。

### 梅蒂欣·梅兰可莉 `MEDICINE_MELANCHOLY_MONSTER`

| 键名 | 中文 | English |
|------|------|---------|
| `moves.WHITE_SNOW.banter` | 让你见识见识毒的厉害！ | `Let me show you what poison can do!` |
| `moves.OH_MY_CUTE_LINGLING.banter` | 被可爱的铃铃围绕着死去也是种幸福！ | `Dying surrounded by cute Lily is a kind of happiness too!` |

> 「铃铃」沿用既有 `LING_LING_MONSTER.name`（`Lily`）与招式名 `My Cute Lily`（`我可爱的铃铃`）。
> jpn 与 eng 一致（旧工作流下以英文填充，现改为独立日语翻译）。

### 因幡帝能力与毒素风味（powers.json）

| 键名 | 中文 | English |
|------|------|---------|
| `TRICKSTER_POWER.title` | 欺诈戏法 | `Fraudulent Trick` |
| `TRICKSTER_POWER.description` / `.smartDescription` | 耗能不为[blue]{Amount}[/blue]的攻击牌对你造成的伤害减少[blue]50%[/blue]。\n[pink][i]大家只要听我的话，就能变得幸福哦~[/i][/pink] | `Attack cards that don't cost [blue]{Amount}[/blue] deal [blue]50%[/blue] less damage to you.\n[pink][i]Everyone can be happy, as long as you do as I say~[/i][/pink]` |
| `LUCKY_TRICK_COUNT_POWER.title` | 有偿的幸运 | `Luck for a Price` |
| `LUCKY_TRICK_COUNT_POWER.description` / `.smartDescription` | [pink][i]呼呼……没错，只要一点点我的能力，就能变得如此幸运呢~[/i][/pink] | `[pink][i]Heheh... That's right, just a tiny bit of my power, and you can be this lucky~[/i][/pink]` |
| `POISON_DOLL_POWER.description` / `.smartDescription` | 追加风味行「毒取少量即为药。」 | 追加 `[i][green]A little poison makes good medicine.[/green][/i]` |

> 这三个键此前在 `eng/jpn` 均缺失，随本次补齐；`POISON_DOLL_POWER` 的正文未变，只追加风味行。
> 「欺诈戏法」与卡牌 `"Lucky" Trick` 并列取 `Fraudulent Trick`（共用 `Trick` 词根），取代旧译 `TRICKSTER_POWER` 的 `Trickster`（`诈术师`）。
> 源文机制句用第二人称「你」（不同于 `POISON_GUARDING_POWER` 的第三人称写法），英文按源文保留 `to you`，未改成怪物名。
> 「呼呼」按因幡帝既有语气取 `Heheh`（见 `INABA_TEWI_ANCIENT` 各句）。

---

## 增量更新（2026-11-13，纯狐怪物 + 能力）

### 纯狐 `JUNKO_MONSTER`（monsters.json）

| 键名 | 中文 | English | 日本語 |
|------|------|---------|--------|
| `.name` | 纯狐 | `Junko` | 純狐 |
| `.moves.CEASELESS_CRANE_RETURN.title` | 鹤归犹恨 | `The Crane Returns, Resentment Endures` | 鶴帰猶恨 |
| `.moves.SWITCH.banter1` | 无趣。准备在生死的间隙之中挣扎吧。 | `How dull. Struggle on in the gap between life and death.` | 退屈だ。生と死の狭間でもがくがいい。 |
| `.moves.SWITCH.banter2` | 有趣。让我见识一下你的可能性吧。 | `How interesting. Show me your potential.` | 面白い。お前の可能性、見せてみろ。 |
| `.moves.COSMIC_CONJUNCTION.title` | 宙覆星合 | `Cosmos Overturned, Stars Conjoined` | 宙覆星合 |
| `.moves.PURE_REVOLVING_LIGHT.title` | 至纯涤光 | `Purest Cleansing Light` | 至純滌光 |
| `.moves.PURE_BULLET_HELL.title` | 纯粹的弹幕地狱 | `A Pristine Danmaku Hell` | 純粋な弾幕地獄 |

- `PURE_BULLET_HELL.title` 沿用 `cards.json` 同名卡 `PURE_HELL_OF_BULLETS` 的既有译名。
- `CEASELESS_CRANE_RETURN` / `PURE_REVOLVING_LIGHT` 的 zhs 文案（鹤归犹恨、至纯涤光）与 `JunkoMonster.cs` 注释（鹤归不休、至纯洄光）不一致，译文按 zhs 文案，未改 zhs。
- 插入位置：zhs 中纯狐位于 `WATARI_NINA` 之后，而 `WATARI_NINA` 在 eng/jpn 尚缺，故本批直接追加在文件末尾（因幡帝之后）。

### 纯狐能力（powers.json）

| 键名 | 中文 | English | 日本語 |
|------|------|---------|--------|
| `HEARTLESS_BLAZE_POWER.title` | 无心璨炎 | `Heartless Blaze` | 無心燦炎 |
| `HEARTLESS_BLAZE_POWER.description` | 这个生物的生命值降低至[blue]200[/blue]以下时，移除此效果与所有[gold]力量[/gold]。\n这个生物每次造成未被格挡的伤害时，阈值提高[blue]40[/blue]。\n[purple][i]王牌无论何时都是着坏棋。[/i][/purple] | `When this creature's HP drops to [blue]200[/blue] or below, remove this effect and all [gold]Strength[/gold].\nWhenever this creature deals unblocked attack damage, the threshold increases by [blue]40[/blue].\n[purple][i]The Trump Card is Always a Bad Move.[/i][/purple]` | このモンスターはHPが[blue]200[/blue]以下になると、この効果を取り除き、[gold]筋力[/gold]をすべて失う。\nこのモンスターがブロックを上回るアタックダメージを与えるたび、しきい値が[blue]40[/blue]上昇する。\n[purple][i]切り札はいつだって悪手。[/i][/purple] |
| `HEARTLESS_BLAZE_POWER.smartDescription` | 「这个生物」换回 `[gold]{OwnerName}[/gold]`，`200` → `{Amount}`，`40` → `{Increase}` | 同上（`{OwnerName}`） | 同上（`{OwnerName}`） |
| `ULTRAMARINE_ORB_PROTECTION_POWER.title` | 绀珠悯悼 | `Lament of the Ultramarine Orb` | 紺珠の哀悼 |
| `ULTRAMARINE_ORB_PROTECTION_POWER.description` | 生命值下[blue]4[/blue]次将降至[blue]0[/blue]以下时，改为临时失去最大生命值的[blue]50%[/blue]并恢复全部生命值。\n以此方式失去的临时最大生命在战斗结束后返还。（[blue]0[/blue]）\n当你打出[gold]孤注一掷[/gold]时，其会在下回合开始时返回你的手牌。\n[red][i]{Amount:cond:>0?聆听吧，汝等生命的倒计时。\|此即终焉。}[/i][/red] | `Each of the next [blue]4[/blue] times your HP would be reduced to [blue]0[/blue] or below, instead temporarily lose [blue]50%[/blue] of your Max HP and heal to full HP.\nMax HP lost this way is returned at the end of combat. ([blue]0[/blue])\nWhen you play [gold]The Gambit[/gold], it returns to your [gold]Hand[/gold] at the start of next turn.\n[red][i]{Amount:cond:>0?Hark, the countdown of your lives.\|Be perished.}[/i][/red]` | HPが[blue]0[/blue]以下になる時、次の[blue]4[/blue]回は代わりに最大HPの[blue]50%[/blue]を一時的に失い、HPを全回復する。\nこの方法で失った最大HPは戦闘終了時に戻る。（[blue]0[/blue]）\n[gold]背水の陣[/gold]をプレイした時、それは次のターン開始時に手札に戻る。\n[red][i]{Amount:cond:>0?聞け、お前たちの命のカウントダウンを。\|これにて終焉だ。}[/i][/red]` |
| `ULTRAMARINE_ORB_PROTECTION_POWER.smartDescription` | 按 zhs 的 `cond:` 双分支照写 | 见 `eng/powers.json` | 见 `jpn/powers.json` |

- 「未被格挡的伤害」沿用原版 `unblocked damage`；新增句按用户要求照原版 `SUCK_POWER` 句式写成 `Whenever you deal unblocked attack damage` / 「ブロックを上回るアタックダメージを与えるたび」，`smartDescription` 的 `{Amount}` 实时显示当前阈值、`{Increase}` 显示多人放大后的单次增量。
- 静态 `description` 不能写 `{OwnerName}`（`PowerModel` 只在 smart 分支注入该变量），主语按原版 `PLOW_POWER` 写作「这个生物」/ `this creature` / 「このモンスター」；仅 `smartDescription` 用 `[gold]{OwnerName}[/gold]`。
- 「孤注一掷」沿用原版卡 `THE_GAMBIT`：`The Gambit` / 「背水の陣」。
- 尾注分支「此即终焉。」英文按用户指定改为 `Be perished.`；日语仍取「これにて終焉だ。」。
- `{Amount:cond:...}`、`{LostMaxHp}`、`{}`、`\n` 均原样保留。

---

## 增量更新（2026-11-22，因幡帝「狡兔三窟」台词 + 欺诈魔术文案修版）

### 因幡帝 `INABA_TEWI_MONSTER`（monsters.json）

| 键名 | 中文 | English | 日本語 |
|------|------|---------|--------|
| `.moves.THREE_BURROWS.banter` | 多好的结果啊~ | `What a lovely outcome~` | なんていい結果なんだろうね～ |

- 帝把「塞牌 + 重置目标费用」说成「好结果」是反讽，英文取 `lovely outcome`、日文取「いい結果」，都保留阴阳语气。
- 句尾 `~` 沿用 `INABA_TEWI_ANCIENT` 各句写法（eng `~`、jpn「～」）。

### 欺诈魔术 `TRICKSTER_POWER`（powers.json，修既有译文）

| 字段 | 中文（新） | English（新） | 日本語（新） |
|------|-----------|---------------|--------------|
| `.description` / `.smartDescription` | 玩家打出“幸运”戏法以外的卡牌时，若其耗能不为[blue]{Amount}[/blue]，受到[blue]{Damage}[/blue]点伤害且造成的伤害降低[blue]{DamageReduction}%[/blue]。 | `Whenever a player plays a card other than [gold]"Lucky" Trick[/gold], if its cost isn't [blue]{Amount}[/blue], they take [blue]{Damage}[/blue] damage and deal [blue]{DamageReduction}%[/blue] less damage.` | プレイヤーが[gold]“幸運”の手品[/gold]以外のカードをプレイする時、そのコストが[blue]{Amount}[/blue]でないなら、[blue]{Damage}[/blue]ダメージを受け、与えるダメージが[blue]{DamageReduction}%[/blue]減少する。 |

- zhs 已从旧的「攻击牌伤害减半」改为「任意牌耗能不符 → 受伤 + 伤害降低」，eng/jpn 同步重译；不再硬编码 `50%`，改用 `TricksterPower` 的 `{Damage}` / `{DamageReduction}` 两个 `DynamicVar`。
- 「造成的伤害降低 X%」沿用原版 `WEAK_POWER` 句式 `deal X% less damage` / 「与えるダメージがX%減少する」。
- 尾句 `[pink][i]…[/i][/pink]` 说话内容不变，仅正文重译。

---

## 增量更新（2026-11-30）：渡里贝子怪物

> 部分台词取自《东方锦上京》Extra 游戏对话。

### `WATARI_NINA_MONSTER`（monsters.json）

| 键名 | 中文 | English | 日本語 |
|------|------|---------|--------|
| `.name` | 渡里贝子 | `Nina Watari` | 渡里ニナ |
| `.moves.START.banter` | 就让我来和你分享直面真相的世界观吧! | `Allow me to share my worldview with you—one that faces the truth head-on!` | 真実を直視する世界観を、私が君に教えてあげるよ！ |
| `.moves.FRENZIED_INFORMATION_FLOW.title` | 信息湍流 | `Information Turbulence` | 情報乱流 |
| `.moves.COSMIC_INDIFFERENCE.title` | 宇宙冷漠 | `Cosmic Indifference` | 宇宙の無関心 |
| `.moves.COSMIC_INDIFFERENCE.banter` | ♪ 宇宙冷漠，是最大的恐惧~ 我对这个有所了解~ ♪ | `Cosmic indifference is humanity's greatest fear. I happen to know a thing or two about it.` | 宇宙の無関心こそ、人類最大の恐怖。それについては私も少し詳しいのさ。 |
| `.moves.TRUTH_AND_LIE.title` | 真伪诳语 | `Fake Truth` | 偽りの真実 |
| `.moves.TRUTH_AND_LIE.banter` | 你相信涅奥的话吗？她隐瞒了多少真相？ | `Do you believe what Neow says? How much truth is she hiding?` | ネオーの言葉を信じるかい？ 彼女はどれだけの真実を隠しているんだろうね？ |
| `.moves.MIRAGE_CONSPIRACY.title` | 阴谋蜃影 | `Conspiracy Mirage` | 陰謀の蜃気楼 |
| `.moves.MIRAGE_CONSPIRACY.banter` | 对真相一无所知，才是最大的危险哦！ | `Knowing nothing about the truth—that's the greatest danger of all!` | 真実を何も知らないことこそ、最大の危険なんだよ！ |
| `.TAKEOVER_START.banter` | 其实{character}已经死了，操控{pronounObject}的是贝子！ | `Actually, {character} has been dead all along—it's Nina who's controlling {pronounObject}!` | 実は{character}はもう死んでいるのさ。{pronounObject}を操っているのはニナなんだよ！ |
| `.TAKEOVER_END.banter` | 你果然是[u]我这边[/u]的人呢！ | `Just as I thought, you really are [u]on my side[/u]!` | やっぱり君は[u]私の側[/u]の人間なんだね！ |
| `.TAKEOVER_OVERFLOW.banter` | 呜哇！再玩辣个找人弄你哦！ | `Whoa! Play that "infinite" thing again and I'll have someone mess you up!` | うわっ！ またその“無限”なんてやってたら、誰か呼んでやっつけてもらうからね！ |

### Neta / 处理说明
- `name`：英文沿用 `ancients.json` / `encounters.json` 的 `Nina Watari`；日文取 `encounters.json` 的无空格形 `渡里ニナ`（`ancients.json` 为带空格的 `渡里 ニナ`）。
- `COSMIC_INDIFFERENCE.banter`：中文原为可唱的玩梗歌词，固定为直译「宇宙冷漠是人类最大的恐惧」，舍弃歌唱形式以免非中文玩家无感。
- `TRUTH_AND_LIE`：「诳语」为佛家语，不逐字译出，英文取 `Fake Truth`、日文取「偽りの真実」。
- `TAKEOVER_START.banter`：neta 自宝可梦「派拉斯特」（蘑菇操控宿主）梗，译文照字面表达即可。
- `TAKEOVER_OVERFLOW.banter`：「辣个」按用户指示译作「无限」（指卡牌可无限自循环）；「找人弄你」句式沿用 `ancients.json` 的「再玩小卡组找人弄你」既有译法（eng `…and I'll have someone come deal with you`、jpn「…誰か送り込むからね」）。
- 「涅奥」沿用既有 `Neow` / 「ネオー」。

---

## 勘误（2026-11-30）：渡里贝子台词回归《东方锦上京》原作

> 源：THBWiki `游戏对话:东方锦上京/{角色}_ExStory/中日对照`（8 个差分：灵梦/魔理沙 × 红蓝黄绿）。

### 原作台词出处

| 模组文案 | 出处 | 原作日文 |
|---|---|---|
| `moves.START.banter` 就让我来和你分享直面真相的世界观吧! | 灵梦（蓝）·Snow Blossom | `真実の世界観を共有しましょ？ 闇の勢力と戦う為に！` |
| `moves.MIRAGE_CONSPIRACY.banter` 对真相一无所知，才是最大的危险哦！ | 灵梦（蓝）·Blue Season | `危険なのは真実を知らないことですよ` |
| `moves.COSMIC_INDIFFERENCE.banter` | 非原作（中文网络梗） | — |
| `moves.TRUTH_AND_LIE.banter` | 非原作（模组自创，涅奥） | — |
| `TAKEOVER_START` / `TAKEOVER_OVERFLOW` / `TAKEOVER_END` | 非原作（宝可梦派拉斯特梗 / 模组自创） | — |

### 修正（仅 jpn）

| 键名 | 旧（自译） | 新（照搬原作） |
|---|---|---|
| `.moves.START.banter` | 真実を直視する世界観を、私が君に教えてあげるよ！ | `真実の世界観を共有しましょ？ 闇の勢力と戦う為に！` |
| `.moves.MIRAGE_CONSPIRACY.banter` | 真実を何も知らないことこそ、最大の危険なんだよ！ | `危険なのは真実を知らないことですよ！` |
| `WATARI_NINA_ANCIENT.talk.ANY.5-0r.ancient`（ancients.json） | [gold]覚醒[/gold]が必要なの！ | [gold]目覚め[/gold]が必要なの！（原作 `その為には目覚める必要があるわ`） |

- 贝子的「觉醒」在日文统一作「目覚め」，与原作一致；先前的「覚醒」是自造用词。与贝子无关的 `HIEDA_NO_AKYUU` 的「ご覚醒」（阿求转生）、`BITTER_COFFEE` 的「覚醒コーヒー」保持不变。

---

## 增量更新（2026-12-07）：渡里贝子新增招式「觉醒仪式」

| 键名 | 中文 | English | 日本語 |
|------|------|---------|--------|
| `.moves.AWAKENING_RITUAL.title` | 觉醒仪式 | `Awakening Ritual` | 目覚めの儀式 |

- 新增招式：开局一次性意图，给玩家创造性 AI → 播 `START.banter` → 换立绘 → 自身获得「好奇」。
- 日文按上文勘误规则，贝子的「觉醒」统一作「目覚め」，故取「目覚めの儀式」而非「覚醒の儀式」。
- `START.banter` 的 zhs 略去了后半句「闇の勢力と戦う為に」，日语保留完整原作。

---

## 增量更新（2026-12-02，因幡帝「欺诈魔术」改为「幸运」标记版）

> 机制重做：目标费用判定作废，改为「进入手牌 33% 概率标记为『幸运』，打出不带幸运的牌才受罚」；
> 「幸运」戏法改为重掷手牌标记。LUCKY_TRICK_COUNT_POWER 与狡兔三窟相关文案未改动。

### powers.json

| 键名 | 中文（zhs） | English | 日本語 |
|---|---|---|---|
| .description / .smartDescription | 进入手牌的牌有33%的概率被标记为[green]“幸运”[/green]，玩家打出不带有“幸运”的牌时，受到[blue]{Damage}[/blue]点伤害且造成的伤害降低[blue]{DamageReduction}%[/blue]。 | Whenever a card enters your [gold]Hand[/gold], it has a 33% chance to be marked as [green]"Lucky"[/green]. Whenever a player plays a card that isn't [green]"Lucky"[/green], they take [blue]{Damage}[/blue] damage and deal [blue]{DamageReduction}%[/blue] less damage. | 手札に入ったカードは33%の確率で[green]“幸運”[/green]としてマークされる。プレイヤーが“幸運”でないカードをプレイする時、[blue]{Damage}[/blue]ダメージを受け、与えるダメージが[blue]{DamageReduction}%[/blue]減少する。 |
| .luckyTitle（新增） | 幸运 | Lucky | 幸運 |
| .luckyDescription（新增） | 带有幸运的牌在打出时不会受到[purple]欺诈魔术[/purple]的负面效果！离开手牌时移除。 | Lucky cards don't suffer the negative effects of [purple]Fraudulent Trick[/purple] when played! Removed when it leaves your hand. | “幸運”のカードはプレイ時に[purple]欺瞞の手品[/purple]のデバフを受けない！手札を離れると解除される。 |
| .luckyExtraText（新增） | 如此好运~ | So lucky~ | なんて幸運なんだろう～ |

### cards.json

| 键名 | 中文（zhs） | English | 日本語 |
|---|---|---|---|
| LUCKY_TRICK.descriptionNormal | 重新随机标记你的“幸运”手牌。 | Reroll the [green]"Lucky"[/green] marks on your cards in [gold]Hand[/gold]. | 手札のカードの“幸運”マークをランダムに振り直す。 |

- 术语沿用：欺诈魔术 = Fraudulent Trick / 「欺瞞の手品」；「幸运」= Lucky / 「幸運」；Hand 在英译按既有卡片文案习惯加 [gold]。
- 隐藏效果（最高「面板伤害/（耗能+1）」的攻击牌必定带幸运）不写进任何文案。

---

## 增量更新（2026-12-04，依神紫苑：女苑战败台词）

### 依神紫苑 `YORIGAMI_SHION_MONSTER`（monsters.json）

| 键名 | 中文 | English | 日本語 |
|------|------|---------|--------|
| `.banter.JOON_DEFEATED` | 呃…… | `Ugh...` | う…… |

> 与女苑同名键呼应：女苑阵亡、双生的连结断开时紫苑的失语。日文取「う……」，与 `YORIGAMI_SISTER_ANCIENT.talk.IRONCLAD.0-0.ancient` 的「うう……」同源语气，不另造拟声词。
> 播放时机：`YorigamiShionMonster.AfterDeath` 中 `TwinSoulPower` 被移除之后、`SetMoveImmediate(StunnedState)` 之前；紫苑处于复活倒计时（`IsDead`）时击杀女苑走淡出分支，不播这句。

---

## 增量更新（2026-12-04，「欺诈魔术」标题按「魔术」重译 + 富文本对齐）

> zhs 标题为「欺诈魔术」，旧译按「戏法」取 `Trick` / 「手品」，本次改按「魔术」重译；同时把 `[green]“幸运”` 标记位置对齐 zhs。

### powers.json

| 键名 | 中文（zhs） | English | 日本語 |
|---|---|---|---|
| `.title` | 欺诈魔术 | `Fraudulent Magic`（旧 `Fraudulent Trick`） | 欺瞞の魔術（旧 欺瞞の手品） |
| `.description` | 第二处“幸运”不带标记 | 去掉第二处 `[green]`，与 zhs 一致 | 原本即未标记，未改 |
| `.smartDescription` | 两处“幸运”均带 `[green]` | 原本即两处均标，未改 | 补上第二处 `[green]` |
| `.luckyDescription` | `[green]“幸运”[/green]` + `[purple]欺诈魔术[/purple]` | 补 `[green]"Lucky"[/green]`，引用名改 `Fraudulent Magic` | 补 `[green]“幸運”[/green]`，引用名改「欺瞞の魔術」 |
| `.luckyExtraText` | 如此好运~ | 未改 | 未改 |

- 卡牌 `LUCKY_TRICK` 仍为「戏法」→ `"Lucky" Trick` / 「“幸運”の手品」，与能力名区分。
- `Fraudulent Trick` / 「欺瞞の手品」在本地化中已无残留。

---

## 增量更新（2026-12-14，UFO 宠物名字）

> `UfoPetMonster`（幻灭三叉戟召唤的环绕 UFO 宠物）此前缺 `.name` 键，BaseLib 每次造船/生成意图图都刷 `GetRawText: Key 'TOUHOUANCIENTS-UFO_PET_MONSTER.name' not found in table 'monsters'`。补上即可消警告；该宠物 `IsInteractable = false`、`ShouldShowInCompendium = false`，名字基本不会在界面显示。

### monsters.json

| 键名 | 中文（zhs） | English | 日本語 |
|---|---|---|---|
| `TOUHOUANCIENTS-UFO_PET_MONSTER.name` | 神秘UFO | `Mysterious UFO` | 謎のUFO |

---

## 增量更新（2026-12-22，渡里贝子战斗 BGM 切换按钮）

> 战斗右侧按钮点击在默认 BGM 与「宇宙冷漠」间切换；两条 HoverTip 文案按当前状态切换，`{bgmName}` 取 `.bgm`，`{bgmNameYuzhoulengmo}` 取新增键。

### encounters.json

| 键名 | 中文（zhs） | English | 日本語 |
|---|---|---|---|
| `TOUHOUANCIENTS-WATARI_NINA_ENCOUNTER.bgm_yuzhoulengmo` | 🎵宇！宙！冷！漠！🎵 | `🎵COSMIC INDIFFERENCE🎵` | 🎵宇！宙！冷！漠！🎵 |
| `TOUHOUANCIENTS-WATARI_NINA_ENCOUNTER.bgm_tip.to_yuzhoulengmo` | 将BGM切换为 [jitter][aqua]{bgmNameYuzhoulengmo}[/aqua][/jitter]！ | `Switch the BGM to [jitter][aqua]{bgmNameYuzhoulengmo}[/aqua][/jitter]!\n(This is a Chinese internet meme song.)` | BGMを[jitter][aqua]{bgmNameYuzhoulengmo}[/aqua][/jitter]に切り替える！\n（中国のネット上で流行したネタ曲。） |
| `TOUHOUANCIENTS-WATARI_NINA_ENCOUNTER.bgm_tip.to_default` | 将BGM切换为 [gold]{bgmName}[/gold]。 | `Switch the BGM to [gold]{bgmName}[/gold].` | BGMを[gold]{bgmName}[/gold]に切り替える。 |

- `bgm_yuzhoulengmo`：按用户要求，英文用「宇宙冷漠」的大写直译 `COSMIC INDIFFERENCE`；日文因原曲名全为汉字且该 meme 在日文圈亦以汉字呈现，保留 `宇！宙！冷！漠！`。
- meme 备注只加在 eng / jpn 的 `to_yuzhoulengmo` 条，用 `\n` 换行跟在主句后；zhs 不加（用户明确要求）。
- 日语「ネタ曲」对应中文「meme 歌曲」；BGM 沿用原版日文写法 `BGM`。

