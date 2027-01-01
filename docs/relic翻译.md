# relics.json 翻译记录

> 翻译依据：`zhs/relics.json` → `eng/relics.json`（英文）与 `jpn/relics.json`（日语，以 zhs 为源独立翻译）
> 规则参考：`.agents/skills/translate/SKILL.md`、`docs/翻译术语表.md`

---

## 展望未来的X药

**键名**: `TOUHOUANCIENTS-ZHANGEWEILAIBA`

### 中文原文
```json
"TOUHOUANCIENTS-ZHANGEWEILAIBA.title": "展望未来的X药",
"TOUHOUANCIENTS-ZHANGEWEILAIBA.description": "拾起时，从你的角色牌中选择一张耗能为[blue]X[/blue]的牌加入牌组。耗能为[blue]X[/blue]的牌的效果数值增加[blue]{Increase}[/blue]点。",
"TOUHOUANCIENTS-ZHANGEWEILAIBA.eventDescription": "从你的角色牌中选择一张耗能为[blue]X[/blue]的牌加入牌组。耗能为[blue]X[/blue]的牌的效果数值增加[blue]{Increase}[/blue]点。",
"TOUHOUANCIENTS-ZHANGEWEILAIBA.flavor": "战什么未来？现在就要！",
"TOUHOUANCIENTS-ZHANGEWEILAIBA.selectionScreenPrompt": "选择一张牌"
```

### 英文翻译
| 字段 | 翻译 |
|------|------|
| `.title` | `Foresight X` |
| `.description` | `Upon pickup, choose an [blue]X[/blue]-cost card from your character pool and add it to your [gold]Deck[/gold]. The effects of your cost [blue]X[/blue] cards are increased by [blue]{Increase}[/blue].` |
| `.eventDescription` | `Choose an [blue]X[/blue]-cost card from your character pool and add it to your [gold]Deck[/gold]. The effects of your cost [blue]X[/blue] cards are increased by [blue]{Increase}[/blue].` |
| `.flavor` | `Who needs foresight? I want it now!` |
| `.selectionScreenPrompt` | `Choose a card` |

### Neta / 文化梗说明
- **「展望未来」** — 来源于中国某位杀戮尖塔主播 A。他在直播前已提前玩过某个种子，知道后续能拿到"旋风斩"，于是在第一个商店就购买了"化学物 X"并声称"战个未来吧"
- **flavor「战什么未来？现在就要！」** — 反向调侃该主播的"未来"理论
- 英文标题 `Foresight X` 保留了"未来"（Foresight）和"X 费用"的双关

---

## 重峦叠嶂的壁垒

**键名**: `TOUHOUANCIENTS-BILEIHAOPAIDUOZHUA`

### 中文原文
```json
"TOUHOUANCIENTS-BILEIHAOPAIDUOZHUA.title": "重峦叠嶂的壁垒",
"TOUHOUANCIENTS-BILEIHAOPAIDUOZHUA.description": "拾起时，将[blue]3[/blue]张带有[gold]附魔[/gold]：[purple]{EnchantmentName}[/purple]的[gold]壁垒+[/gold]加入你的牌组。每当你将一张[gold]已有同名牌存在于牌组中[/gold]的卡牌加入牌组时，为那张牌[gold]附魔[/gold]：[purple]{EnchantmentName}[/purple]。",
"TOUHOUANCIENTS-BILEIHAOPAIDUOZHUA.eventDescription": "将[blue]3[/blue]张带有[gold]附魔[/gold]：[purple]{EnchantmentName}[/purple]的[gold]壁垒+[/gold]加入你的牌组。每当你将一张[gold]已有同名牌存在于牌组中[/gold]的卡牌加入牌组时，为那张牌[gold]附魔[/gold]：[purple]{EnchantmentName}[/purple]。",
"TOUHOUANCIENTS-BILEIHAOPAIDUOZHUA.flavor": "壁垒好牌多抓"
```

### 英文翻译
| 字段 | 翻译 |
|------|------|
| `.title` | `Towering Barricade` |
| `.description` | `Upon pickup, add [blue]3[/blue] [gold]Barricade+[/gold] cards [gold]enchanted[/gold] with [purple]{EnchantmentName}[/purple] to your [gold]Deck[/gold]. Whenever you add a card to your [gold]Deck[/gold] that already shares a name with a card in it, [gold]enchant[/gold] that card with [purple]{EnchantmentName}[/purple].` |
| `.eventDescription` | `Add [blue]3[/blue] [gold]Barricade+[/gold] cards [gold]enchanted[/gold] with [purple]{EnchantmentName}[/purple] to your [gold]Deck[/gold]. Whenever you add a card to your [gold]Deck[/gold] that already shares a name with a card in it, [gold]enchant[/gold] that card with [purple]{EnchantmentName}[/purple].` |
| `.flavor` | `Barricade is a great card. Pick some more!` |

### Neta / 文化梗说明
- **「壁垒好牌多抓」** — 来源于中国某位杀戮尖塔主播 B，以节目效果著称。他喜欢同名卡拿很多张，包括壁垒这种重复打出没有任何效果的牌
- 英文 flavor `"Barricade is a great card. Pick some more!"` 模仿该主播的语气

---

## 白白胖胖的海兽

**键名**: `TOUHOUANCIENTS-BAIBAIXIANGXIANGRUANRUAN`

### 中文原文
```json
"TOUHOUANCIENTS-BAIBAIXIANGXIANGRUANRUAN.title": "白白胖胖的海兽",
"TOUHOUANCIENTS-BAIBAIXIANGXIANGRUANRUAN.description": "拾起时，删除[blue]4[/blue]张牌，然后复制你牌组中的防御并升级。",
"TOUHOUANCIENTS-BAIBAIXIANGXIANGRUANRUAN.eventDescription": "删除[blue]4[/blue]张牌，然后复制你牌组中的防御并升级。",
"TOUHOUANCIENTS-BAIBAIXIANGXIANGRUANRUAN.flavor": "删牌大于一切啊！"
```

### 英文翻译
| 字段 | 翻译 |
|------|------|
| `.title` | `Chubby White Seal` |
| `.description` | `Upon pickup, remove [blue]4[/blue] cards from your [gold]Deck[/gold], then copy all Defends in your [gold]Deck[/gold] and [green]Upgrade[/green] them.` |
| `.eventDescription` | `Remove [blue]4[/blue] cards from your [gold]Deck[/gold], then copy all Defends in your [gold]Deck[/gold] and [green]Upgrade[/green] them.` |
| `.flavor` | `Card removal above all!` |

### Neta / 文化梗说明
- **「删牌大于一切啊！」** — 来源于中国某位杀戮尖塔主播 C。某次他本想删除一张防御，却不小心把"复制"看成了"删除"，结果复制了一张本应被删掉的防御
- 英文 flavor `"Card removal above all!"` 强调删牌的重要性

---

## 萎靡心灵的魔咒 → 枯萎的 Snake Plant

**键名**: `TOUHOUANCIENTS-GEISHEHUAXIAOJIE`

### 中文原文
```json
"TOUHOUANCIENTS-GEISHEHUAXIAOJIE.title": "萎靡心灵的魔咒",
"TOUHOUANCIENTS-GEISHEHUAXIAOJIE.description": "在每场战斗开始时，所有敌人减少[blue]{StrengthLose}[/blue]点[gold]力量[/gold]，你每打出一张牌，所有敌人增加[blue]1[/blue]点[gold]力量[/gold]，每个敌人最多增加[blue]{StrengthLose}[/blue]次。",
"TOUHOUANCIENTS-GEISHEHUAXIAOJIE.flavor": "给XX小姐减少Y点力量"
```

### 英文翻译
| 字段 | 翻译 |
|------|------|
| `.title` | `Withered Snake Plant` |
| `.description` | `At the start of each combat, ALL enemies lose [blue]{StrengthLose}[/blue] [gold]Strength[/gold]. Whenever you play a card, ALL enemies gain [blue]1[/blue] [gold]Strength[/gold], up to [blue]{StrengthLose}[/blue] times per enemy.` |
| `.flavor` | `Let's reduce Miss Snake Plant's Strength a bit, shall we?` |

### Neta / 文化梗说明
- **Snake Plant（蛇花）** — 尖塔中一种敌人。如果能减少它 8 点力量，它将完全无法造成任何伤害
- **flavor「给 Snake Plant 小姐减点力量」** — 调侃这种针对性的战术
- 英文 flavor 保留了"Miss Snake Plant"的拟人化语气

---

## 涤荡腐坏的炽焰

**键名**: `TOUHOUANCIENTS-HUOYANTUXI`

### 中文原文
```json
"TOUHOUANCIENTS-HUOYANTUXI.title": "涤荡腐坏的炽焰",
"TOUHOUANCIENTS-HUOYANTUXI.description": "受到攻击时，对攻击者造成[blue]{FlameBarrierPower}[/blue]点伤害。",
"TOUHOUANCIENTS-HUOYANTUXI.flavor": "噶人们，火焰屏障伤害特别高"
```

### 英文翻译
| 字段 | 翻译 |
|------|------|
| `.title` | `Purifying Flame` |
| `.description` | `When attacked, deal [blue]{FlameBarrierPower}[/blue] damage to the attacker.` |
| `.flavor` | `Guys, that Flame Barrier damage is insane!` |

### Neta / 文化梗说明
- **火焰屏障（Flame Barrier）** — 来源于中国杀戮尖塔主播 B，某次他只靠火焰屏障这张牌的伤害就击杀了心脏（Heart）
- **flavor「噶人们，火焰屏障伤害特别高」** — 引用该主播的直播台词

---

## 吞天噬地的毒牙

**键名**: `TOUHOUANCIENTS-SHEYAOTEBIEQIANG`

### 中文原文
```json
"TOUHOUANCIENTS-SHEYAOTEBIEQIANG.title": "吞天噬地的毒牙",
"TOUHOUANCIENTS-SHEYAOTEBIEQIANG.description": "拾起时，将[blue]1[/blue]张[gold]蛇咬[/gold]加入牌组。为你所有牌组中与之后获得的名字中带有"蛇"的牌[gold]附魔[/gold]：[purple]{EnchantmentName}[/purple]。",
"TOUHOUANCIENTS-SHEYAOTEBIEQIANG.eventDescription": "将[blue]1[/blue]张[gold]蛇咬[/gold]加入牌组。为你所有牌组中与之后获得的名字中带有"蛇"的牌[gold]附魔[/gold]：[purple]{EnchantmentName}[/purple]。",
"TOUHOUANCIENTS-SHEYAOTEBIEQIANG.flavor": "蛇咬不愧是尖塔二第一神卡",
"TOUHOUANCIENTS-SHEYAOTEBIEQIANG.filterKeywords": "蛇"
```

### 英文翻译
| 字段 | 翻译 |
|------|------|
| `.title` | `Sky-Devouring Snecko Fang` |
| `.description` | `Upon pickup, add [blue]1[/blue] [gold]SnakeBite[/gold] to your [gold]Deck[/gold]. [gold]Enchant[/gold] all cards in your [gold]Deck[/gold] and future cards with "Snecko" in their name with [purple]{EnchantmentName}[/purple].` |
| `.eventDescription` | `Add [blue]1[/blue] [gold]SnakeBite[/gold] to your [gold]Deck[/gold]. [gold]Enchant[/gold] all cards in your [gold]Deck[/gold] and future cards with "Snecko" in their name with [purple]{EnchantmentName}[/purple].` |
| `.flavor` | `SnakeBite — the greatest card in Spire 2, no contest!` |
| `.filterKeywords` | `Snecko` |

### Neta / 文化梗说明
- **SnakeBite meme** — 来源于 SnakeBite（蛇咬）这张卡牌的强度梗，玩家社区公认其为 STS2 最强卡之一
- **「吞天噬地」** — 夸张描述 SnakeBite 的强度
- 英文 flavor `"SnakeBite — the greatest card in Sts2, no contest!"` 直接引用社区 meme

### beizhu
- **Snecko**: STS 官方术语，异蛇种族
- **SnakeBite**: 卡牌"蛇咬"的英文名，保留原卡名

---

## 异眼顶真的蛇瞳

**键名**: `TOUHOUANCIENTS-YIYANDINGZHEN`

### 中文原文
```json
"TOUHOUANCIENTS-YIYANDINGZHEN.title": "异眼顶真的蛇瞳",
"TOUHOUANCIENTS-YIYANDINGZHEN.description": "每场战斗开始时获得[red]混乱[/red]效果。在你的回合开始时，选择一张手牌，其在本回合可以免费打出。",
"TOUHOUANCIENTS-YIYANDINGZHEN.flavor": "异眼顶真，鉴定为大费物。",
"TOUHOUANCIENTS-YIYANDINGZHEN.selectionScreenPrompt": "选择一张牌使其在本回合可以免费打出。"
```

### 英文翻译
| 字段 | 翻译 |
|------|------|
| `.title` | `Snecko's True Gaze` |
| `.description` | `Start each combat [red]Confused[/red]. At the start of your turn, choose a card in your [gold]Hand[/gold]. It is free to play this turn.` |
| `.flavor` | `One True Gaze confirms it: way too costly.` |
| `.selectionScreenPrompt` | `Choose a card to make it free this turn.` |

### Neta / 文化梗说明
- **「异眼顶真」** — 来源于中文互联网 meme「一眼丁真」（谐音"一眼真"），结合原版遗物"异蛇之眼"(Snecko Eye)的取名风格
- **「鉴定为大费物」** — 「大费用」（高费用）的谐音梗，讽刺异蛇之眼随机改变费用后经常出现高费牌的尴尬
- 英文 title `Snecko's True Gaze` 保留了 Snecko + "True Gaze"（顶真/真视）的双关
- 英文 flavor `"One True Gaze confirms it: way too costly."` 保留了"鉴定为费用太高"的幽默

---

## 一时兴起的消费

**键名**: `TOUHOUANCIENTS-YISHIXINGQILE`

### 中文原文
```json
"TOUHOUANCIENTS-YISHIXINGQILE.title": "一时兴起的消费",
"TOUHOUANCIENTS-YISHIXINGQILE.description": "拾起时，获得[blue]{Gold}[/blue][gold]金币[/gold]。在商店消费后，随机1~2件商店出售的物品价格将会被降至0。",
"TOUHOUANCIENTS-YISHIXINGQILE.eventDescription": "获得[blue]{Gold}[/blue][gold]金币[/gold]。在商店消费后，随机1~2件商店出售的物品价格将会被降至0。",
"TOUHOUANCIENTS-YISHIXINGQILE.flavor": "我让你别带尼尔龙马？"
```

### 英文翻译
| 字段 | 翻译 |
|------|------|
| `.title` | `Impulse Purchase` |
| `.description` | `Upon pickup, gain [blue]{Gold}[/blue] [gold]Gold[/gold]. After spending at the Merchant, [blue]1~2[/blue] random items for sale have their price reduced to [blue]0[/blue].` |
| `.eventDescription` | `Upon pickup, gain [blue]{Gold}[/blue] [gold]Gold[/gold]. After spending at the Merchant, [blue]1~2[/blue] random items for sale have their price reduced to [blue]0[/blue].` |
| `.flavor` | `Spend money to make... more spending money!` |

### Neta / 文化梗说明
- **「一时兴起的消费」** — 来源于玩家一进商店就本能反应购买优秀卡牌的行为，讽刺无计划消费
- 英文 flavor `"Spend money to make... more spending money!"` 调侃花钱赚钱的循环

---

## 固若金汤的圣铠

**键名**: `TOUHOUANCIENTS-YONGHENGKAIJIAWANGCHAOLE`

### 中文原文
```json
"TOUHOUANCIENTS-YONGHENGKAIJIAWANGCHAOLE.title": "固若金汤的圣铠",
"TOUHOUANCIENTS-YONGHENGKAIJIAWANGCHAOLE.description": "在每场战斗开始时，获得{PlatingPower}[gold]覆甲[/gold]。当你获得[gold]覆甲[/gold]时，获得{Energy:energyIcons()}。",
"TOUHOUANCIENTS-YONGHENGKAIJIAWANGCHAOLE.flavor": "永恒铠甲王朝了"
```

### 英文翻译
| 字段 | 翻译 |
|------|------|
| `.title` | `The Ethernal Armor` |
| `.description` | `At the start of each combat, gain {PlatingPower} [gold]Plating[/gold]. Whenever you gain [gold]Plating[/gold], gain {Energy:energyIcons()}.` |
| `.flavor` | `Who wouldn't love Eternal Armor?` |

### Neta / 文化梗说明
- **反讽「永恒铠甲」(Eternal Armor)** — 这张卡牌本身强度并不突出，该遗物反讽"永恒铠甲"这张卡牌，用夸张的方式调侃其受欢迎程度
- **「Ethernal」** — 自造词，将 Ether（以太/虚无）与 Eternal 结合，暗示该遗物是"虚无的永恒铠甲"
- 英文 title `The Ethernal Armor` 保留了"虚无"的意味，flavor 则直接调侃 STS2 原版卡

### 备注
- **Eternal Armor**: STS2 原版卡牌名

---

## 童忆书包

**键名**: `TOUHOUANCIENTS-CHILDHOOD_BAG`

### 中文原文
```json
"TOUHOUANCIENTS-CHILDHOOD_BAG.title": "童忆书包",
"TOUHOUANCIENTS-CHILDHOOD_BAG.description": "拾起时，用[purple]污浊药水[/purple]填满你的药水栏。将战斗结束时的[gold]金币奖励[/gold]替换为[blue]{PotionCount}[/blue]瓶[purple]污浊药水[/purple]。你投掷的[purple]污浊药水[/purple]只会对敌人造成伤害。",
"TOUHOUANCIENTS-CHILDHOOD_BAG.eventDescription": "用[purple]污浊药水[/purple]填满你的药水栏。将战斗结束时的[gold]金币奖励[/gold]替换为[blue]{PotionCount}[/blue]瓶[purple]污浊药水[/purple]。你投掷的[purple]污浊药水[/purple]只会对敌人造成伤害。",
"TOUHOUANCIENTS-CHILDHOOD_BAG.flavor": ""
```

### 英文翻译
| 字段 | 翻译 |
|------|------|
| `.title` | `Childhood Bag` |
| `.description` | `Upon pickup, fill all empty [gold]Potion Slots[/gold] with [purple]Foul Potion[/purple]. Replace combat [gold]Gold[/gold] rewards with [blue]{PotionCount}[/blue] [purple]Foul Potion[/purple]. Thrown [purple]Foul Potion[/purple] only damages enemies.` |
| `.eventDescription` | `Fill all empty [gold]Potion Slots[/gold] with [purple]Foul Potion[/purple]. Replace combat [gold]Gold[/gold] rewards with [blue]{PotionCount}[/blue] [purple]Foul Potion[/purple]. Thrown [purple]Foul Potion[/purple] only damages enemies.` |
| `.flavor` | `""`（留空） |

---

## 舞台装置

**键名**: `TOUHOUANCIENTS-STAGE_DEVICE`

### 中文原文
```json
"TOUHOUANCIENTS-STAGE_DEVICE.title": "舞台装置",
"TOUHOUANCIENTS-STAGE_DEVICE.description": "在奇数回合开始时，给予所有敌人[blue]{VulnAmount}[/blue]层[gold]易伤[/gold]并在本回合内获得[blue]{TempStr}[/blue]点[gold]力量[/gold]。在偶数回合开始时，给予所有敌人[blue]{WeakAmount}[/blue]层[gold]虚弱[/gold]并在本回合内获得[blue]{TempDex}[/blue]点[gold]敏捷[/gold]。",
"TOUHOUANCIENTS-STAGE_DEVICE.flavor": ""
```

### 英文翻译
| 字段 | 翻译 |
|------|------|
| `.title` | `Stage Device` |
| `.description` | `At the start of odd-numbered turns, apply [blue]{VulnAmount}[/blue] [gold]Vulnerable[/gold] to ALL enemies and gain [blue]{TempStr}[/blue] [gold]Strength[/gold] this turn. At the start of even-numbered turns, apply [blue]{WeakAmount}[/blue] [gold]Weak[/gold] to ALL enemies and gain [blue]{TempDex}[/blue] [gold]Dexterity[/gold] this turn.` |
| `.flavor` | `""`（留空） |

---

## 蛊毒魔盒

**键名**: `TOUHOUANCIENTS-MEDICINE_POISON_BOX`

### 中文原文
```json
"TOUHOUANCIENTS-MEDICINE_POISON_BOX.title": "蛊毒魔盒",
"TOUHOUANCIENTS-MEDICINE_POISON_BOX.description": "拾起时，将你[gold]牌组[/gold]中的任意张“[gold]打击[/gold]”变化为[gold]蛇咬[/gold]并[gold]附魔[/gold]：[purple]蛊毒3[/purple]。",
"TOUHOUANCIENTS-MEDICINE_POISON_BOX.eventDescription": "将你[gold]牌组[/gold]中的任意张“[gold]打击[/gold]”变化为[gold]蛇咬[/gold]并[gold]附魔[/gold]：[purple]蛊毒3[/purple]。",
"TOUHOUANCIENTS-MEDICINE_POISON_BOX.selectionScreenPrompt": "选择任意张“[gold]打击[/gold]”变化为[gold]蛇咬[/gold]。",
"TOUHOUANCIENTS-MEDICINE_POISON_BOX.flavor": "八个无名小人偶，竹林偶遇大宝箱。机关隐秘毒蛇藏，八个只剩七。"
```

### 英文翻译
| 字段 | 翻译 |
|------|------|
| `.title` | `Toxic Chemical Box` |
| `.description` | `Upon pickup, Transform any number of [gold]Strikes[/gold] in your [gold]Deck[/gold] into [gold]Snakebite[/gold] and [gold]enchant[/gold] them with [purple]Toxic 3[/purple].` |
| `.eventDescription` | `Transform any number of [gold]Strikes[/gold] in your [gold]Deck[/gold] into [gold]Snakebite[/gold] and [gold]enchant[/gold] them with [purple]Toxic 3[/purple].` |
| `.selectionScreenPrompt` | `Choose any number of [gold]Strikes[/gold] to [gold]Transform[/gold] into [gold]Snakebite[/gold].` |
| `.flavor` | `Eight little nameless dolls found a great chest in the bamboo forest; one tripped its venomous snake hidden trap and then there were seven.` |

### 日文翻译
| 字段 | 翻译 |
|------|------|
| `.title` | `蠱毒の魔箱` |
| `.description` | `入手時、[gold]デッキ[/gold]内の任意の枚数の[gold]ストライク[/gold]を[gold]蛇の噛みつき[/gold]に[gold]変化[/gold]させ、[purple]蠱毒3[/purple]で[gold]エンチャント[/gold]する。` |
| `.eventDescription` | `[gold]デッキ[/gold]内の任意の枚数の[gold]ストライク[/gold]を[gold]蛇の噛みつき[/gold]に[gold]変化[/gold]させ、[purple]蠱毒3[/purple]で[gold]エンチャント[/gold]する。` |
| `.selectionScreenPrompt` | `[gold]蛇の噛みつき[/gold]に[gold]変化[/gold]させる[gold]ストライク[/gold]を任意の枚数選ぶ。` |
| `.flavor` | `八人の名もなき人形、竹林で大宝箱を見つけて。仕掛けの毒蛇に噛まれて、八人が七人に。` |

### 备注
- **蛊毒 → Toxic**: 附魔名 `MEDICINE_POISON` 英文为 `Toxic`。`蛊毒3` 即 `Toxic 3`。
- **任意张**：英文 `any number of`（套用 `PURGATORY_EMBERS` / `BRAIN_IN_A_VAT` 既有写法）；日文 `任意の枚数の`（套用 `PURGATORY_EMBERS.description`、`TUNAKI_SMOKING_PIPE.description`），选择界面 prompt 套用 `COSMIC_DECREE.selectionScreenPrompt` 的 `任意の枚数選ぶ`。

---

## 铃色的日记本

**键名**: `TOUHOUANCIENTS-LILY_BELL_DIARY`

### 中文原文
```json
"TOUHOUANCIENTS-LILY_BELL_DIARY.title": "铃色的日记本",
"TOUHOUANCIENTS-LILY_BELL_DIARY.description": "拾起时，将[blue]1[/blue]张[gold]铃兰[/gold]加入你的[gold]牌组[/gold]。",
"TOUHOUANCIENTS-LILY_BELL_DIARY.eventDescription": "将[blue]1[/blue]张[gold]铃兰[/gold]加入你的[gold]牌组[/gold]。",
"TOUHOUANCIENTS-LILY_BELL_DIARY.flavor": ""
```

### 英文翻译
| 字段 | 翻译 |
|------|------|
| `.title` | `Lily's Diary` |
| `.description` | `Upon pickup, add [blue]1[/blue] [gold]Lily Bell[/gold] to your [gold]Deck[/gold].` |
| `.eventDescription` | `Add [blue]1[/blue] [gold]Lily Bell[/gold] to your [gold]Deck[/gold].` |
| `.flavor` | `""`（留空） |

---

## 幸福的秘药

**键名**: `TOUHOUANCIENTS-HAPPINESS_ELIXIR`

### 中文原文
```json
"TOUHOUANCIENTS-HAPPINESS_ELIXIR.title": "幸福的秘药",
"TOUHOUANCIENTS-HAPPINESS_ELIXIR.description": "拾起时，获得一瓶[green]卡米莉亚[/green]。",
"TOUHOUANCIENTS-HAPPINESS_ELIXIR.eventDescription": "获得一瓶[green]卡米莉亚[/green]。",
"TOUHOUANCIENTS-HAPPINESS_ELIXIR.flavor": ""
```

### 英文翻译
| 字段 | 翻译 |
|------|------|
| `.title` | `Happiness Elixir` |
| `.description` | `Upon pickup, obtain a [green]Camellia[/green]. ` |
| `.eventDescription` | `Obtain a [green]Camellia[/green]. ` |
| `.flavor` | `""`（留空） |

---

## 丝带蝴蝶结

**键名**: `TOUHOUANCIENTS-RIBBON_BOW`

### 中文原文
```json
"TOUHOUANCIENTS-RIBBON_BOW.title": "丝带蝴蝶结",
"TOUHOUANCIENTS-RIBBON_BOW.description": "拾起时，将一张[gold]遗恨[/gold]加入你的[gold]牌组[/gold]。从你的[gold]牌组[/gold]中选择[blue]{SelectCount}[/blue]张攻击牌或技能牌，[gold]附魔[/gold]：[purple]{EnchantmentName}[/purple]。",
"TOUHOUANCIENTS-RIBBON_BOW.eventDescription": "将一张[gold]遗恨[/gold]加入你的[gold]牌组[/gold]。从你的[gold]牌组[/gold]中选择[blue]{SelectCount}[/blue]张攻击牌或技能牌，[gold]附魔[/gold]：[purple]{EnchantmentName}[/purple]。",
"TOUHOUANCIENTS-RIBBON_BOW.selectionScreenPrompt": "选择[blue]{SelectCount}[/blue]张牌进行[gold]附魔[/gold]",
"TOUHOUANCIENTS-RIBBON_BOW.flavor": ""
```

### 英文翻译
| 字段 | 翻译 |
|------|------|
| `.title` | `Ribbon Bow` |
| `.description` | `Upon pickup, add a [gold]Grudge[/gold] to your [gold]Deck[/gold]. Choose [blue]{SelectCount}[/blue] Attacks or Skills from your [gold]Deck[/gold] and [gold]enchant[/gold] them with [purple]{EnchantmentName}[/purple].` |
| `.eventDescription` | `Add a [gold]Grudge[/gold] to your [gold]Deck[/gold]. Choose [blue]{SelectCount}[/blue] Attacks or Skills from your [gold]Deck[/gold] and [gold]enchant[/gold] them with [purple]{EnchantmentName}[/purple].` |
| `.selectionScreenPrompt` | `Choose [blue]{SelectCount}[/blue] cards to [gold]enchant[/gold]` |
| `.flavor` | `""`（留空） |

### 重做说明（2026-08-10）
- 拾起效果新增：将一张[遗恨](`TOUHOUANCIENTS-YUAN_HEN`)加入牌组
- 附魔数量改为动态变量 `{SelectCount}`（默认 2），从硬编码 2 调整

### 关联卡牌：遗恨

**键名**: `TOUHOUANCIENTS-YUAN_HEN`（`scripts/cards/YuanHen.cs`）

| 语言 | `.title` | `.description` |
|------|----------|----------------|
| zhs | `遗恨` | `如果这张牌在你的[gold]手牌[/gold]中，你从非手牌区打出牌时，将一张[gold]毒素[/gold]加入你的[gold]手牌[/gold]。` |
| eng/jpn | `Grudge` | `While this card is in your [gold]Hand[/gold], whenever you play a card from a pile other than your [gold]Hand[/gold], add a [gold]Toxic[/gold] to your [gold]Hand[/gold].` |

---

## 蔷薇皇冠

**键名**: `TOUHOUANCIENTS-ROSE_CROWN`

### 中文原文
```json
"TOUHOUANCIENTS-ROSE_CROWN.title": "蔷薇皇冠",
"TOUHOUANCIENTS-ROSE_CROWN.description": "在每场战斗开始时，获得[blue]{ThornsAmount}[/blue]层[gold]荆棘[/gold]与[blue]{PlatingAmount}[/blue]层[gold]覆甲[/gold]。",
"TOUHOUANCIENTS-ROSE_CROWN.flavor": "六个无名小人偶，权力熏心争王位。记者黑心散谣言，六个只剩五。"
```

### 英文翻译
| 字段 | 翻译 |
|------|------|
| `.title` | `Rose Crown` |
| `.description` | `At the start of each combat, gain [blue]{ThornsAmount}[/blue] [gold]Thorns[/gold] and [blue]{PlatingAmount}[/blue] [gold]Plating[/gold].` |
| `.flavor` | `Six little nameless dolls vied for the throne, drunk on power; one was undone by a black-hearted reporter's rumors and then there were five.` |

---

## 恶毒的童话书

**键名**: `TOUHOUANCIENTS-MALICIOUS_FAIRY_TALE`

### 中文原文
```json
"TOUHOUANCIENTS-MALICIOUS_FAIRY_TALE.title": "恶毒的童话书",
"TOUHOUANCIENTS-MALICIOUS_FAIRY_TALE.description": "在每场战斗开始时，所有敌人获得[blue]{ThornsAmount}[/blue]层[gold]荆棘[/gold]。在你的回合开始时，获得[blue]{Power}[/blue]点[gold]力量[/gold]。",
"TOUHOUANCIENTS-MALICIOUS_FAIRY_TALE.flavor": ""
```

### 英文翻译
| 字段 | 翻译 |
|------|------|
| `.title` | `Malicious Fairy Tale` |
| `.description` | `At the start of each combat, ALL enemies gain [blue]{ThornsAmount}[/blue] [gold]Thorns[/gold]. At the start of your turn, gain [blue]{Power}[/blue] [gold]Strength[/gold].` |
| `.flavor` | `""`（留空） |

---

## 荒疫特调

**键名**: `TOUHOUANCIENTS-PLAGUE_BLEND`

### 中文原文
```json
"TOUHOUANCIENTS-PLAGUE_BLEND.title": "荒疫特调",
"TOUHOUANCIENTS-PLAGUE_BLEND.description": "在每个回合开始时获得{Energy:energyIcons()}。第[blue]{TriggerTurn}[/blue]回合开始时，给予自身[blue]{PoisonAmount}[/blue]层[gold]中毒[/gold]。",
"TOUHOUANCIENTS-PLAGUE_BLEND.flavor": ""
```

### 英文翻译
| 字段 | 翻译 |
|------|------|
| `.title` | `Blight Blend` |
| `.description` | `Gain {Energy:energyIcons()} at the start of each turn.  At the start of turn [blue]{TriggerTurn}[/blue], apply [blue]{PoisonAmount}[/blue] [gold]Poison[/gold] to yourself.` |
| `.flavor` | `""`（留空） |

---

## 缄默魔偶

**键名**: `TOUHOUANCIENTS-SILENCE_DOLL`

### 中文原文
```json
"TOUHOUANCIENTS-SILENCE_DOLL.title": "缄默魔偶",
"TOUHOUANCIENTS-SILENCE_DOLL.description": "每回合开始时，选择一张上回合进入过[gold]弃牌堆[/gold]的卡牌放入[gold]手牌[/gold]，这张牌直到打出前获得[gold]保留[/gold]。",
"TOUHOUANCIENTS-SILENCE_DOLL.selectionScreenPrompt": "选择一张牌加入你的手牌。",
"TOUHOUANCIENTS-SILENCE_DOLL.flavor": ""
```

### 英文翻译
| 字段 | 翻译 |
|------|------|
| `.title` | `Silence Doll` |
| `.description` | `At the start of each turn, choose a card that entered [gold]Discard Pile[/gold] last turn and put it into your [gold]Hand[/gold]. It gains [gold]Retain[/gold] until played.` |
| `.selectionScreenPrompt` | `Choose a card to add to your Hand.` |
| `.flavor` | `""`（留空） |

---

## 弘川之骨

**键名**: `TOUHOUANCIENTS-REPOSITORY_OF_HIROKAWA`

### 中文原文
```json
"TOUHOUANCIENTS-REPOSITORY_OF_HIROKAWA.title": "弘川之骨",
"TOUHOUANCIENTS-REPOSITORY_OF_HIROKAWA.description": "回合结束时，如果你本回合只打出过[gold]能力牌[/gold]，获得[blue]{BufferAmount}[/blue]层[gold]缓冲[/gold]。",
"TOUHOUANCIENTS-REPOSITORY_OF_HIROKAWA.flavor": ""
```

### 英文翻译
| 字段 | 翻译 |
|------|------|
| `.title` | `Repository of Hirokawa` |
| `.description` | `At the end of your turn, if you only played [gold]Powers[/gold] this turn, gain [blue]{BufferAmount}[/blue] [gold]Buffer[/gold].` |
| `.flavor` | `""`（留空） |

---

## 天冠

**键名**: `TOUHOUANCIENTS-SKY_HAT`

### 中文原文
```json
"TOUHOUANCIENTS-SKY_HAT.title": "天冠",
"TOUHOUANCIENTS-SKY_HAT.description": "你每获得[blue]{BlockPerIntangible}[/blue][gold]格挡[/gold]，将[blue]{Cards}[/blue]张[gold]灵魂+[/gold]加入[gold]抽牌堆[/gold]。",
"TOUHOUANCIENTS-SKY_HAT.flavor": ""
```

### 英文翻译
| 字段 | 翻译 |
|------|------|
| `.title` | `Sky Hat` |
| `.description` | `Whenever you gain [blue]{BlockPerIntangible}[/blue] [gold]Block[/gold], add [blue]{Cards}[/blue] [gold]Soul+[/gold] into your [gold]Draw Pile[/gold].` |
| `.flavor` | `""`（留空） |

---

## 反魂蝶

**键名**: `TOUHOUANCIENTS-SOUL_BUTTERFLY`

### 中文原文
```json
"TOUHOUANCIENTS-SOUL_BUTTERFLY.title": "反魂蝶",
"TOUHOUANCIENTS-SOUL_BUTTERFLY.description": "当你的生命值将要降低至[blue]0[/blue]或以下时，回复到[blue]{ReviveHp}[/blue]血，获得[blue]{IntangibleAmount}[/blue]层[gold]无实体[/gold]。然后休眠[blue]{DormantTurns}[/blue]个回合。",
"TOUHOUANCIENTS-SOUL_BUTTERFLY.flavor": ""
```

### 英文翻译
| 字段 | 翻译 |
|------|------|
| `.title` | `Soul Butterfly` |
| `.description` | `When your HP would be reduced to [blue]0[/blue], heal to [blue]{ReviveHp}[/blue] HP, gain [blue]{IntangibleAmount}[/blue] [gold]Intangible[/gold], then become dormant for [blue]{DormantTurns}[/blue] turns.` |
| `.flavor` | `""`（留空） |

---

## 弹幕的亡灵

**键名**: `TOUHOUANCIENTS-DANMUKU_GHOST`

### 中文原文
```json
"TOUHOUANCIENTS-DANMUKU_GHOST.title": "弹幕的亡灵",
"TOUHOUANCIENTS-DANMUKU_GHOST.description": "敌人的回合结束时，若其进行过攻击但未造成伤害，给予其[blue]{ShrinkAmount}[/blue]回合[gold]缩小[/gold]。",
"TOUHOUANCIENTS-DANMUKU_GHOST.flavor": ""
```

### 英文翻译
| 字段 | 翻译 |
|------|------|
| `.title` | `Danmaku Ghost` |
| `.description` | `At the end of an enemy's turn, if it attacked but dealt no damage, apply [blue]{ShrinkAmount}[/blue] [gold]Shrink[/gold] to it.` |
| `.flavor` | `""`（留空） |

---

## 幽灵折扇

**键名**: `TOUHOUANCIENTS-GHOST_FAN`

### 中文原文
```json
"TOUHOUANCIENTS-GHOST_FAN.title": "幽灵折扇",
"TOUHOUANCIENTS-GHOST_FAN.description": "拾起时，选择至多[blue]3[/blue]张[gold]技能牌[/gold]，为这些牌[gold]附魔[/gold]：[purple]{EnchantmentName}[/purple]。",
"TOUHOUANCIENTS-GHOST_FAN.eventDescription": "选择至多[blue]3[/blue]张[gold]技能牌[/gold]，为这些牌[gold]附魔[/gold]：[purple]{EnchantmentName}[/purple]。",
"TOUHOUANCIENTS-GHOST_FAN.selectionScreenPrompt": "选择至多[blue]3[/blue]张技能牌进行[gold]附魔[/gold]",
"TOUHOUANCIENTS-GHOST_FAN.flavor": ""
```

### 英文翻译
| 字段 | 翻译 |
|------|------|
| `.title` | `Ghost Fan` |
| `.description` | `Upon pickup, choose up to [blue]3[/blue] [gold]Skills[/gold] and [gold]enchant[/gold] them with [purple]{EnchantmentName}[/purple].` |
| `.eventDescription` | `Choose up to [blue]3[/blue] [gold]Skills[/gold] and [gold]enchant[/gold] them with [purple]{EnchantmentName}[/purple].` |
| `.selectionScreenPrompt` | `Choose up to [blue]3[/blue] Skills to [gold]enchant[/gold]` |
| `.flavor` | `""`（留空） |

---

## 墨染的樱花

**键名**: `TOUHOUANCIENTS-INK_DYED_CHERRY_BLOSSOMS`

### 中文原文
```json
"TOUHOUANCIENTS-INK_DYED_CHERRY_BLOSSOMS.title": "墨染的樱花",
"TOUHOUANCIENTS-INK_DYED_CHERRY_BLOSSOMS.description": "在每个回合开始时获得{Energy:energyIcons()}并失去[blue]1[/blue]点[gold]最大生命值[/gold]。你可以在[gold]休息处[/gold][pink]赏樱[/pink]。",
"TOUHOUANCIENTS-INK_DYED_CHERRY_BLOSSOMS.flavor": ""
```

### 英文翻译
| 字段 | 翻译 |
|------|------|
| `.title` | `Ink-Dyed Cherry Blossoms` |
| `.description` | `At the start of each turn, gain {Energy:energyIcons()} and lose [blue]1[/blue] [gold]Max HP[/gold]. You may [pink]Hanami[/pink] at [gold]Rest Sites[/gold].` |
| `.flavor` | `""`（留空） |

---

## 幽魂酒盅

**键名**: `TOUHOUANCIENTS-SOUL_SAKE_CUP`

### 中文原文
```json
"TOUHOUANCIENTS-SOUL_SAKE_CUP.title": "幽魂酒盅",
"TOUHOUANCIENTS-SOUL_SAKE_CUP.description": "拾起时，将你的最大生命值提升[blue]{MaxHpGain}[/blue]点，然后将生命值降低至[blue]{SetHp}[/blue]。",
"TOUHOUANCIENTS-SOUL_SAKE_CUP.eventDescription": "将你的最大生命值提升[blue]{MaxHpGain}[/blue]点，然后将生命值降低至[blue]{SetHp}[/blue]。",
"TOUHOUANCIENTS-SOUL_SAKE_CUP.flavor": ""
```

### 英文翻译
| 字段 | 翻译 |
|------|------|
| `.title` | `Sake Cup` |
| `.description` | `Upon pickup, increase your Max HP by [blue]{MaxHpGain}[/blue], then set your HP to [blue]{SetHp}[/blue].` |
| `.eventDescription` | `Increase your Max HP by [blue]{MaxHpGain}[/blue], then set your HP to [blue]{SetHp}[/blue].` |
| `.flavor` | `""`（留空） |

---

## 人魂灯

**键名**: `TOUHOUANCIENTS-SOUL_LATTERN`

### 中文原文
```json
"TOUHOUANCIENTS-SOUL_LATTERN.title": "人魂灯",
"TOUHOUANCIENTS-SOUL_LATTERN.description": "每场战斗首次有任意单位的生命值低于[blue]50%[/blue]时，进入[gold]死神形态[/gold]。",
"TOUHOUANCIENTS-SOUL_LATTERN.flavor": "死是凉爽的夏夜，可供人无忧的安眠。"
```

### 英文翻译
| 字段 | 翻译 |
|------|------|
| `.title` | `Soul Lantern` |
| `.description` | `The first time any unit's HP drops below [blue]50%[/blue] each combat, enter [gold]Reaper Form[/gold].` |
| `.flavor` | `Death is a cool summer night, where one may sleep without a care.` |

---

## 黄泉之期票

**键名**: `TOUHOUANCIENTS-TICKET_TO_NETHERWORLD`

### 中文原文
```json
"TOUHOUANCIENTS-TICKET_TO_NETHERWORLD.title": "黄泉之期票",
"TOUHOUANCIENTS-TICKET_TO_NETHERWORLD.description": "拾起时，将[blue]1[/blue]张[gold]生者必灭之理[/gold]加入牌组。",
"TOUHOUANCIENTS-TICKET_TO_NETHERWORLD.eventDescription": "将[blue]1[/blue]张[gold]生者必灭之理[/gold]加入牌组。",
"TOUHOUANCIENTS-TICKET_TO_NETHERWORLD.flavor": ""
```

### 英文翻译
| 字段 | 翻译 |
|------|------|
| `.title` | `Ticket to Netherworld` |
| `.description` | `Upon pickup, add [blue]1[/blue] [gold]All Living Things Must Perish[/gold] to your [gold]Deck[/gold].` |
| `.eventDescription` | `Add [blue]1[/blue] [gold]All Living Things Must Perish[/gold] to your [gold]Deck[/gold].` |
| `.flavor` | `""`（留空） |

---

## 西行妖枯枝

**键名**: `TOUHOUANCIENTS-SAIGYOUJI_BRANCH`

### 中文原文
```json
"TOUHOUANCIENTS-SAIGYOUJI_BRANCH.title": "西行妖枯枝",
"TOUHOUANCIENTS-SAIGYOUJI_BRANCH.description": "每当你[gold]消耗[/gold]一张牌，增加一张带有[gold]虚无[/gold]的随机卡牌到你的[gold]手牌[/gold]并获得[blue]{BlockAmount}[/blue][gold]格挡[/gold]。",
"TOUHOUANCIENTS-SAIGYOUJI_BRANCH.flavor": "请勿用作添柴。"
```

### 英文翻译
| 字段 | 翻译 |
|------|------|
| `.title` | `Saigyouji's Withered Branch` |
| `.description` | `Whenever you [gold]Exhaust[/gold] a card, add a random card with [gold]Ethereal[/gold] to your [gold]Hand[/gold] and gain [blue]{BlockAmount}[/blue] [gold]Block[/gold].` |
| `.flavor` | `Do not use as kindling.` |

---

## 绀珠之药

**键名**: `TOUHOUANCIENTS-KONSHII_NO_KUSURI`

### 中文原文
```json
"TOUHOUANCIENTS-KONSHII_NO_KUSURI.title": "绀珠之药",
"TOUHOUANCIENTS-KONSHII_NO_KUSURI.description": "在每场战斗开始时，将[blue]1[/blue]张[gold]绀珠之药[/gold]放入你的[gold]手牌[/gold]。",
"TOUHOUANCIENTS-KONSHII_NO_KUSURI.flavor": ""
```

### 英文翻译
| 字段 | 翻译 |
|------|------|
| `.title` | `Ultramarine Orb Elixir` |
| `.description` | `At the start of each combat, add [blue]1[/blue] [gold]Ultramarine Orb Elixir[/gold] to your [gold]Hand[/gold].` |
| `.flavor` | `""`（留空） |

---

## 龙颈之玉

**键名**: `TOUHOUANCIENTS-RYUKEI_NO_TAMA`

### 中文原文
```json
"TOUHOUANCIENTS-RYUKEI_NO_TAMA.title": "龙颈之玉",
"TOUHOUANCIENTS-RYUKEI_NO_TAMA.description": "你每打出[blue]{Card}[/blue]张牌，将一张带有[gold]虚无[/gold]、辉星费用为[blue]0[/blue]的[gold]七星[/gold]放入你的[gold]手牌[/gold]。",
"TOUHOUANCIENTS-RYUKEI_NO_TAMA.flavor": ""
```

### 英文翻译
| 字段 | 翻译 |
|------|------|
| `.title` | `Jewel from the Dragon's Neck` |
| `.description` | `Every [blue]{Card}[/blue] cards you play, put a [gold]Seven Stars[/gold] with [gold]Ethereal[/gold] and [blue]0[/blue] Stars cost into your [gold]Hand[/gold].` |
| `.flavor` | `""`（留空） |

---

## 火鼠的皮衣

**键名**: `TOUHOUANCIENTS-HINEZUMI_NO_KAWAGOROMO`

### 中文原文
```json
"TOUHOUANCIENTS-HINEZUMI_NO_KAWAGOROMO.title": "火鼠的皮衣",
"TOUHOUANCIENTS-HINEZUMI_NO_KAWAGOROMO.description": "在战斗开始时，将[blue]{BurnCount}[/blue]张[gold]灼伤[/gold]加入你的[gold]抽牌堆[/gold]。受到来自[gold]灼伤[/gold]的伤害时，免疫之并获得[blue]{Block}[/blue]点[gold]格挡[/gold]与[blue]{Thorns}[/blue]层[gold]荆棘[/gold]，在下回合额外抽[blue]1[/blue]张牌。",
"TOUHOUANCIENTS-HINEZUMI_NO_KAWAGOROMO.flavor": ""
```

### 英文翻译
| 字段 | 翻译 |
|------|------|
| `.title` | `Robe of Fire Rat` |
| `.description` | `At the start of combat, add [blue]{BurnCount}[/blue] [gold]Burn[/gold] into your [gold]Draw Pile[/gold]. When you take damage from [gold]Burn[/gold], negate it and gain [blue]{Block}[/blue] [gold]Block[/gold] and [blue]{Thorns}[/blue] [gold]Thorns[/gold], next turn, draw [blue]1[/blue] extra card.` |
| `.flavor` | `""`（留空） |

---

## 燕之子安贝

**键名**: `TOUHOUANCIENTS-TSUBAME_NO_KOYASUGAI`

### 中文原文
```json
"TOUHOUANCIENTS-TSUBAME_NO_KOYASUGAI.title": "燕之子安贝",
"TOUHOUANCIENTS-TSUBAME_NO_KOYASUGAI.description": "拾起时，将你的最大生命值提升[blue]{MaxHpGain}[/blue]点。进入新的房间时，若你的生命值少于[blue]40%[/blue]则回复到[blue]40%[/blue]。",
"TOUHOUANCIENTS-TSUBAME_NO_KOYASUGAI.eventDescription": "将你的最大生命值提升[blue]{MaxHpGain}[/blue]点。进入新的房间时，若你的生命值少于[blue]40%[/blue]则回复到[blue]40%[/blue]。",
"TOUHOUANCIENTS-TSUBAME_NO_KOYASUGAI.flavor": ""
```

### 英文翻译
| 字段 | 翻译 |
|------|------|
| `.title` | `Swallow's Cowrie Shell` |
| `.description` | `Upon pickup, increase your Max HP by [blue]{MaxHpGain}[/blue]. Upon entering a new room, if your HP is below [blue]40%[/blue], heal to [blue]40%[/blue].` |
| `.eventDescription` | `Increase your Max HP by [blue]{MaxHpGain}[/blue]. Upon entering a new room, if your HP is below [blue]40%[/blue], heal to [blue]40%[/blue].` |
| `.flavor` | `""`（留空） |

---

## 佛御石之钵

**键名**: `TOUHOUANCIENTS-HOTOKE_MISHI_ISHI_NO_HACHI`

### 中文原文
```json
"TOUHOUANCIENTS-HOTOKE_MISHI_ISHI_NO_HACHI.title": "佛御石之钵",
"TOUHOUANCIENTS-HOTOKE_MISHI_ISHI_NO_HACHI.description": "拾起时，失去[blue]{MaxHpLoss}[/blue]点最大生命值。在每场战斗开始时，获得[blue]{Dexterity}[/blue]点[gold]敏捷[/gold]与[blue]{StartBlock}[/blue]点[gold]格挡[/gold]。",
"TOUHOUANCIENTS-HOTOKE_MISHI_ISHI_NO_HACHI.eventDescription": "失去[blue]{MaxHpLoss}[/blue]点最大生命值。在每场战斗开始时，获得[blue]{Dexterity}[/blue]点[gold]敏捷[/gold]与[blue]{StartBlock}[/blue]点[gold]格挡[/gold]。",
"TOUHOUANCIENTS-HOTOKE_MISHI_ISHI_NO_HACHI.flavor": ""
```

### 英文翻译
| 字段 | 翻译 |
|------|------|
| `.title` | `Buddha's Stone Bowl` |
| `.description` | `Upon pickup, lose [blue]{MaxHpLoss}[/blue] Max HP. At the start of each combat, gain [blue]{Dexterity}[/blue] [gold]Dexterity[/gold] and [blue]{StartBlock}[/blue] [gold]Block[/gold].` |
| `.eventDescription` | `Lose [blue]{MaxHpLoss}[/blue] Max HP. At the start of each combat, gain [blue]{Dexterity}[/blue] [gold]Dexterity[/gold] and [blue]{StartBlock}[/blue] [gold]Block[/gold].` |
| `.flavor` | `""`（留空） |

---

## 蓬莱的玉枝

**键名**: `TOUHOUANCIENTS-HOURAI_NO_TAMAE`

### 中文原文
```json
"TOUHOUANCIENTS-HOURAI_NO_TAMAE.title": "蓬莱的玉枝",
"TOUHOUANCIENTS-HOURAI_NO_TAMAE.description": "每场战斗开始时，为你的随机[blue]{EnchantCount}[/blue]张牌[gold]附魔[/gold]：[purple]梦色[/purple]。",
"TOUHOUANCIENTS-HOURAI_NO_TAMAE.flavor": ""
```

### 英文翻译
| 字段 | 翻译 |
|------|------|
| `.title` | `Jeweled Branch of Hourai` |
| `.description` | `At the start of each combat, [gold]enchant[/gold] [blue]{EnchantCount}[/blue] random cards in your [gold]Deck[/gold] with [purple]Dreamy[/purple].` |
| `.flavor` | `""`（留空） |

---

## 永远亭座药

**键名**: `TOUHOUANCIENTS-EIENTEI_ZAKUSHI`

### 中文原文
```json
"TOUHOUANCIENTS-EIENTEI_ZAKUSHI.title": "永远亭座药",
"TOUHOUANCIENTS-EIENTEI_ZAKUSHI.description": "拾起时，获得[blue]{PotionSlots}[/blue]个[gold]药水栏位[/gold]并用随机[gold]药水[/gold]填满你的[gold]药水栏位[/gold]。在你的回合开始时，你每拥有一瓶[gold]药水[/gold]，对随机一个敌人造成[blue]{DamagePerPotion}[/blue]点伤害。",
"TOUHOUANCIENTS-EIENTEI_ZAKUSHI.eventDescription": "获得[blue]{PotionSlots}[/blue]个[gold]药水栏位[/gold]并用随机[gold]药水[/gold]填满你的[gold]药水栏位[/gold]。在你的回合开始时，你每拥有一瓶[gold]药水[/gold]，对随机一个敌人造成[blue]{DamagePerPotion}[/blue]点伤害。",
"TOUHOUANCIENTS-EIENTEI_ZAKUSHI.flavor": ""
```

### 英文翻译
| 字段 | 翻译 |
|------|------|
| `.title` | `Eientei Zakushi` |
| `.description` | `Upon pickup, gain [blue]{PotionSlots}[/blue] [gold]Potion Slot[/gold] and fill all empty [gold]Potion Slots[/gold] with random [gold]Potions[/gold]. At the start of your turn, for each [gold]Potion[/gold] you have, deal [blue]{DamagePerPotion}[/blue] damage to a random enemy.` |
| `.eventDescription` | `Gain [blue]{PotionSlots}[/blue] [gold]Potion Slot[/gold] and fill all empty [gold]Potion Slots[/gold] with random [gold]Potions[/gold]. At the start of your turn, for each [gold]Potion[/gold] you have, deal [blue]{DamagePerPotion}[/blue] damage to a random enemy.` |
| `.flavor` | `""`（留空） |


---

## 辉夜姬秘宝

**键名**: `TOUHOUANCIENTS-KAGUYA_SECRET_TREASURE`

### 中文原文
```json
"TOUHOUANCIENTS-KAGUYA_SECRET_TREASURE.title": "辉夜姬秘宝",
"TOUHOUANCIENTS-KAGUYA_SECRET_TREASURE.description": "每场战斗开始时，从[blue]{Cards}[/blue]张[green]升级过的[/green]其它角色的牌库中选择一张加入[gold]手牌[/gold]。打出这张牌后，其原始复制会额外出现在[gold]战斗奖励[/gold]中。",
"TOUHOUANCIENTS-KAGUYA_SECRET_TREASURE.flavor": "",
"TOUHOUANCIENTS-KAGUYA_SECRET_TREASURE.selectionScreenPrompt": "选择一张牌"
```

### 英文翻译
| 字段 | 翻译 |
|------|------|
| `.title` | `Kaguya's Secret Treasure` |
| `.description` | `At the start of each combat, choose one of [blue]{Cards}[/blue] [green]Upgraded[/green] cards from other characters' pools and add it to your [gold]Hand[/gold]. After playing this card, its original copy additionally appears in [gold]combat rewards[/gold].` |
| `.selectionScreenPrompt` | `Choose a card` |
| `.flavor` | `""`（留空） |

---

## 迷你八卦炉

**键名**: `TOUHOUANCIENTS-MINI_HAKKERO`

### 中文原文
```json
"TOUHOUANCIENTS-MINI_HAKKERO.title": "迷你八卦炉",
"TOUHOUANCIENTS-MINI_HAKKERO.description": "回合结束时，消耗[blue]1~3[/blue]张手牌。若消耗的牌不小于[blue]{Cards}[/blue]张，下个回合开始时获得{Energy:energyIcons()}。",
"TOUHOUANCIENTS-MINI_HAKKERO.flavor": "能将魔法的波纹集中一处朝前方发射的魔法武器。",
"TOUHOUANCIENTS-MINI_HAKKERO.selectionScreenPrompt": "选择1~3张牌消耗"
```

### 英文翻译
| 字段 | 翻译 |
|------|------|
| `.title` | `Mini Hakkero` |
| `.description` | `At end of turn, [gold]Exhaust[/gold] [blue]1~3[/blue] cards from your [gold]Hand[/gold]. If at least [blue]{Cards}[/blue] {Cards:plural:card was|cards were} exhausted, gain {Energy:energyIcons()} at the start of next turn.` |
| `.selectionScreenPrompt` | `Choose 1~3 cards to Exhaust` |
| `.flavor` | `A magical weapon that focuses magical waves into one point and fires them forward.` |

---

## 恋色手电筒

**键名**: `TOUHOUANCIENTS-LOVE_COLOR_FLASHLIGHT`

### 中文原文
```json
"TOUHOUANCIENTS-LOVE_COLOR_FLASHLIGHT.title": "恋色手电筒",
"TOUHOUANCIENTS-LOVE_COLOR_FLASHLIGHT.description": "拾起时，将[blue]1[/blue]张[gold]极限火花[/gold]加入你的[gold]牌组[/gold]。",
"TOUHOUANCIENTS-LOVE_COLOR_FLASHLIGHT.eventDescription": "将[blue]1[/blue]张[gold]极限火花[/gold]加入你的[gold]牌组[/gold]。",
"TOUHOUANCIENTS-LOVE_COLOR_FLASHLIGHT.flavor": "不华丽就不是魔法了！弹幕最重要的是火力Da☆Ze！"
```

### 英文翻译
| 字段 | 翻译 |
|------|------|
| `.title` | `Flashlight of Love` |
| `.description` | `Upon pickup, add [blue]1[/blue] [gold]Master Spark[/gold] to your [gold]Deck[/gold].` |
| `.eventDescription` | `Add [blue]1[/blue] [gold]Master Spark[/gold] to your [gold]Deck[/gold].` |
| `.flavor` | `If it's not flashy, it's not magic! The most important thing about danmaku is firepower Da☆Ze!` |

---

## 彗星加速器

**键名**: `TOUHOUANCIENTS-COMET_ACCELERATOR`

### 中文原文
```json
"TOUHOUANCIENTS-COMET_ACCELERATOR.title": "彗星加速器",
"TOUHOUANCIENTS-COMET_ACCELERATOR.description": "在每个回合开始时，额外抽[blue]2[/blue]张牌，并将[blue]{DazeNum}[/blue]张[gold]晕眩[/gold]加入弃牌堆。",
"TOUHOUANCIENTS-COMET_ACCELERATOR.flavor": "携带书本逃离红魔馆的速度是每秒11.2米。"
```

### 英文翻译
| 字段 | 翻译 |
|------|------|
| `.title` | `Comet Accelerator` |
| `.description` | `At the start of each turn, draw [blue]2[/blue] additional cards and add [blue]{DazeNum}[/blue] [gold]Daze[/gold] into your [gold]Discard Pile[/gold].` |
| `.flavor` | `The speed required to escape the Scarlet Devil Mansion while carrying books is 11.2 meters per second.` |

---

## 金平糖罐

**键名**: `TOUHOUANCIENTS-KOMPEITO_POT`

### 中文原文
```json
"TOUHOUANCIENTS-KOMPEITO_POT.title": "金平糖罐",
"TOUHOUANCIENTS-KOMPEITO_POT.description": "你的[gold]卡牌奖励[/gold]中将额外出现一张[green]升级过的[/green][gold]能力牌[/gold]，选取[blue]3[/blue]张后失效。",
"TOUHOUANCIENTS-KOMPEITO_POT.flavor": "如同繁星一般闪烁的，孩子们与妖精们的挚爱。"
```

### 英文翻译
| 字段 | 翻译 |
|------|------|
| `.title` | `Konpeito Pot` |
| `.description` | `Your [gold]Card Rewards[/gold] contain an additional [green]Upgraded[/green] [gold]Power[/gold]. Expires after [blue]3[/blue] picks.` |
| `.flavor` | `Like twinkling stars, beloved by children and fairies alike.` |

---

## 星尘扫帚

**键名**: `TOUHOUANCIENTS-STARDUST_BROOM`

### 中文原文
```json
"TOUHOUANCIENTS-STARDUST_BROOM.title": "星尘扫帚",
"TOUHOUANCIENTS-STARDUST_BROOM.description": "初始充能[blue]2[/blue]，最大充能[blue]3[/blue]。你可以消耗一层充能无视当前的路线选择下一层的房间。每经过[blue]3[/blue]个房间获得[blue]1[/blue]充能。",
"TOUHOUANCIENTS-STARDUST_BROOM.flavor": "世上本没有魔法扫帚，坐的人多了，也便有了。"
```

### 英文翻译
| 字段 | 翻译 |
|------|------|
| `.title` | `Stardust Broom` |
| `.description` | `Start with [blue]2[/blue] charges, max [blue]3[/blue] charges. You may ignore paths when choosing the next rooms to travel to, consuming [blue]1[/blue] charge per use. Gain [blue]1[/blue] charge every [blue]3[/blue] rooms.` |
| `.flavor` | `There was never a magic broom in this world, but when enough people ride it, it becomes one.` |

---

## 魔女的炼药锅

**键名**: `TOUHOUANCIENTS-WITCHS_CAULDRON`

### 中文原文
```json
"TOUHOUANCIENTS-WITCHS_CAULDRON.title": "魔女的炼药锅",
"TOUHOUANCIENTS-WITCHS_CAULDRON.description": "拾起时，获得[blue]2[/blue]个[gold]药水栏位[/gold]。你可以在[gold]休息处[/gold]炼药。",
"TOUHOUANCIENTS-WITCHS_CAULDRON.eventDescription": "获得[blue]2[/blue]个[gold]药水栏位[/gold]。你可以在[gold]休息处[/gold]炼药。",
"TOUHOUANCIENTS-WITCHS_CAULDRON.flavor": "炼药锅里有股洗不掉的蘑菇味。"
```

### 英文翻译
| 字段 | 翻译 |
|------|------|
| `.title` | `Witch's Cauldron` |
| `.description` | `Upon pickup, gain [blue]2[/blue] [gold]Potion Slots[/gold]. You may [gold]Brew[/gold] at [gold]Rest Sites[/gold].` |
| `.eventDescription` | `Gain [blue]2[/blue] [gold]Potion Slots[/gold]. You may [gold]Brew[/gold] at [gold]Rest Sites[/gold].` |
| `.flavor` | `The cauldron has a lingering smell of mushrooms that just won't wash off.` |

---

## 不稳定魔瓶

**键名**: `TOUHOUANCIENTS-UNSTABLE_BOTTLE`

### 中文原文
```json
"TOUHOUANCIENTS-UNSTABLE_BOTTLE.title": "不稳定魔瓶",
"TOUHOUANCIENTS-UNSTABLE_BOTTLE.description": "在每个回合开始时，随机为[gold]抽牌堆[/gold]与[gold]弃牌堆[/gold]中的各[blue]1[/blue]张牌[gold]附魔[/gold]：[purple]华彩[/purple]。",
"TOUHOUANCIENTS-UNSTABLE_BOTTLE.flavor": "请不要打探少女的裙中藏了什么哦？"
```

### 英文翻译
| 字段 | 翻译 |
|------|------|
| `.title` | `Unstable Bottle` |
| `.description` | `At the start of each turn, randomly [gold]enchant[/gold] [blue]1[/blue] card in your [gold]Draw Pile[/gold] and [blue]1[/blue] card in your [gold]Discard Pile[/gold] with [purple]Glam[/purple].` |
| `.flavor` | `Please don't go poking around under a maiden's skirt, okay?` |

---

## 太阳系仪

**键名**: `TOUHOUANCIENTS-GLOBE`

### 中文原文
```json
"TOUHOUANCIENTS-GLOBE.title": "太阳系仪",
"TOUHOUANCIENTS-GLOBE.description": "以保留[green]升级[/green]的状态变化[blue]{Cards}[/blue]张牌。",
"TOUHOUANCIENTS-GLOBE.flavor": "天阶夜色凉如水，坐看牵牛织女星。"
```

### 英文翻译
| 字段 | 翻译 |
|------|------|
| `.title` | `Globe` |
| `.description` | `Transform [blue]{Cards}[/blue] cards, keeping their [green]Upgrades[/green].` |
| `.flavor` | `The night stretches cool as water, as I sit and watch the Weaver and the Cowherd stars.` |


---

## 蘑菇便当

**键名**: `TOUHOUANCIENTS-MUSHROOM_BENTO`

### 中文原文
```json
"TOUHOUANCIENTS-MUSHROOM_BENTO.title": "蘑菇便当",
"TOUHOUANCIENTS-MUSHROOM_BENTO.description": "在每个回合开始时获得{Energy:energyIcons()}。在你的回合结束时，如果你的手牌数不小于[blue]{Cards}[/blue]，将一张[gold]孢子心灵[/gold]加入抽牌堆。",
"TOUHOUANCIENTS-MUSHROOM_BENTO.flavor": "用八卦炉的火力烧熟米饭，并把经过数日独方调配煮熬的（超大量的）各种品类的可食用蘑菇煮成汤汁浇在上面，无论是外观还是口味都是一绝。",
"TOUHOUANCIENTS-MUSHROOM_BENTO.mushroom": "借助魔理沙的蘑菇料理技巧好好料理了，不会受到负面影响。"
```

### 英文翻译
| 字段 | 翻译 |
|------|------|
| `.title` | `Mushroom Bento` |
| `.description` | `Gain {Energy:energyIcons()} at the start of each turn.  At the end of your turn, if you have at least [blue]{Cards}[/blue] cards in your [gold]Hand[/gold], add a [gold]Spore Mind[/gold] to your [gold]Draw Pile[/gold].` |
| `.flavor` | `Rice cooked with Hakkero firepower, topped with a soup made from days of secret-recipe-brewed (massive amounts of) edible mushrooms. A feast for both the eyes and the palate.` |
| `.mushroom` | `Marisa's mushroom cooking has been put to good use—no negative effects will occur.` |

---

## 纯粹的自信

**键名**: `TOUHOUANCIENTS-PURE_CONFIDENCE`

### 中文原文
```json
"TOUHOUANCIENTS-PURE_CONFIDENCE.title": "纯粹的自信",
"TOUHOUANCIENTS-PURE_CONFIDENCE.description": "拾起时，将第[blue]3[/blue][gold]阶段[/gold]的地图替换为一条[red]极为凶险[/red]的充满精英与宝藏的直道。在每个回合开始时获得{Energy:energyIcons()}。",
"TOUHOUANCIENTS-PURE_CONFIDENCE.flavor": "会赢的。"
```

### 英文翻译
| 字段 | 翻译 |
|------|------|
| `.title` | `Pure Confidence` |
| `.description` | `Upon pickup, replace the Act [blue]3[/blue] map with a [red]perilous[/red] straight path filled with Elites and treasure. Gain {Energy:energyIcons()} at the start of each turn. ` |
| `.flavor` | `I will prevail.` |

---

## 不休的恚恨

**键名**: `TOUHOUANCIENTS-CEASELESS_RESENTMENT`

### 中文原文
```json
"TOUHOUANCIENTS-CEASELESS_RESENTMENT.title": "不休的恚恨",
"TOUHOUANCIENTS-CEASELESS_RESENTMENT.description": "受到来自敌人的伤害时，为该敌人施加等同于失去生命值的来源于你的[gold]怨仇[/gold]。",
"TOUHOUANCIENTS-CEASELESS_RESENTMENT.flavor": ""
```

### 英文翻译
| 字段 | 翻译 |
|------|------|
| `.title` | `Ceaseless Resentment` |
| `.description` | `When you take damage from an enemy, apply [gold]Resentment[/gold] to that enemy equal to the HP lost, sourced from you.` |
| `.flavor` | `""`（留空） |

### 备注
- **怨仇 → Resentment**: Power名 `YUAN_CHOU`，英文暂未翻译。此处作为描述文本引用使用 `Resentment`。待询问

---

## 杀意的百合

**键名**: `TOUHOUANCIENTS-MURDEROUS_LILY`

### 中文原文
```json
"TOUHOUANCIENTS-MURDEROUS_LILY.title": "杀意的百合",
"TOUHOUANCIENTS-MURDEROUS_LILY.description": "拾起时，将[blue]1[/blue]张[gold]杀戮灵气[/gold]加入你的[gold]牌组[/gold]。战斗结束时，如果没有任何单位死于[gold]杀戮灵气[/gold]，将[blue]{Cards}[/blue]张[gold]杀戮灵气[/gold]加入你的[gold]牌组[/gold]。",
"TOUHOUANCIENTS-MURDEROUS_LILY.eventDescription": "将[blue]1[/blue]张[gold]杀戮灵气[/gold]加入你的[gold]牌组[/gold]。战斗结束时，如果没有任何单位死于[gold]杀戮灵气[/gold]，将{Cards}张[gold]杀戮灵气[/gold]加入你的[gold]牌组[/gold]。",
"TOUHOUANCIENTS-MURDEROUS_LILY.flavor": ""
```

### 英文翻译
| 字段 | 翻译 |
|------|------|
| `.title` | `Murderous Lily` |
| `.description` | `Upon pickup, add [blue]1[/blue] [gold]Killing Aura[/gold] to your [gold]Deck[/gold]. At the end of combat, if no unit died from [gold]Killing Aura[/gold], add [blue]{Cards}[/blue] [gold]Killing Aura[/gold] to your [gold]Deck[/gold].` |
| `.eventDescription` | `Add [blue]1[/blue] [gold]Killing Aura[/gold] to your [gold]Deck[/gold]. At the end of combat, if no unit died from [gold]Killing Aura[/gold], add {Cards} [gold]Killing Aura[/gold] to your [gold]Deck[/gold].` |
| `.flavor` | `""`（留空） |

---

## 死黑的冠冕

**键名**: `TOUHOUANCIENTS-DEATH_BLACK_CROWN`

### 中文原文
```json
"TOUHOUANCIENTS-DEATH_BLACK_CROWN.title": "死黑的冠冕",
"TOUHOUANCIENTS-DEATH_BLACK_CROWN.description": "每回合你打出的前[blue]{CardThreshold}[/blue]张牌造成的伤害翻倍。",
"TOUHOUANCIENTS-DEATH_BLACK_CROWN.flavor": ""
```

### 英文翻译
| 字段 | 翻译 |
|------|------|
| `.title` | `Death Black Crown` |
| `.description` | `The first [blue]{CardThreshold}[/blue] cards you play each turn deal double damage.` |
| `.flavor` | `""`（留空） |

---

## 弹幕的地狱

**键名**: `TOUHOUANCIENTS-HELL_OF_BULLETS`

### 中文原文
```json
"TOUHOUANCIENTS-HELL_OF_BULLETS.title": "弹幕的地狱",
"TOUHOUANCIENTS-HELL_OF_BULLETS.description": "拾起时，将[blue]1[/blue]张[gold]纯粹的弹幕地狱[/gold]加入你的[gold]牌组[/gold]。",
"TOUHOUANCIENTS-HELL_OF_BULLETS.eventDescription": "将[blue]1[/blue]张[gold]纯粹的弹幕地狱[/gold]加入你的[gold]牌组[/gold]。",
"TOUHOUANCIENTS-HELL_OF_BULLETS.flavor": ""
```

### 英文翻译
| 字段 | 翻译 |
|------|------|
| `.title` | `Hell of Bullets` |
| `.description` | `Upon pickup, add [blue]1[/blue] [gold]Pure Hell of Bullets[/gold] to your [gold]Deck[/gold].` |
| `.eventDescription` | `Add [blue]1[/blue] [gold]Pure Hell of Bullets[/gold] to your [gold]Deck[/gold].` |
| `.flavor` | `""`（留空） |

### 备注
- **纯粹的弹幕地狱 → Pure Hell of Bullets**: `TOUHOUANCIENTS-PURE_HELL_OF_BULLETS` 卡牌在 `eng/cards.json` 中尚未翻译。译名待确认。待询问

---

## 战栗的冻星

**键名**: `TOUHOUANCIENTS-TREMBLING_FROZEN_STAR`

### 中文原文
```json
"TOUHOUANCIENTS-TREMBLING_FROZEN_STAR.title": "战栗的冻星",
"TOUHOUANCIENTS-TREMBLING_FROZEN_STAR.description": "每打出[blue]{AttackThreshold}[/blue]张攻击牌，生成一个[gold]冰霜[/gold]充能球，并交替将一张带有[gold]虚无[/gold]的[gold]战栗[/gold]/[gold]主宰[/gold]添加到你的[gold]手牌[/gold]。",
"TOUHOUANCIENTS-TREMBLING_FROZEN_STAR.flavor": ""
```

### 英文翻译
| 字段 | 翻译 |
|------|------|
| `.title` | `Trembling Frozen Star` |
| `.description` | `Every [blue]{AttackThreshold}[/blue] Attacks played, evoke a [gold]Frost[/gold] Orb, and alternately add a [gold]Tremble[/gold] / [gold]Dominate[/gold] with [gold]Ethereal[/gold] to your [gold]Hand[/gold].` |
| `.flavor` | `""`（留空） |

---

## 迷幻的投影

**键名**: `TOUHOUANCIENTS-ILLUSORY_PROJECTION`

### 中文原文
```json
"TOUHOUANCIENTS-ILLUSORY_PROJECTION.title": "迷幻的投影",
"TOUHOUANCIENTS-ILLUSORY_PROJECTION.description": "在每场战斗开始时，获得[red]混乱[/red]效果。耗能大于等于[blue]{CostThreshold}[/blue]的卡牌会多打出一次。",
"TOUHOUANCIENTS-ILLUSORY_PROJECTION.flavor": ""
```

### 英文翻译
| 字段 | 翻译 |
|------|------|
| `.title` | `Illusory Projection` |
| `.description` | `Start each combat [red]Confused[/red]. Cards costing [blue]{CostThreshold}[/blue] or more are played an extra time.` |
| `.flavor` | `""`（留空） |

---

## 溢出的暇秽

**键名**: `TOUHOUANCIENTS-OVERFLOWING_DEFILEMENT`

### 中文原文
```json
"TOUHOUANCIENTS-OVERFLOWING_DEFILEMENT.title": "溢出的暇秽",
"TOUHOUANCIENTS-OVERFLOWING_DEFILEMENT.description": "在每个回合开始时，获得{Energy:energyIcons()}，额外抽[blue]{Cards}[/blue]张牌。在你的回合结束时，每有一张非状态[gold]手牌[/gold]，就向抽牌堆加入一张[gold]碎屑[/gold]，每有一点能量，就向抽牌堆加入一张[gold]虚空[/gold]。",
"TOUHOUANCIENTS-OVERFLOWING_DEFILEMENT.flavor": ""
```

### 英文翻译
| 字段 | 翻译 |
|------|------|
| `.title` | `Overflowing Defilement` |
| `.description` | `At the start of each turn, gain {Energy:energyIcons()} and draw [blue]{Cards}[/blue] additional cards. At the end of your turn, for each non-Status card in your [gold]Hand[/gold], add a [gold]Debris[/gold] to your [gold]Draw Pile[/gold]; for each Energy, add a [gold]Void[/gold] to your [gold]Draw Pile[/gold].` |
| `.flavor` | `""`（留空） |

---

## 原初的神灵

**键名**: `TOUHOUANCIENTS-PRIMAL_SPIRIT`

### 中文原文
```json
"TOUHOUANCIENTS-PRIMAL_SPIRIT.title": "原初的神灵",
"TOUHOUANCIENTS-PRIMAL_SPIRIT.description": "在每场战斗开始时，获得[blue]{IntangibleAmount}[/blue]层[gold]无实体[/gold]。在每回合开始时，获得等同于当前回合数的{energyPrefix:energyIcons(1)}。\n[red]第[blue]{TriggerTurn}[/blue]回合开始时，获得孤注一掷。[/red]",
"TOUHOUANCIENTS-PRIMAL_SPIRIT.eventDescription": "在每场战斗开始时，获得[blue]{IntangibleAmount}[/blue]层[gold]无实体[/gold]。在每回合开始时，获得等同于当前回合数的{energyPrefix:energyIcons(1)}。[red]第[blue]{TriggerTurn}[/blue]回合开始时，获得孤注一掷。[/red]",
"TOUHOUANCIENTS-PRIMAL_SPIRIT.flavor": ""
```

### 英文翻译
| 字段 | 翻译 |
|------|------|
| `.title` | `Primal Spirit` |
| `.description` | `At the start of each combat, gain [blue]{IntangibleAmount}[/blue] [gold]Intangible[/gold]. At the start of each turn, gain {energyPrefix:energyIcons(1)} equal to the current turn number.\n[red]At the start of turn [blue]{TriggerTurn}[/blue], gain The Gambit.[/red]` |
| `.eventDescription` | `At the start of each combat, gain [blue]{IntangibleAmount}[/blue] [gold]Intangible[/gold]. At the start of each turn, gain {energyPrefix:energyIcons(1)} equal to the current turn number.[red]At the start of turn [blue]{TriggerTurn}[/blue], gain The Gambit.[/red]` |
| `.flavor` | `""`（留空） |

### 备注
- **孤注一掷 → The Gambit**: `THE_GAMBIT_POWER` 的英文名为 `The Gambit`。

---

## 无底之胃

**键名**: `TOUHOUANCIENTS-BOTTOMLESS_STOMACH`

### 中文原文
```json
"TOUHOUANCIENTS-BOTTOMLESS_STOMACH.title": "无底之胃",
"TOUHOUANCIENTS-BOTTOMLESS_STOMACH.description": "吞噬你初始遗物以外的全部遗物，每个为你提供[blue]{MaxHp}[/blue][gold]最大生命[/gold]，每[blue]{StrengthTrigger}[/blue]个提供[blue]{Strength}[/blue][gold]力量[/gold]、[blue]{Dexterity}[/blue][gold]敏捷[/gold]，每[blue]{EnergyTrigger}[/blue]个提供{Energy:energyIcons()}，每[blue]{DrawTrigger}[/blue]个提供每回合额外抽[blue]{CardsPerTurn}[/blue]张牌。",
"TOUHOUANCIENTS-BOTTOMLESS_STOMACH.flavor": ""
```

### 英文翻译
| 字段 | 翻译 |
|------|------|
| `.title` | `Bottomless Stomach` |
| `.description` | `Devour all relics other than your Starter Relic. Each grants [blue]{MaxHp}[/blue] [gold]Max HP[/gold]. Every [blue]{StrengthTrigger}[/blue] relics grant [blue]{Strength}[/blue] [gold]Strength[/gold] and [blue]{Dexterity}[/blue] [gold]Dexterity[/gold]. Every [blue]{EnergyTrigger}[/blue] relics grant {Energy:energyIcons()}. Every [blue]{DrawTrigger}[/blue] relics grant [blue]{CardsPerTurn}[/blue] additional draw each turn.` |
| `.flavor` | `""`（留空） |

### 备注
- **初始遗物 → Starter Relic**: 标准STS2术语。

---

## 暴食之齿

**键名**: `TOUHOUANCIENTS-GLUTTONOUS_FANG`

### 中文原文
```json
"TOUHOUANCIENTS-GLUTTONOUS_FANG.title": "暴食之齿",
"TOUHOUANCIENTS-GLUTTONOUS_FANG.description": "拾起时，将[blue]1[/blue]张[gold]狂飨[/gold]加入你的[gold]牌组[/gold]。",
"TOUHOUANCIENTS-GLUTTONOUS_FANG.eventDescription": "将[blue]1[/blue]张[gold]狂飨[/gold]加入你的[gold]牌组[/gold]。",
"TOUHOUANCIENTS-GLUTTONOUS_FANG.flavor": ""
```

### 英文翻译
| 字段 | 翻译 |
|------|------|
| `.title` | `Gluttonous Jaws` |
| `.description` | `Upon pickup, add [blue]1[/blue] [gold]The Feast[/gold] to your [gold]Deck[/gold].` |
| `.eventDescription` | `Add [blue]1[/blue] [gold]The Feast[/gold] to your [gold]Deck[/gold].` |
| `.flavor` | `""`（留空） |

---

## 舐血之舌

**键名**: `TOUHOUANCIENTS-BLOODLICKING_TONGUE`

### 中文原文
```json
"TOUHOUANCIENTS-BLOODLICKING_TONGUE.title": "舐血之舌",
"TOUHOUANCIENTS-BLOODLICKING_TONGUE.description": "你每失去[blue]{Threshold}[/blue]生命，就获得[blue]{MaxHp}[/blue][gold]最大生命[/gold]与[blue]{Strength}[/blue][gold]力量[/gold]。",
"TOUHOUANCIENTS-BLOODLICKING_TONGUE.flavor": ""
```

### 英文翻译
| 字段 | 翻译 |
|------|------|
| `.title` | `Bloodlicking Tongue` |
| `.description` | `Whenever you lose [blue]{Threshold}[/blue] HP, gain [blue]{MaxHp}[/blue] [gold]Max HP[/gold] and [blue]{Strength}[/blue] [gold]Strength[/gold].` |
| `.flavor` | `""`（留空） |

---

## 吞天之勺

**键名**: `TOUHOUANCIENTS-SKY_SWALLOWING_SPOON`

### 中文原文
```json
"TOUHOUANCIENTS-SKY_SWALLOWING_SPOON.title": "吞天之勺",
"TOUHOUANCIENTS-SKY_SWALLOWING_SPOON.description": "每当你将一张卡牌加入牌组时，其费用与[gold]辉星[/gold]消耗降至0并获得重放1，下一场战斗结束后，吞噬之并获得[blue]{MaxHp}[/blue][gold]最大生命[/gold]，若为[red]诅咒[/red]则效果翻倍。",
"TOUHOUANCIENTS-SKY_SWALLOWING_SPOON.flavor": ""
```

### 英文翻译
| 字段 | 翻译 |
|------|------|
| `.title` | `Sky-Swallowing Spoon` |
| `.description` | `Whenever you add a card to your [gold]Deck[/gold], set its cost and [gold]Stars[/gold] cost to [blue]0[/blue] and give it [gold]Replay[/gold] 1. After the next combat ends, devour it and gain [blue]{MaxHp}[/blue] [gold]Max HP[/gold]. If it's a [red]Curse[/red], the effect is doubled.` |
| `.flavor` | `""`（留空） |

---

## 刚欲之证

**键名**: `TOUHOUANCIENTS-RIGID_DESIRE_PROOF`

### 中文原文
```json
"TOUHOUANCIENTS-RIGID_DESIRE_PROOF.title": "刚欲之证",
"TOUHOUANCIENTS-RIGID_DESIRE_PROOF.description": "在每个回合开始时获得{Energy:energyIcons()}。你不能连续打出[blue]{TypeLimit}[/blue]张同类型牌。",
"TOUHOUANCIENTS-RIGID_DESIRE_PROOF.flavor": ""
```

### 英文翻译
| 字段 | 翻译 |
|------|------|
| `.title` | `Gouyoku Proof` |
| `.description` | `Gain {Energy:energyIcons()} at the start of each turn.  You cannot play [blue]{TypeLimit}[/blue] cards of the same type in a row.` |
| `.flavor` | `""`（留空） |

---

## 依神姐妹系列遗物（Yorigami Relics）

> 翻译日期：2026-07-14

### 凭依之灵
**键名**: `TOUHOUANCIENTS-POSSESSION_SPIRIT`

| 字段 | 翻译 |
|------|------|
| `.title` | `Possession Spirit` |
| `.description` | `Upon pickup, add [blue]1[/blue] [gold]Richest Form[/gold] and [gold]Poorest Form[/gold] to your [gold]Deck[/gold].` |
| `.eventDescription` | `Add [blue]1[/blue] [gold]Richest Form[/gold] and [gold]Poorest Form[/gold] to your [gold]Deck[/gold].` |
| `.flavor` | `Tonight Stars an Easygoing Egoist` |

### 百万英镑
**键名**: `TOUHOUANCIENTS-MILLION_POUNDS`

| 字段 | 翻译 |
|------|------|
| `.title` | `Million Pounds` |
| `.description` | `At the start of each combat, gain [gold]Celebrity[/gold], and add a [gold]Plague Check[/gold] into your [gold]Hand[/gold].` |
| `.flavor` | `Oh, mate. That'll cost ya.` |

### 纯金手镯
**键名**: `TOUHOUANCIENTS-PURE_GOLD_BRACELET`

| 字段 | 翻译 |
|------|------|
| `.title` | `Pure Gold Bracelet` |
| `.description` | `At the start of each turn, draw [blue]{Cards}[/blue] additional cards, then [gold]Discard[/gold] any non-X-cost cards drawn this way that cost less than [blue]{Threshold}[/blue].` |
| `.flavor` | `Money is meant to be passed from one hand to the next. Who do you think you are, trying to save it up?` |

### 香奈儿手包
**键名**: `TOUHOUANCIENTS-CHANEL_HANDBAG`

| 字段 | 翻译 |
|------|------|
| `.title` | `Chanel Handbag` |
| `.description` | `[gold]Enchant[/gold] all cards for sale in shops with [purple]Glam[/purple].` |
| `.flavor` | `Come on, give me your gold.` |

### 朱莉安娜羽扇
**键名**: `TOUHOUANCIENTS-JYOON_FAN`

| 字段 | 翻译 |
|------|------|
| `.title` | `Juliana Fan` |
| `.description` | `At the start of non-Elite combats, gain [blue]{Gold}[/blue] [gold]Gold[/gold], [blue]{Strength} Strength[/blue], [blue]{Dexterity} Dexterity[/blue], and [blue]{Focus} Focus[/blue]. This relic expires after [blue]{Charges}[/blue] non-Elite combats. Gain [blue]{Charges}[/blue] additional charges after each Elite kill.` |
| `.flavor` | `Bad day.Bad day.Bad day!` |

### 黑猫玩偶
**键名**: `TOUHOUANCIENTS-BLACK_CAT_DOLL`

| 字段 | 翻译 |
|------|------|
| `.title` | `Black Cat Doll` |
| `.description` | `At the start of each turn, gain {Energy:energyIcons()}. At the start of each turn, [blue]{Cards}[/blue] random {Cards:plural:card|cards} in your [gold]Hand[/gold] {Cards:plural:is|are} [gold]Afflicted with[/gold] [purple]Collateral[/purple] [blue]{CollateralNum}[/blue].` |
| `.flavor` | `If you keep resting on your laurels, you'll be penniless in no time...` |

### 石油期货
**键名**: `TOUHOUANCIENTS-OIL_FUTURES`

| 字段 | 翻译 |
|------|------|
| `.title` | `Oil Futures` |
| `.description` | `At the start of each turn, gain {Energy:energyIcons()}. Every [blue]{Turns}[/blue] turns, choose [blue]1[/blue] of [blue]{Cards}[/blue] random [red]Curses[/red] to add to your [gold]Hand[/gold].` |
| `.flavor` | `With these resources in hand, I'll become a millionaire god in no time.` |
| `.selectionScreenPrompt` | `Choose a [red]Curse[/red] to add to your Hand` |

### 烟熏的团扇
**键名**: `TOUHOUANCIENTS-SMOKED_FAN`

| 字段 | 翻译 |
|------|------|
| `.title` | `Smoked Fan` |
| `.description` | `ALL Elite enemies have [blue]1[/blue] HP. Whenever you defeat an Elite, add a [red]Guilty[/red] to your [gold]Deck[/gold].` |
| `.flavor` | `The poverty god's blessing.` |

### 烤味噌
**键名**: `TOUHOUANCIENTS-GRILLED_MISO`

| 字段 | 翻译 |
|------|------|
| `.title` | `Grilled Miso` |
| `.description` | `Upon pickup, [gold]Upgrade[/gold] [blue]{Cards}[/blue] cards. [green]Upgraded[/green] cards will no longer appear in combat rewards or shops.` |
| `.eventDescription` | `[gold]Upgrade[/gold] [blue]{Cards}[/blue] cards. [green]Upgraded[/green] cards will no longer appear in combat rewards or shops.` |
| `.flavor` | `Oh~ real grilled miso... now that's the good stuff~` |

---

## 已有遗物更新（2026-07-14）

### 冈格尼尔（描述重写）
- 新描述: `Upon pickup, add a [gold]Spear "Gungnir"[/gold] to your [gold]Deck[/gold]. Whenever you gain [gold]Block[/gold], ALL enemies gain that much [gold]Block[/gold].`
- 移除了 eventDescription
- 新风味: `Gathers aura into a spear-like projectile and hurls it. With immense piercing power, it tears through most danmaku and impales the enemy in a single strike.`

### 天壤梦弓（描述修改）
- 旧: 对最高HP敌人造成 200% 伤害 + 2 层虚弱 → 新: 对最高HP敌人额外造成 2 次伤害 + `{Weak}` 层虚弱

### 炼狱之烬（描述修改）
- 添加了 add Ethereal 效果，修复 typo "Ethernal"→"Ethereal"

### 新增风味文本
- **无底之胃**: `Whether physical or spiritual, organic or inorganic — anything and everything goes straight down her gullet.`
- **暴食之齿**: `Refuses nothing — except golden apples.`
- **舐血之舌**: `Not enough, not enough, not enough! I need more...`
- **剜天之勺**: `Just one scoop.`
- **刚欲之证**: `Might makes right. Survival of the fittest is the law of beasts.`
- **贪婪之瞳**: `A greed like no other is quite filling, you know.`
- **诅咒之血**: `The fear, joy, hatred, and lament of life — all of it is what oil, the blood of the earth, truly is.`
- **炼狱之烬**: `"(Yawn—) Says they're gonna conquer the world, yet here they are, lazing around just like me." — Chiyari Tenkajin`
- **无疚之面**: `Most members of the Gouyoku Alliance are a bunch of self-serving rogues.`

### 备注
- **刚欲同盟 → Gouyoku 东方原作专有名词**

---

## 贪婪之瞳

**键名**: `TOUHOUANCIENTS-GREEDY_EYE`

### 中文原文
```json
"TOUHOUANCIENTS-GREEDY_EYE.title": "贪婪之瞳",
"TOUHOUANCIENTS-GREEDY_EYE.description": "拾起时，将[blue]{Cards}[/blue]张带有[gold]附魔[/gold]：[purple]贪欲[/purple]的[gold]未掘宝石[/gold]加入你的[gold]牌组[/gold]。",
"TOUHOUANCIENTS-GREEDY_EYE.eventDescription": "将[blue]{Cards}[/blue]张带有[gold]附魔[/gold]：[purple]贪欲[/purple]的[gold]未掘宝石[/gold]加入你的[gold]牌组[/gold]。",
"TOUHOUANCIENTS-GREEDY_EYE.flavor": ""
```

### 英文翻译
| 字段 | 翻译 |
|------|------|
| `.title` | `Greedy Eye` |
| `.description` | `Upon pickup, add [blue]{Cards}[/blue] [gold]Hidden Gem[/gold] [gold]enchanted[/gold] with [purple]Obsession[/purple] to your [gold]Deck[/gold].` |
| `.eventDescription` | `Add [blue]{Cards}[/blue] [gold]Hidden Gem[/gold] [gold]enchanted[/gold] with [purple]Obsession[/purple] to your [gold]Deck[/gold].` |
| `.flavor` | `""`（留空） |

---

## 诅咒之血

**键名**: `TOUHOUANCIENTS-CURSED_BLOOD`

### 中文原文
```json
"TOUHOUANCIENTS-CURSED_BLOOD.title": "诅咒之血",
"TOUHOUANCIENTS-CURSED_BLOOD.description": "拾起时，将一张[gold]腐朽[/gold]加入你的[gold]牌组[/gold]。在你的每个回合开始时，炼制[blue]{PotionCount}[/blue]瓶药水并喝下。",
"TOUHOUANCIENTS-CURSED_BLOOD.eventDescription": "将一张[gold]腐朽[/gold]加入你的[gold]牌组[/gold]。在你的每个回合开始时，炼制[blue]{PotionCount}[/blue]瓶药水并喝下。",
"TOUHOUANCIENTS-CURSED_BLOOD.flavor": ""
```

### 英文翻译
| 字段 | 翻译 |
|------|------|
| `.title` | `Cursed Blood` |
| `.description` | `Upon pickup, add a [gold]Decay[/gold] to your [gold]Deck[/gold]. At the start of each of your turns, brew [blue]{PotionCount}[/blue] potions and drink them.` |
| `.eventDescription` | `Add a [gold]Decay[/gold] to your [gold]Deck[/gold]. At the start of each of your turns, brew [blue]{PotionCount}[/blue] potions and drink them.` |
| `.flavor` | `""`（留空） |

---

## 炼狱之烬

**键名**: `TOUHOUANCIENTS-PURGATORY_EMBERS`

### 中文原文
```json
"TOUHOUANCIENTS-PURGATORY_EMBERS.title": "炼狱之烬",
"TOUHOUANCIENTS-PURGATORY_EMBERS.description": "在你的回合开始时，从[gold]消耗堆[/gold]中选择任意张牌放入[gold]手牌[/gold]，并向[gold]抽牌堆[/gold]中加入等量张[gold]灼伤[/gold]。",
"TOUHOUANCIENTS-PURGATORY_EMBERS.flavor": ""
```

### 英文翻译
| 字段 | 翻译 |
|------|------|
| `.title` | `Purgatory Embers` |
| `.description` | `At the start of your turn, choose any number of cards from your [gold]Exhaust Pile[/gold] to put into your [gold]Hand[/gold]. Add that many [gold]Burn[/gold] to your [gold]Draw Pile[/gold].` |
| `.flavor` | `""`（留空） |

---

## 无疚之面

**键名**: `TOUHOUANCIENTS-GUILTLESS_FACE`

### 中文原文
```json
"TOUHOUANCIENTS-GUILTLESS_FACE.title": "无疚之面",
"TOUHOUANCIENTS-GUILTLESS_FACE.description": "拾起时，选择你[gold]牌组[/gold]中的一张牌，将你[gold]牌组[/gold]中所有同类型牌变化为其。",
"TOUHOUANCIENTS-GUILTLESS_FACE.eventDescription": "选择你[gold]牌组[/gold]中的一张牌，将你[gold]牌组[/gold]中所有同类型牌变化为其。",
"TOUHOUANCIENTS-GUILTLESS_FACE.selectionScreenPrompt": "选择一张牌，将你[gold]牌组[/gold]中所有同类型牌变化为其。",
"TOUHOUANCIENTS-GUILTLESS_FACE.flavor": ""
```

### 英文翻译
| 字段 | 翻译 |
|------|------|
| `.title` | `Guiltless Face` |
| `.description` | `Upon pickup, choose a card in your [gold]Deck[/gold]. Transform ALL cards of the same type in your [gold]Deck[/gold] into it.` |
| `.eventDescription` | `Choose a card in your [gold]Deck[/gold]. Transform ALL cards of the same type in your [gold]Deck[/gold] into it.` |
| `.selectionScreenPrompt` | `Choose a card to Transform all cards of the same type in your Deck into it.` |
| `.flavor` | `""`（留空） |

---

## 陌路之心

**键名**: `TOUHOUANCIENTS-ESTRANGED_HEART`

### 中文原文
```json
"TOUHOUANCIENTS-ESTRANGED_HEART.title": "陌路之心",
"TOUHOUANCIENTS-ESTRANGED_HEART.description": "抽牌阶段结束后，选择任意张[gold]抽牌堆[/gold]的牌加入[gold]手牌[/gold]。累计使用此方式获得[blue]{Threshold}[/blue]张牌后，此遗物在本场战斗结束后失效。",
"TOUHOUANCIENTS-ESTRANGED_HEART.selectionScreenPrompt": "选择任意张牌加入手牌",
"TOUHOUANCIENTS-ESTRANGED_HEART.flavor": ""
```

### 英文翻译
| 字段 | 翻译 |
|------|------|
| `.title` | `Estranged Heart` |
| `.description` | `After the Draw Phase, choose any number of cards from your [gold]Draw Pile[/gold] to add to your [gold]Hand[/gold]. After accumulating [blue]{Threshold}[/blue] cards obtained this way, this relic expires at the end of this combat.` |
| `.selectionScreenPrompt` | `Choose any number of cards to add to your Hand` |
| `.flavor` | `""`（留空） |

---

## 亘古不变的数字

**键名**: `TOUHOUANCIENTS-DONGNICHANGSHU`

### 中文原文
```json
"TOUHOUANCIENTS-DONGNICHANGSHU.title": "亘古不变的数字",
"TOUHOUANCIENTS-DONGNICHANGSHU.description": "每回合你的[gold]格挡[/gold]首次大于[blue]{BlockLimit}[/blue]时，将[gold]格挡[/gold]降低至[blue]{BlockLimit}[/blue]，获得{Energy:energyIcons()}并抽[blue]{Cards}[/blue]张牌。",
"TOUHOUANCIENTS-DONGNICHANGSHU.flavor": ""
```

### 英文翻译
| 字段 | 翻译 |
|------|------|
| `.title` | `The Permanence Number` |
| `.description` | `The first time your [gold]Block[/gold] exceeds [blue]{BlockLimit}[/blue] each turn, reduce your [gold]Block[/gold] to [blue]{BlockLimit}[/blue], gain {Energy:energyIcons()}, and draw [blue]{Cards}[/blue] cards.` |
| `.flavor` | `""`（留空） |

### Neta / 文化梗说明
- 原遗物「激寒大地的重冰」改版为「亘古不变的数字」：每回合格挡首次超过 15 时，将格挡压制回 15，并将溢出转化为 1 能量与抽 2 张牌
- 英文名 `The Permanence Number` 呼应「亘古不变」之意

---

## 封魔针

**键名**: `TOUHOUANCIENTS-SEALING_NEEDLE`

### 中文原文
```json
"TOUHOUANCIENTS-SEALING_NEEDLE.title": "封魔针",
"TOUHOUANCIENTS-SEALING_NEEDLE.description": "使用攻击牌后额外给予目标[blue]1[/blue]层[gold]虚弱[/gold]。攻击牌对处于[gold]虚弱[/gold]状态的敌人额外造成[blue]等同于其当前虚弱层数[/blue]的伤害。",
"TOUHOUANCIENTS-SEALING_NEEDLE.flavor": "据说还能用于活络经血。"
```

### 英文翻译
| 字段 | 翻译 |
|------|------|
| `.title` | `Sealing Needle` |
| `.description` | `Attacks deal [blue]additional[/blue] damage to [gold]Weak[/gold] enemies equal to their [gold]Weak[/gold] stacks, and apply [blue]1[/blue] [gold]Weak[/gold] to the target.` |
| `.flavor` | `It's said to also be good for promoting blood circulation.` |

### Neta / 文化梗说明
- 描述采用原版 STS2 的标准措辞模式：`Attacks deal [blue]additional[/blue] damage` → `攻击牌额外造成[blue]XX[/blue]的伤害`
- 英文 description 使用了 `Attacks deal additional damage to [gold]Weak[/gold] enemies` 句式，遵循原版遗物中同类效果的描述范式
- `ModifyDamageAdditive` 运行时返回目标当前的虚弱层数作为额外伤害值

---

## 侦探小说集

**键名**: `TOUHOUANCIENTS-DETECTIVE_STORY`

### 中文原文
```json
"TOUHOUANCIENTS-DETECTIVE_STORY.title": "侦探小说集",
"TOUHOUANCIENTS-DETECTIVE_STORY.description": "你的攻击牌对意图不是攻击的敌人额外造成[blue]{Damage}[/blue]点伤害。回合结束时，场上每有一个意图是攻击的敌人，额外保留[blue]{RetainCard}[/blue]张牌。",
"TOUHOUANCIENTS-DETECTIVE_STORY.flavor": ""
```

### 英文翻译
| 字段 | 翻译 |
|------|------|
| `.title` | `Detective Story Collection` |
| `.description` | `Attacks deal [blue]{Damage}[/blue] additional damage to enemies who do not intend to [gold]Attack[/gold]. At the end of your turn, [gold]Retain[/gold] [blue]{RetainCard}[/blue] additional card for each enemy who intends to [gold]Attack[/gold].` |

### 设计说明
- 标题 `Detective Story Collection` 直接对应「侦探小说集」
- 描述使用 `do not intend to Attack` / `intends to Attack` 区分敌人意图，参考原版 Go for the Eyes 的描述风格
- 数值 `{Damage}` 和 `{RetainCard}` 使用动态变量，方便以后平衡调整

---

## 绯红晶石

**键名**: `TOUHOUANCIENTS-CRIMSON_CRYSTAL`

### 中文原文
```json
"TOUHOUANCIENTS-CRIMSON_CRYSTAL.title": "绯红晶石",
"TOUHOUANCIENTS-CRIMSON_CRYSTAL.description": "在每个回合开始时，如果你的生命值不低于[blue]{HpThreshold}%[/blue]，获得{Energy:energyIcons()}。",
"TOUHOUANCIENTS-CRIMSON_CRYSTAL.flavor": "蕾米莉亚的藏品之一，拥有比世界上任何红宝石都鲜艳的血色，不过到目前为止，还没有哪个怪盗盯上过。"
```

### 英文翻译
| 字段 | 翻译 |
|------|------|
| `.title` | `Crimson Crystal` |
| `.description` | `At the start of each turn, if your HP is at least [blue]{HpThreshold}%[/blue], gain {Energy:energyIcons()}.` |
| `.flavor` | `One of Remilia's treasures, with a blood-red color more vivid than any ruby in the world — though no phantom thief has ever set their sights on it.` |

### 变更记录
- **flavor 原文修正**：`"还没有哪个盯上过"` → `"还没有哪个怪盗盯上过"`，英文同步更新 `no one` → `no phantom thief`

---

## 石油期货

**键名**: `TOUHOUANCIENTS-SHION_A`

### 中文原文
```json
"TOUHOUANCIENTS-SHION_A.title": "石油期货",
"TOUHOUANCIENTS-SHION_A.description": "在每回合开始时获得{energyPrefix:energyIcons(1)}。每[blue]4[/blue]个回合，从3张[red]诅咒牌[/red]中选择一张加入抽牌堆。",
"TOUHOUANCIENTS-SHION_A.flavor": ""
```

### 英文翻译
| 字段 | 翻译 |
|------|------|
| `.title` | `Oil Futures` |
| `.description` | `Gain {energyPrefix:energyIcons(1)} at the start of each turn. Every [blue]4[/blue] turns, choose 1 of [blue]3[/blue] [red]Curses[/red] to add to your [gold]Draw Pile[/gold].` |
| `.flavor` | `""`（留空） |

### 备注
- 英文翻译已完成，待同步写入 eng/jpn 文件

---

## 黑猫玩偶

**键名**: `TOUHOUANCIENTS-SHION_B`

### 中文原文
```json
"TOUHOUANCIENTS-SHION_B.title": "黑猫玩偶",
"TOUHOUANCIENTS-SHION_B.description": "在每回合开始时获得{energyPrefix:energyIcons(1)}。战斗开始时，随机[blue]8[/blue]张卡牌被侵蚀为[purple]抵押物[/purple]。",
"TOUHOUANCIENTS-SHION_B.flavor": "",
"TOUHOUANCIENTS-SHION_B.test1": "抵押物",
"TOUHOUANCIENTS-SHION_B.test2": "获得[gold]保留[/gold]与[gold]无法被打出[/gold]。保留[blue]2[/blue]回合后移除此效果。"
```

### 英文翻译
| 字段 | 翻译 |
|------|------|
| `.title` | `Black Cat Doll` |
| `.description` | `Gain {energyPrefix:energyIcons(1)} at the start of each turn. At the start of combat, [blue]8[/blue] random cards are corrupted into [purple]Collateral[/purple].` |
| `.flavor` | `""`（留空） |
| `.test1` | `Collateral` |
| `.test2` | `Gain [gold]Retain[/gold] and [gold]Unplayable[/gold]. Remove this effect after [blue]2[/blue] turns of being retained.` |

### 备注
- **抵押物 → Collateral**: 自定义关键字，抵押物的英文译名
- 英文翻译已完成，待同步写入 eng/jpn 文件
- `test1`/`test2` 字段为 Power 名称与描述键，用于悬浮提示

---

## 至尊金箍

**键名**: `TOUHOUANCIENTS-SUPREME_HEAVEN_SEAL`

### 中文原文
```json
"TOUHOUANCIENTS-SUPREME_HEAVEN_SEAL.title": "至尊金箍",
"TOUHOUANCIENTS-SUPREME_HEAVEN_SEAL.description": "拾起时，选择一张升级后的[gold]先古之民卡牌[/gold]加入牌组。不再掉落[gold]卡牌奖励[/gold]。",
"TOUHOUANCIENTS-SUPREME_HEAVEN_SEAL.eventDescription": "选择一张升级后的[gold]先古之民卡牌[/gold]加入牌组。不再掉落[gold]卡牌奖励[/gold]。",
"TOUHOUANCIENTS-SUPREME_HEAVEN_SEAL.flavor": "",
"TOUHOUANCIENTS-SUPREME_HEAVEN_SEAL.selectionScreenPrompt": "选择一张升级后的[gold]先古之民卡牌[/gold]加入牌组"
```

### 英文翻译
| 字段 | 翻译 |
|------|------|
| `.title` | `Supreme Golden Circlet` |
| `.description` | `Upon pickup, choose an [green]Upgraded[/green] Ancient card and add it to your [gold]Deck[/gold]. [gold]Card Rewards[/gold] no longer drop.` |
| `.eventDescription` | `Choose an [green]Upgraded[/green] Ancient card and add it to your [gold]Deck[/gold]. [gold]Card Rewards[/gold] no longer drop.` |
| `.flavor` | `""`（留空） |
| `.selectionScreenPrompt` | `Choose an [green]Upgraded[/green] Ancient card to add to your [gold]Deck[/gold]` |

---

## 破财消灾

**键名**: `TOUHOUANCIENTS-LOSE_MONEY`

### 中文原文
```json
"TOUHOUANCIENTS-LOSE_MONEY.title": "破财消灾",
"TOUHOUANCIENTS-LOSE_MONEY.description": "每当你打出[blue]{CardsNeeded}[/blue]张牌，消耗[blue]{GoldCost}[/blue][gold]金币[/gold]获得{Energy:energyIcons()}。",
"TOUHOUANCIENTS-LOSE_MONEY.flavor": "紫苑女苑遗物测试1."
```

### 英文翻译
| 字段 | 翻译 |
|------|------|
| `.title` | `Gold for Luck` |
| `.description` | `Whenever you play [blue]{CardsNeeded}[/blue] cards, spend [blue]{GoldCost}[/blue] [gold]Gold[/gold] to gain {Energy:energyIcons()}.` |
| `.flavor` | `Shion & jyoon relic test 1.` |

---

## 可疑信物

**键名**: `TOUHOUANCIENTS-SUSPICIOUS_TOKEN`

### 中文原文（已更新）
```json
"TOUHOUANCIENTS-SUSPICIOUS_TOKEN.title": "可疑信物",
"TOUHOUANCIENTS-SUSPICIOUS_TOKEN.description": "在每个商店，你可以免费刷新一次[gold]商人[/gold]出售的物品，刷新后打折[blue]{Discount}%[/blue]！",
"TOUHOUANCIENTS-SUSPICIOUS_TOKEN.flavor": "把这个交给商人就能换取特别服务——当你觉得被因幡帝骗了时，实际没有被骗，这算不算一种被骗呢？"
```

### 英文翻译（已更新）
| 字段 | 翻译 |
|------|------|
| `.title` | `Suspicious Token` |
| `.description` | `At each shop, you may refresh the [gold]Merchant's[/gold] wares once for free. Afterwards, all items are [blue]{Discount}% off[/blue]!` |
| `.flavor` | `Hand this to the merchant for a special service—when you think Tewi Inaba has tricked you, but actually hasn't, does that still count as being tricked?` |

### Neta / 文化梗说明
- **因幡帝（Tewi Inaba）** — 以狡诈、捉弄人著称的妖怪兔，这个"信物"是否真的能换取服务，或者只是她的又一个恶作剧？
- **"可疑"** — 文本玩了一个哲学悖论：如果你觉得被骗了但实际上没被骗，这算不算被骗？

---

## 发光竹子

**键名**: `TOUHOUANCIENTS-GLOWING_BAMBOO`

### 中文原文
```json
"TOUHOUANCIENTS-GLOWING_BAMBOO.title": "发光竹子",
"TOUHOUANCIENTS-GLOWING_BAMBOO.description": "每场战斗你打出的首张未被升级的牌将在战斗结束后被升级。",
"TOUHOUANCIENTS-GLOWING_BAMBOO.flavor": "自然现象？……还是月球科技？嘘！这可是商业机密。"
```

### 英文翻译
| 字段 | 翻译 |
|------|------|
| `.title` | `Glowing Bamboo` |
| `.description` | `The first unupgraded card you play each combat will be upgraded after the combat ends.` |
| `.flavor` | `A natural phenomenon... or lunar technology? Shh! That's a trade secret.` |

### Neta / 文化梗说明
- **月球科技** — 捏他永夜抄的因幡竹（月兔/月球科技）背景，暗示发光竹子可能是月之都的技术产物
- **商业机密** — 俏皮地拒绝透露竹子发光的真正原因

---

## 微缩银河

**键名**: `TOUHOUANCIENTS-BOTTLED_GALAXY`

### 中文原文
```json
"TOUHOUANCIENTS-BOTTLED_GALAXY.title": "微缩银河",
"TOUHOUANCIENTS-BOTTLED_GALAXY.description": "拾起时，从你的[gold]牌组[/gold]中选择[blue]{Cards}[/blue]张牌移除。在每场战斗的前三回合，每回合开始时选择其中一张加入手牌。{CardTitles.StringValue:cond:\n\n微缩：\n{}|}",
"TOUHOUANCIENTS-BOTTLED_GALAXY.eventDescription": "从你的[gold]牌组[/gold]中选择[blue]{Cards}[/blue]张牌移除。在每场战斗的前三回合，每回合开始时选择其中一张加入手牌。{CardTitles.StringValue:cond:\n\n微缩：\n{}|}",
"TOUHOUANCIENTS-BOTTLED_GALAXY.flavor": "星之沙是如此绚丽多彩。"
```

### 英文翻译
| 字段 | 翻译 |
|------|------|
| `.title` | `Miniature Milky Way` |
| `.description` | `Upon pickup, remove [blue]{Cards}[/blue] cards from your [gold]Deck[/gold]. For the first 3 turns of each combat, at the start of your turn, choose one to add to your [gold]Hand[/gold].{CardTitles.StringValue:cond:\n\nMiniaturized:\n{}|}` |
| `.eventDescription` | `Remove [blue]{Cards}[/blue] cards from your [gold]Deck[/gold]. For the first 3 turns of each combat, at the start of your turn, choose one to add to your [gold]Hand[/gold].{CardTitles.StringValue:cond:\n\nMiniaturized:\n{}|}` |
| `.flavor` | `The stardust is so colorful.` |

### 日文翻译
| 字段 | 翻译 |
|------|------|
| `.title` | `Miniature Milky Way` |
| `.description` | `Upon pickup, remove [blue]{Cards}[/blue] cards from your [gold]Deck[/gold]. For the first 3 turns of each combat, at the start of your turn, choose one to add to your [gold]Hand[/gold].{CardTitles.StringValue:cond:\n\nMiniaturized:\n{}|}` |
| `.eventDescription` | `Remove [blue]{Cards}[/blue] cards from your [gold]Deck[/gold]. For the first 3 turns of each combat, at the start of your turn, choose one to add to your [gold]Hand[/gold].{CardTitles.StringValue:cond:\n\nMiniaturized:\n{}|}` |
| `.flavor` | `The stardust is so colorful.` |

### Neta / 文化梗说明
- **效果说明** — 重做前为「抽牌阶段结束后根据手牌类型从抽/弃牌堆补牌」；重做后改为「拾起时移除牌、战斗中前三回合选择一张加入手牌」，参照佩尔之牙的模式
- **星之沙** — 保留原有的 flavor 文本

---

## 天壤梦弓

**键名**: `TOUHOUANCIENTS-DREAM_HEAVEN_BOW`

### 中文原文
```json
"TOUHOUANCIENTS-DREAM_HEAVEN_BOW.title": "天壤梦弓",
"TOUHOUANCIENTS-DREAM_HEAVEN_BOW.description": "在每场战斗开始时，对所有敌人造成[blue]{Damage}[/blue]点伤害，对生命值最高的敌人额外造成[blue]200%[/blue]伤害并给予[blue]2[/blue]层[gold]虚弱[/gold]。",
"TOUHOUANCIENTS-DREAM_HEAVEN_BOW.flavor": "可惜不能附魔"无限"或者"火矢"……"
```

### 英文翻译
| 字段 | 翻译 |
|------|------|
| `.title` | `Dream Heaven Bow` |
| `.description` | `At the start of each combat, deal [blue]{Damage}[/blue] damage to ALL enemies. Deal an additional [blue]200%[/blue] damage to the enemy with the highest HP and apply [blue]2[/blue] [gold]Weak[/gold].` |
| `.flavor` | `Too bad you can't enchant it with "Infinity" or "Flame"…` |

### Neta / 文化梗说明
- **「可惜不能附魔"无限"或者"火矢"」** — 这是 Minecraft 梗。"无限"(Infinity)和"火矢"(Flame)是 Minecraft 中弓的附魔。这里调侃该遗物虽然是一把弓，但没法打上 Minecraft 的附魔。

---


---

## 龙颈之玉（2026-07-19 更新）

**键名**: `TOUHOUANCIENTS-RYUKEI_NO_TAMA`

### 中文原文（更新后）
```json
"TOUHOUANCIENTS-RYUKEI_NO_TAMA.title": "龙颈之玉",
"TOUHOUANCIENTS-RYUKEI_NO_TAMA.description": "在每场战斗开始时，将一张[gold]七星+[/gold]加入你的[gold]手牌[/gold]，其拥有[gold]保留[/gold]。在你的回合结束时，或你每打出[blue]{Card}[/blue]张牌，其在本场战斗中的[gold]辉星[/gold]费用减少[blue]1[/blue]。",
"TOUHOUANCIENTS-RYUKEI_NO_TAMA.flavor": ""
```

### 英文翻译
| 字段 | 翻译 |
|------|------|
| `.title` | `Jewel from the Dragon's Neck` |
| `.description` | `At the start of each combat, add a [gold]Seven Stars+[/gold] to your [gold]Hand[/gold]. It has [gold]Retain[/gold]. At the end of your turn, or every [blue]{Card}[/blue] cards you play, reduce its [gold]Stars[/gold] cost by [blue]1[/blue] this combat.` |
| `.flavor` | `""`（留空） |

---

## 百万英镑（2026-07-19 更新）

**键名**: `TOUHOUANCIENTS-MILLION_POUNDS`

### 中文原文（更新后）
```json
"TOUHOUANCIENTS-MILLION_POUNDS.title": "百万英镑",
"TOUHOUANCIENTS-MILLION_POUNDS.description": "在每场战斗开始时，将一张[gold]疫病支票[/gold]加入你的[gold]手牌[/gold]。",
"TOUHOUANCIENTS-MILLION_POUNDS.flavor": "哦~伙计，这得花不少钱。"
```

### 英文翻译
| 字段 | 翻译 |
|------|------|
| `.title` | `Million Pounds` |
| `.description` | `At the start of each combat, add a [gold]Plague Check[/gold] to your [gold]Hand[/gold].` |
| `.flavor` | `Oh, mate. That'll cost ya.` |

---

## 石油期货（2026-07-19 更新）

**键名**: `TOUHOUANCIENTS-OIL_FUTURES`

### 中文原文（更新后）
```json
"TOUHOUANCIENTS-OIL_FUTURES.flavor": "只要手握这些资源，就能变成富豪神了呢（哪怕是知道那石油的真相……也无所谓吗？）"
```

### 英文翻译
| 字段 | 翻译 |
|------|------|
| `.flavor` | `With these resources in hand, I'll become a millionaire god in no time. (Even knowing the truth about that oil... does it matter?)` |

---

## 石油期货（2026-08-11 更新）

**键名**: `TOUHOUANCIENTS-OIL_FUTURES`

### 中文原文（更新后）
```json
"TOUHOUANCIENTS-OIL_FUTURES.flavor": "灾厄的洪流在这黑色的血液中流淌。"
```

### 英文翻译
| 字段 | 翻译 |
|------|------|
| `.flavor` | `The torrent of Doom flows within this black blood.` |

---

## 天衍苦厄

**键名**: `TOUHOUANCIENTS-CURSE_BREAKER_QI`

### 中文原文
```json
"TOUHOUANCIENTS-CURSE_BREAKER_QI.title": "天衍苦厄",
"TOUHOUANCIENTS-CURSE_BREAKER_QI.description": "拾起时，获得[blue]9[/blue]张随机[red]诅咒[/red]。你可以打出原本不能打出的[red]诅咒牌[/red]。打出[red]诅咒牌[/red]时，获得[blue]1[/blue][gold]力量[/gold]并抽[blue]2[/blue]张牌。",
"TOUHOUANCIENTS-CURSE_BREAKER_QI.eventDescription": "获得[blue]9[/blue]张随机[red]诅咒[/red]。你可以打出原本不能打出的[red]诅咒牌[/red]。打出[red]诅咒牌[/red]时，获得[blue]1[/blue][gold]力量[/gold]并抽[blue]2[/blue]张牌。",
"TOUHOUANCIENTS-CURSE_BREAKER_QI.flavor": "天人的强运就连最凶恶的厄神的厄运都能镇压。"
```

### 英文翻译
| 字段 | 翻译 |
|------|------|
| `.title` | `Heavenly Misfortune Blocker` |
| `.description` | `Upon pickup, gain [blue]9[/blue] random [red]Curses[/red]. You may play [red]Curses[/red] that are normally unplayable. Whenever you play a [red]Curse[/red], gain [blue]1[/blue] [gold]Strength[/gold] and draw [blue]2[/blue] cards.` |
| `.eventDescription` | `Gain [blue]9[/blue] random [red]Curses[/red]. You may play [red]Curses[/red] that are normally unplayable. Whenever you play a [red]Curse[/red], gain [blue]1[/blue] [gold]Strength[/gold] and draw [blue]2[/blue] cards.` |
| `.flavor` | `A celestial's great fortune can suppress even the most vicious god of calamity's misfortune.` |

---

## 冈格尼尔（2026-07-19 更新）

**键名**: `TOUHOUANCIENTS-SPEAR_GUNGNIR`

### 中文原文（更新后）
```json
"TOUHOUANCIENTS-SPEAR_GUNGNIR.title": "冈格尼尔",
"TOUHOUANCIENTS-SPEAR_GUNGNIR.description": "拾起时，将一张[gold]神枪「冈格尼尔」[/gold]加入你的[gold]牌组[/gold]。\n你使用[gold]神枪「冈格尼尔」[/gold]以外的卡牌对敌人造成伤害/获得格挡时，为目标/所有敌人附加等量格挡。",
"TOUHOUANCIENTS-SPEAR_GUNGNIR.eventDescription": "将一张[gold]神枪「冈格尼尔」[/gold]加入你的[gold]牌组[/gold]。你使用[gold]神枪「冈格尼尔」[/gold]以外的卡牌对敌人造成伤害/获得格挡时，为目标/所有敌人附加等量格挡。",
"TOUHOUANCIENTS-SPEAR_GUNGNIR.flavor": "将灵气收束成枪状投掷而出。贯通力很高，碰到弹幕大都都会毫无阻碍的连同敌人本体一起贯穿。"
```

### 英文翻译
| 字段 | 翻译 |
|------|------|
| `.title` | `Gungnir` |
| `.description` | `Upon pickup, add a [gold]Spear "Gungnir"[/gold] to your [gold]Deck[/gold].\nWhen you deal damage or gain [gold]Block[/gold] with cards other than [gold]Spear "Gungnir"[/gold], apply equal [gold]Block[/gold] to the target/ALL enemies.` |
| `.eventDescription` | `Add a [gold]Spear "Gungnir"[/gold] to your [gold]Deck[/gold]. When you deal damage or gain [gold]Block[/gold] with cards other than [gold]Spear "Gungnir"[/gold], apply equal [gold]Block[/gold] to the target/ALL enemies.` |
| `.flavor` | `Gathers aura into a spear-like projectile and hurls it. With immense piercing power, it tears through most danmaku and impales the enemy in a single strike.` |

---

## 可靠的弟子狸（2026-07-21 新增）

**键名**: `TOUHOUANCIENTS-RELIABLE_DISCIPLE_TANUKI`

### 中文原文
```json
"TOUHOUANCIENTS-RELIABLE_DISCIPLE_TANUKI.title": "可靠的弟子狸",
"TOUHOUANCIENTS-RELIABLE_DISCIPLE_TANUKI.description": "在你的回合开始时，随机将一张[gold]仆从俯冲[/gold]、[gold]仆从打击[/gold]、[gold]仆从防御[/gold]加入你的[gold]手牌[/gold]。"
```

### 英文翻译
| 字段 | 翻译 |
|------|------|
| `.title` | `Reliable Tanuki Disciple` |
| `.description` | `At the start of your turn, add a random [gold]Minion Dive[/gold], [gold]Minion Strike[/gold], or [gold]Minion Defend[/gold] to your [gold]Hand[/gold].` |

---

## 赤云指虎（2026-07-21 新增）

**键名**: `TOUHOUANCIENTS-CRIMSON_CLOUD_KNUCKLE`

### 中文原文
```json
"TOUHOUANCIENTS-CRIMSON_CLOUD_KNUCKLE.title": "赤云指虎",
"TOUHOUANCIENTS-CRIMSON_CLOUD_KNUCKLE.description": "当你不以自动打出的方式打出[gold]攻击牌[/gold]时，随机打出[gold]手牌[/gold]中另一张[gold]攻击牌[/gold]。"
```

### 英文翻译
| 字段 | 翻译 |
|------|------|
| `.title` | `Crimson Cloud Knuckle` |
| `.description` | `When you play an [gold]Attack[/gold] without auto-playing it, play a random other [gold]Attack[/gold] from your [gold]Hand[/gold].` |

---

## 沉锚幽灵（2026-07-21 新增，2026-08-21 修改）

**键名**: `TOUHOUANCIENTS-SUNKEN_ANCHOR_GHOST`

### 中文原文
```json
"TOUHOUANCIENTS-SUNKEN_ANCHOR_GHOST.title": "沉锚幽灵",
"TOUHOUANCIENTS-SUNKEN_ANCHOR_GHOST.description": "回合开始时获得{Energy:energyIcons()}。每场战斗开始时，将随机9张牌置入你的[gold]弃牌堆[/gold]。"
```

### 英文翻译
| 字段 | 翻译 |
|------|------|
| `.title` | `Sunken Anchor Ghost` |
| `.description` | `Gain {Energy:energyIcons()} at the start of your turn. At the start of each combat, place [blue]9[/blue] random cards into your [gold]Discard Pile[/gold].` |

---

## 邪仙发簪（2026-07-21 新增）

**键名**: `TOUHOUANCIENTS-HERMIT_HAIRPIN`

### 中文原文
```json
"TOUHOUANCIENTS-HERMIT_HAIRPIN.title": "邪仙发簪",
"TOUHOUANCIENTS-HERMIT_HAIRPIN.description": "每场战斗你首次死亡时，恢复[blue]50%[/blue]生命值，之后的回合由霍青娥接管。"
```

### 英文翻译
| 字段 | 翻译 |
|------|------|
| `.title` | `Hermit's Hairpin` |
| `.description` | `The first time you would die each combat, heal [blue]50%[/blue] of your Max HP. For the rest of combat, Seiga Kaku takes over.` |

---

## 鲵吞亭特调（2026-07-21 新增）

**键名**: `TOUHOUANCIENTS-GEIDONTEI_SPECIAL`

### 中文原文
```json
"TOUHOUANCIENTS-GEIDONTEI_SPECIAL.title": "鲵吞亭特调",
"TOUHOUANCIENTS-GEIDONTEI_SPECIAL.description": "获得[blue]2[/blue]个药水栏位，你获得的药水变成[gold]超ZUN啤酒[/gold]。"
```

### 英文翻译
| 字段 | 翻译 |
|------|------|
| `.title` | `Geidontei Special` |
| `.description` | `Gain [blue]2[/blue] Potion Slots. Potions you obtain become [gold]Super ZUN Beer[/gold].` |

---

## 寻龙尺（2026-07-21 新增）

**键名**: `TOUHOUANCIENTS-DRAGON_DOWSING_ROD`

### 中文原文
```json
"TOUHOUANCIENTS-DRAGON_DOWSING_ROD.title": "寻龙尺",
"TOUHOUANCIENTS-DRAGON_DOWSING_ROD.description": "你没有选择的[gold]卡牌奖励[/gold]将会被记录。你可以在[gold]休息处[/gold]雇佣纳兹琳寻宝。"
```

### 英文翻译
| 字段 | 翻译 |
|------|------|
| `.title` | `Dragon Dowsing Rod` |
| `.description` | `[gold]Card Rewards[/gold] you skip are recorded. You may hire Nazrin to seek treasure at [gold]Rest Sites[/gold].` |

---

## 龙脉之皿（2026-07-21 新增）

**键名**: `TOUHOUANCIENTS-DRAGON_VEIN_VESSEL`

### 中文原文
```json
"TOUHOUANCIENTS-DRAGON_VEIN_VESSEL.title": "龙脉之皿",
"TOUHOUANCIENTS-DRAGON_VEIN_VESSEL.description": "标记一条路线（不包括boss房间）。进入路线上的节点获得[blue]33[/blue][gold]金币[/gold]，如果是战斗则战斗开始时获得[blue]2[/blue][gold]力量[/gold][blue]2[/blue][gold]敏捷[/gold]，且额外掉落一组[gold]卡牌奖励[/gold]。"
```

### 英文翻译
| 字段 | 翻译 |
|------|------|
| `.title` | `Dragon Vein Vessel` |
| `.description` | `Mark a path (excluding Boss rooms). When you enter a node on that path, gain [blue]33[/blue] [gold]Gold[/gold]. If it is a combat, at the start of combat gain [blue]2[/blue] [gold]Strength[/gold] and [blue]2[/blue] [gold]Dexterity[/gold], and an additional [gold]Card Reward[/gold] drops.` |

---

## 幻灭三叉戟（2026-07-21 新增）

**键名**: `TOUHOUANCIENTS-DISILLUSION_TRIDENT`

### 中文原文
```json
"TOUHOUANCIENTS-DISILLUSION_TRIDENT.title": "幻灭三叉戟",
"TOUHOUANCIENTS-DISILLUSION_TRIDENT.description": "将一张[gold]未名妖魔[/gold]加入[gold]牌组[/gold]。"
```

### 英文翻译
| 字段 | 翻译 |
|------|------|
| `.title` | `Trident of Disillusion` |
| `.description` | `Add an [gold]Unnamed Demon[/gold] to your [gold]Deck[/gold].` |

---

## 独眼唐伞（2026-07-21 新增）

**键名**: `TOUHOUANCIENTS-ONE_EYED_KARAKASA`

### 中文原文
```json
"TOUHOUANCIENTS-ONE_EYED_KARAKASA.title": "独眼唐伞",
"TOUHOUANCIENTS-ONE_EYED_KARAKASA.description": "每当你斩杀一名不是[gold]爪牙[/gold]的敌人时，获得[blue]1[/blue]计数，如果此时为战斗的第一回合则改为[blue]3[/blue]。你可以在[gold]休息处[/gold]花费[blue]4[/blue]计数额外[green]升级[/green]一张牌。"
```

### 英文翻译
| 字段 | 翻译 |
|------|------|
| `.title` | `One-Eyed Karakasa` |
| `.description` | `Whenever you kill a non-[gold]Minion[/gold] enemy, gain [blue]1[/blue] Count (or [blue]3[/blue] if it is the first turn of combat). At [gold]Rest Sites[/gold], you may spend [blue]4[/blue] Count to additionally [green]Upgrade[/green] a card.` |

---

## 百鬼夜行绘卷（2026-07-21 新增）

**键名**: `TOUHOUANCIENTS-NIGHT_PARADE_SCROLL`

### 中文原文
```json
"TOUHOUANCIENTS-NIGHT_PARADE_SCROLL.title": "百鬼夜行绘卷",
"TOUHOUANCIENTS-NIGHT_PARADE_SCROLL.description": "查看来自[gold]铁甲战士[/gold]、[gold]静默猎者[/gold]、[gold]储君[/gold]、[gold]亡灵契约师[/gold]、[gold]故障机器人[/gold]的各一组[gold]卡牌奖励[/gold]。将选择的[gold]卡牌奖励[/gold]合成为卡牌：[gold]百鬼夜行[/gold]加入你的[gold]牌组[/gold]。"
```

### 英文翻译
| 字段 | 翻译 |
|------|------|
| `.title` | `Night Parade Scroll` |
| `.description` | `View one [gold]Card Reward[/gold] from each of [gold]Ironclad[/gold], [gold]Silent[/gold], [gold]Heir[/gold], [gold]Necromancer[/gold], and [gold]Defect[/gold]. Combine the chosen rewards into a [gold]Night Parade[/gold] card and add it to your [gold]Deck[/gold].` |

---

## 超能念力（2026-07-21 新增）

**键名**: `TOUHOUANCIENTS-PSYCHIC_POWER`

### 中文原文
```json
"TOUHOUANCIENTS-PSYCHIC_POWER.title": "超能念力",
"TOUHOUANCIENTS-PSYCHIC_POWER.description": "每当你抽到[gold]能力牌[/gold]时，额外抽一张牌。每回合首次打出[gold]能力牌[/gold]时，将一张该牌的复制品加入[gold]弃牌堆[/gold]。"
```

### 英文翻译
| 字段 | 翻译 |
|------|------|
| `.title` | `Psychic Power` |
| `.description` | `Whenever you draw a [gold]Power[/gold] card, draw [blue]1[/blue] additional card. The first time you play a [gold]Power[/gold] each turn, add a copy of it to your [gold]Discard Pile[/gold].` |

---

## 能乐假面（2026-07-21 新增）

**键名**: `TOUHOUANCIENTS-NOH_MASK`

### 中文原文
```json
"TOUHOUANCIENTS-NOH_MASK.title": "能乐假面",
"TOUHOUANCIENTS-NOH_MASK.description": "每回合开始时随机将四张[gold]手牌[/gold]在本回合添加喜、怒、哀、乐情绪。当你打出喜、怒、哀、乐情绪各一张后，恢复[blue]1[/blue]能量并抽一张牌。"
```

### 英文翻译
| 字段 | 翻译 |
|------|------|
| `.title` | `Noh Mask` |
| `.description` | `At the start of each turn, random [blue]4[/blue] cards in your [gold]Hand[/gold] gain either Joy, Anger, Sorrow, or Pleasure emotion this turn. After you play one of each emotion, regain [blue]1[/blue] Energy and draw [blue]1[/blue] card.` |

---

## 2026-08-03 增量更新（53adedaf 之后）

### 烤味噌（描述修改）
- zhs 改为"战斗奖励中的卡牌不再出现升级后的"（删去"与商店"）
- `.description` / `.eventDescription` → `[green]Upgraded[/green] cards will no longer appear in combat rewards.`

### 邪仙发簪（新增 seiga 字段）
| 字段 | 翻译 |
|------|------|
| `.seigatitle` | `Seiga Kaku` |
| `.seigadescription` | `After Seiga Kaku takes over, lose [blue]6[/blue] HP and gain {energyPrefix:energyIcons(1)} at the start of your turn. She prefers higher-cost cards.` |

### 邪仙发簪（2026-09-01 重做：死亡救活 + 走火入魔接管）
- zhs `.description` 改为："每场战斗你首次死亡时，回复到最大生命值的[blue]{Percent}%[/blue]，下个回合开始时，霍青娥接管你的回合。"（Percent 由 50 改为 40）
- zhs `.seigadescription` 改为："霍青娥接管回合后，回合开始时使你失去5点生命并获得{energyPrefix:energyIcons(1)}，然后按照费用从高到低、从左到右的顺序依次打出可打出的手牌。"
- eng/jpn `.description` → `The first time you die each combat, heal to [blue]{Percent}%[/blue] of your Max HP. Seiga Kaku takes over your turn starting next turn.`
- eng/jpn `.seigadescription` → `After Seiga Kaku takes over, at the start of your turn lose [blue]5[/blue] HP and gain {energyPrefix:energyIcons(1)}, then play all playable cards in your hand from highest to lowest cost, left to right.`
- 2026-09-01 追加：遗物中所有"霍青娥 / Seiga Kaku"（description / seigatitle / seigadescription）用 `[aqua]` 包裹，与走火入魔 Power 描述保持一致
- 新增 Power `POSSESSED_BY_SEIGA_POWER`（走火入魔 / Demonic Possession）：
  - zhs：`每个回合开始时，本回合由[purple]霍青娥[/purple]接管：立即失去[blue]5[/blue]点生命并获得{energyPrefix:energyIcons(1)}，随后按照费用从高到低、从左到右的顺序依次打出可打出的手牌。`
  - eng/jpn：`At the start of each turn, [purple]Seiga Kaku[/purple] takes over: lose [blue]5[/blue] HP and gain {energyPrefix:energyIcons(1)}, then play all playable cards in your hand from highest to lowest cost, left to right.`
- 2026-09-01 描述微调：`[purple]` → `[aqua]`，改为"接管你的回合"，加换行
  - zhs：`回合开始时，[aqua]霍青娥[/aqua]接管你的回合：\n立即失去[blue]5[/blue]点生命并获得{energyPrefix:energyIcons(1)}，随后按照费用从高到低、从左到右的顺序依次打出可打出的手牌。`
  - eng/jpn：`At the start of your turn, [aqua]Seiga Kaku[/aqua] takes over your turn:\nLose [blue]5[/blue] HP and gain {energyPrefix:energyIcons(1)}, then play all playable cards in your hand from highest to lowest cost, left to right.`

### 新增遗物 flavor 补译
| 遗物 | 中文 flavor | 英文 flavor |
|------|------------|------------|
| `CRIMSON_CLOUD_KNUCKLES` | 拥有精密的动作和强大的力量程度的能力。 | `The ability to have precise movements and overwhelming strength.` |
| `SUNKEN_ANCHOR_GHOST` | 无论如何都会沉船程度的能力。 | `The ability to make any ship sink no matter what.` |
| `WICKED_HERMIT_HAIRPIN` | 让僵尸出现在你草坪上程度的能力。 | `The ability to make zombies appear on your lawn.` |
| `NIDOMITEI_SPECIAL_BLEND` | 喝完酒变勇程度的能力。 | `The ability to grow braver after a drink.` |
| `DOWSING_ROD` | 不管怎样都能找回宝塔程度的能力。 | `The ability to find her pagoda no matter what.` |
| `DRAGON_VEIN_VESSEL` | 识别风水并点燃程度的能力。 | `The ability to read feng shui and ignite it.` |
| `ONE_EYED_KARAKASA` | 吓人让人人见人爱程度的能力。 | `The ability to scare people yet still be adored by everyone.` |
| `PSYCHIC_TELEKINESIS` | 将JK作为种族程度的能力。 | `The ability to treat JK as a species.` |

### 幻灭三叉戟（flavor 乱码）
- zhs 中 flavor 为故意乱码（编码损坏文本），用户确认保留乱码的错误感，仅将"鵺"替换为 "nue"：
  `è°�æ˜¯å°nueå…½éµºï¼Ÿæ˜¯ä½ ï¼Ÿè¿˜æ˜¯æˆ'ï¼Ÿ`

### 能乐假面（描述更新，zhs 大改后重译）
- zhs 改为："战斗开始时或将牌堆洗牌时，为所有卡牌随机添加喜怒哀乐情绪。每当你打出喜怒哀乐情绪各{EmotionThreshold}张后，恢复{Energy:energyIcons()}并抽{Cards}张牌。"
- `.description` → `At the start of combat or whenever you shuffle your [gold]Draw Pile[/gold], randomly add [purple]Joy[/purple], [purple]Anger[/purple], [purple]Sorrow[/purple], or [purple]Pleasure[/purple] to all cards. After playing [blue]{EmotionThreshold}[/blue] of each emotion, gain {Energy:energyIcons()} and draw [blue]{Cards}[/blue] cards.`

### 依神姐妹战斗相关（新增文件 monsters.json / encounters.json）
- 依神女苑/依神紫苑怪物名与招式：`Yorigami Joon` / `Yorigami Shion`、`Bubble Queen`、`Golden Tornado`、`Scatter Wealth Uppercut`、`Celebrity Burn`、`Doom Spread`、`Feather Plucking`、`Absolute Loser`、`Endless Poverty`、`Stunned`
- 遭遇战：`Yorigami Sisters`；失败文本 → `{character}'s wealth and fortune were squandered away by [gold]{encounter}[/gold].`

### 双生 / 讨债人（powers.json 新增）
| 键 | 翻译 |
|----|------|
| `TWIN_SOUL_POWER.title` | `Twin Soul` |
| `TWIN_SOUL_POWER.description` | `Grant [gold]Joon[/gold] [blue]8[/blue] [gold]Block[/gold] each turn.\nWhen this unit dies, it revives in [blue]2[/blue] turns with [blue]50[/blue] HP.\nWhen Joon is defeated, this unit becomes [gold]Stunned[/gold] and this power is removed.` |
| `DEBT_COLLECTOR_POWER.title` | `Debt Collector` |
| `DEBT_COLLECTOR_POWER.description` | `Time to pay up. The next hit removes [blue]50%[/blue] of the target's [gold]Royalties[/gold] and deals equal additional damage.` |

### 未名妖魔 / 百鬼夜行（cards.json 新增）
| 键 | 翻译 |
|----|------|
| `NAMELESS_YOUKAI.title` | `Nameless Demon`（与幻灭三叉戟引用一致） |
| `NAMELESS_YOUKAI.description` | `Add a copy of this card to your [gold]Draw Pile[/gold] with its cost randomized.\nTransform into the last card you played and return it to your [gold]Hand[/gold].` |
| `HYAKKI_YAGYO.title` | `Hyakki Yagyo`（与百鬼夜行绘卷引用一致） |
| `HYAKKI_YAGYO.description` | `Play [blue]2[/blue] random recorded cards, then remove them from the record this combat.\nOnce all records are removed, remove this card from combat.` |

### 未名妖魔（2026-08-13 机制重做后重译，eng/jpn 同步）
- zhs 机制重做后重译；旧译 `Nameless Demon`（旧机制）已废弃。「颜色」表述参照原版 `PRISMATIC_GEM` 的 *cards from other colors*。
| 键 | 翻译 |
|----|------|
| `NAMELESS_YOUKAI.title` | `Nameless Youkai` |
| `NAMELESS_YOUKAI.description` | `Transform any number of cards from your [gold]Hand[/gold] into cards from other [gold]colors[/gold] of the same rarity{IfUpgraded:show: ([gold]Upgraded[/gold])|}.\nThis turn, whenever you play a card of a different [gold]color[/gold] than the last card you played, gain {Energy:energyIcons()} and gain {Power:diff()} [gold]Strength[/gold] this turn.` |
| `NAMELESS_YOUKAI.selectionScreenPrompt` | `Choose any number of cards to [gold]Transform[/gold].` |
| `NAMELESS_YOUKAI_POWER.title` | `Nameless Youkai` |
| `NAMELESS_YOUKAI_POWER.description` | `This turn, whenever you play a card of a different [gold]color[/gold] than the last card you played, gain [blue]1[/blue] [gold]Energy[/gold] and gain [blue]1[/blue] [gold]Strength[/gold] this turn.` |
| `NAMELESS_YOUKAI_POWER.smartDescription` | `This turn, whenever you play a card of a different [gold]color[/gold] than the last card you played, gain [blue]1[/blue] [gold]Energy[/gold] and gain [blue]{StrengthPower}[/blue] [gold]Strength[/gold] this turn.\nYou have gained [blue]{StrengthApplied}[/blue] [gold]Strength[/gold] so far.` |

### 本地化清理（2026-08-13，eng/jpn 同步）
- 移除废案键 `THE_MILLION_POUND_NOTE_POWER`（代码中无对应 Power 类，zhs 亦无此键）
- 修正 `MAGICIAN_POWER.smartDescription`：去掉风味句外多余的英文引号，并将 "about danmaku" 统一为 "in danmaku"（与 `.description` 一致）

### 狂飨（cards.json 追加台词）
- `.description` 追加 `\n[jitter][i]All shall become my food!![/i][/jitter]`

### 百鬼夜行（cards.json 追加台词）
- `.description` 追加 `\n[b][thinky_dots]Heh, heh, heh! Let this old one have a bout with you![/thinky_dots][/b]`

### 寻宝（rest_site_ui.json 新增）
| 字段 | 翻译 |
|------|------|
| `OPTION_TREASURE.name` | `Treasure Hunt` |
| `OPTION_TREASURE.description` | `Choose any number of recorded cards to add to your [gold]Deck[/gold]. There's also a chance to dig up some [jitter][gold]treasures[/gold][/jitter]!` |

---

## 亡灵提灯（重做：附魔付丧之力X）

**键名**: `TOUHOUANCIENTS-GHOST_LANTERN`

### 中文原文
```json
"TOUHOUANCIENTS-GHOST_LANTERN.title": "亡灵提灯",
"TOUHOUANCIENTS-GHOST_LANTERN.description": "拾起时，从[blue]{Amount}[/blue]张[gold]无色牌[/gold]中选择至多[blue]{SelectNum}[/blue]张加入牌组，为这些牌[gold]附魔[/gold]：[purple]{EnchantmentName}{EnchantAmount}[/purple]。",
"TOUHOUANCIENTS-GHOST_LANTERN.eventDescription": "从[blue]{Amount}[/blue]张[gold]无色牌[/gold]中选择至多[blue]{SelectNum}[/blue]张加入牌组，为这些牌[gold]附魔[/gold]：[purple]{EnchantmentName}{EnchantAmount}[/purple]。",
"TOUHOUANCIENTS-GHOST_LANTERN.selectionScreenPrompt": "选择至多[blue]{SelectNum}[/blue]张加入牌组",
"TOUHOUANCIENTS-GHOST_LANTERN.flavor": "为背叛者们奏响镇魂曲吧！"
```

### 英文翻译
| 字段 | 翻译 |
|------|------|
| `.title` | `Ghost Lantern` |
| `.description` | `Upon pickup, choose up to [blue]{SelectNum}[/blue] of [blue]{Amount}[/blue] [gold]Colorless[/gold] cards to add to your [gold]Deck[/gold], [gold]enchanted[/gold] with [purple]{EnchantmentName} {EnchantAmount}[/purple].` |
| `.eventDescription` | `Choose up to [blue]{SelectNum}[/blue] of [blue]{Amount}[/blue] [gold]Colorless[/gold] cards to add to your [gold]Deck[/gold], [gold]enchanted[/gold] with [purple]{EnchantmentName} {EnchantAmount}[/purple].` |
| `.selectionScreenPrompt` | `Choose up to [blue]{SelectNum}[/blue] cards to add to your [gold]Deck[/gold].` |
| `.flavor` | `Sound a requiem for the traitors!` |

### 关联附魔（重做）
**键名**: `TOUHOUANCIENTS-TSUKUMOGAMI`（付丧之力X）

### 中文原文
```json
"TOUHOUANCIENTS-TSUKUMOGAMI.description": "获得[gold]虚无[/gold]。\n当前计数[blue]{Amount}[/blue]。\n计数首次降至[blue]0[/blue]时，无论何处，将这张牌打出。\n在你的回合结束时，如果这张牌在本回合没有被打出，计数减少[blue]1[/blue]。",
"TOUHOUANCIENTS-TSUKUMOGAMI.title": "付丧之力"
```

### 英文翻译
| 字段 | 翻译 |
|------|------|
| `.title` | `Tsukumogami` |
| `.description` | `Gains [gold]Ethereal[/gold].\nCurrent count: [blue]{Amount}[/blue].\nThe first time the count reaches [blue]0[/blue], play this card from anywhere.\nAt the end of your turn, if this card was not played this turn, reduce the count by [blue]1[/blue].` |

### 说明
- 附魔重做为"付丧之力X"：`ShowAmount` 显示计数，`IsStackable` 可叠加
- 遗物附魔时使用 `EnchantAmount = 5`，即"付丧之力5"
- 附魔名与数字拼接：中文无空格（付丧之力5），英文有空格（Tsukumogami 5），参照蛊毒魔盒（Toxic 3）风格

---

## 领主防晒霜

**键名**: `TOUHOUANCIENTS-LORDS_SUNSCREEN_CREAM`

### 中文原文
```json
"TOUHOUANCIENTS-LORDS_SUNSCREEN_CREAM.title": "领主防晒霜",
"TOUHOUANCIENTS-LORDS_SUNSCREEN_CREAM.description": "战斗奖励中的卡牌将全部替换为[gold]稀有牌[/gold]。卡牌奖励你可以选择[gold]全都要[/gold]。",
"TOUHOUANCIENTS-LORDS_SUNSCREEN_CREAM.flavor": "幼稚的吸血鬼才打阳伞，成熟的吸血鬼会让女仆先涂好防晒霜。"
```

### 英文翻译
| 字段 | 翻译 |
|------|------|
| `.title` | `Lord's Sunscreen` |
| `.description` | `All cards in combat rewards are replaced with [gold]Rare[/gold] cards, and you may [gold]Take All[/gold].` |
| `.flavor` | `Only immature vampires use parasols. Mature vampires have their maids apply sunscreen first.` |

### Neta / 文化梗说明
- **「全都要」→ Take All** — 指卡牌奖励界面"全部拿取"的选项，术语表已收录
- **「战斗奖励中的卡牌」→ cards in combat rewards** — 参照烤味噌更新的句式 `cards will no longer appear in combat rewards`
- 描述强调被替换的是"卡牌"本身，而非整个卡牌奖励组

---

## 增量更新（2026-08-21，基于提交 c15dd92 之后，全量同步）

### 天云羽衣（新遗物）

**键名**: `TOUHOUANCIENTS-HEAVENLY_CLOUD_ROBE`

| 字段 | 中文 | English |
|------|------|---------|
| `.title` | 天云羽衣 | Heavenly Hagoromo |
| `.description` | 在每场战斗开始时，获得[blue]{BuffAmount}[/blue][gold]敏捷[/gold]。当你打出[gold]攻击牌[/gold]后，该效果转化为[blue]{BuffAmount}[/blue][gold]力量[/gold]；当你打出[gold]技能牌[/gold]后，该效果转化为[blue]{BuffAmount}[/blue][gold]敏捷[/gold]。 | At the start of each combat, gain [blue]{BuffAmount}[/blue] [gold]Dexterity[/gold]. After you play an [gold]Attack[/gold], this effect becomes [blue]{BuffAmount}[/blue] [gold]Strength[/gold]; after you play a [gold]Skill[/gold], this effect becomes [blue]{BuffAmount}[/blue] [gold]Dexterity[/gold]. |
| `.flavor` | 龙宫赠送的龙宫使者同款的羽衣服饰。对天子来说，这衣服穿起来实在过于麻烦。 | A hagoromo gifted by the Dragon Palace, identical to what its messengers wear. For Tenshi, this outfit is simply far too troublesome to put on. |

### 补译（此前 eng/jpn 缺失或为中文的条目）

| 键 | 中文 | English |
|------|------|---------|
| `HAKUREI_CHARM.title` | 博丽御札 | Hakurei Charm |
| `HAKUREI_CHARM.description` | 战斗开始时，选择一个选项进行[gold]祈愿[/gold]。 | At the start of combat, choose an option and make a [gold]Wish[/gold]. |
| `WHITE_FLAG.title` | 白旗 | White Flag |
| `WHITE_FLAG.description` / `.eventDescription` | 拾起时，从[gold]牌组[/gold]中选择一张耗能至少为[blue]1[/blue]的牌，为它[gold]附魔[/gold]：[purple]{EnchantmentName}[/purple]。 | Upon pickup, choose a card from your [gold]Deck[/gold] that costs at least [blue]1[/blue], and [gold]Enchant[/gold] it with [purple]{EnchantmentName}[/purple]. |
| `TUNAKI_SMOKING_PIPE.title` | 狸之烟管 | Tanuki's Smoking Pipe |
| `TUNAKI_SMOKING_PIPE.description` | 在你的回合结束时，变化任意张[gold]手牌[/gold]。 | At the end of your turn, [gold]Transform[/gold] any number of cards in your [gold]Hand[/gold]. |

### 描述更新（zhs 文本变更，eng/jpn 同步）

| 键 | 变更 |
|------|------|
| `GLOWING_BAMBOO.description` | 移除"未升级的"限定 → The First card you play each combat will be [green]Upgraded[/green] after the combat ends. |
| `EIENTEI_ZAKUSHI.description` / `.eventDescription` | 新增获得[blue]{PotionSlots}[/blue]个药水栏位 → gain [blue]{PotionSlots}[/blue] [gold]Potion Slot[/gold] and fill all empty [gold]Potion Slots[/gold] with random [gold]Potions[/gold] |
| `ILLUSORY_PROJECTION.description` | 重写为单一阈值句式 → Cards costing [blue]{CostThreshold}[/blue] or more are played [blue]2[/blue] times. |
| `DOWSING_ROD.description` | 补充寻宝描述 + 新增 `.selectionScreenPrompt` → Choose cards to take |
| `KEYSTONE_FLOATING_CANNON.description` | "使用"→"打出"（英文已为 played，无实质变化） |
| `MINI_HAKKERO` / `MUSHROOM_BENTO` / `OVERFLOWING_DEFILEMENT` / `TREMBLING_FROZEN_STAR` / `PURGATORY_EMBERS` / `ESTRANGED_HEART` / `SILENCE_DOLL` / `BATTERY_BILI` 等 | 中文补充 `[gold]手牌[/gold]` / `[gold]抽牌堆[/gold]` 标记，英文描述无需变更 |

## 无名小人偶倒数童谣（2026-08-28 补译 flavor）

这组 flavor 是"十个小人偶"式的倒数童谣（10→1→none），改编自被遗弃人偶的第一人称视角。中文以七言句式呈现，英文采用《无人生还》(And Then There Were None) 童谣的两句式结构：`[数字] little nameless dolls ...; one ... and then there were [N].`。`and` 前不加逗号，铃色的日记本主语用 `She`，其余用 `One`。

### 英文翻译

| 键名 | 中文 flavor | English flavor |
|------|------|---------|
| `CHILDHOOD_BAG` | 十个无名小人偶，高高兴兴上学去。污浊大河浪汹涌，十个只剩九。 | Ten little nameless dolls went off to school; one was swept away by the rushing foul river and then there were nine. |
| `STAGE_DEVICE` | 九个无名小人偶，邀约上台共起舞。乐曲癫狂无止休，九个只剩八。 | Nine little nameless dolls danced at the ball; one kept dancing and then there were eight. |
| `MEDICINE_POISON_BOX` | 八个无名小人偶，竹林偶遇大宝箱。机关隐秘毒蛇藏，八个只剩七。 | Eight little nameless dolls found a great chest in the bamboo forest; one tripped its venomous snake hidden trap and then there were seven. |
| `RIBBON_BOW` | 七个无名小人偶，精心打扮欲争艳。妒火蚀心不可谏，七个只剩六。 | Seven little nameless dolls dressed up to compete; one was slain by a jealous hand and then there were six. |
| `ROSE_CROWN` | 六个无名小人偶，权力熏心争王位。记者黑心散谣言，六个只剩五。 | Six little nameless dolls vied for the throne, drunk on power; one was undone by a black-hearted reporter's rumors and then there were five. |
| `PLAGUE_BLEND` | 五个无名小人偶，结伴同逛黑市场。美酒入喉心作痛，五个只剩四。 | Five little nameless dolls drank at the black market; one was knocked out by the wine and then there were four. |
| `MALICIOUS_FAIRY_TALE` | 四个无名小人偶，共赴森林寻解药。瘴气浓郁迷归路，四个只剩三。 | Four little nameless dolls roamed the magic forest; one lost the way and then there were three. |
| `SILENCE_DOLL` | 三个无名小人偶，避难误入魔女屋。恶咒封口作傀儡，三个只剩两。 | Three little nameless dolls crossed a witch's door; one was made a voiceless puppet and then there were two. |
| `HAPPINESS_ELIXIR` | 两个无名小人偶，惊魂未定待宁神。违背医嘱把药吞，两个只剩一。 | Two little nameless dolls, shaken, sought calm; one took too much of the potion and then there was one. |
| `LILY_BELL_DIARY` | 一个无名小人偶，合书封笔只一人。沉眠花海梦往生，一个也不剩。 | One little nameless doll was left at last; she slept alone in the lily field and then there were none. |

### Neta / 文化梗说明
- 结构致敬《无人生还》的十个小印第安人童谣：数字从 ten 递减到 none
- 背景为被遗弃人偶的第一人称回忆：十个玩偶分别来自主人、主人其他玩偶、主人童年玩伴的过家家玩偶，逐个因各种原因消失，最后主角被遗弃在铃兰花田
- 英文有意含蓄处理：用"欢宴中被遗忘""毒蛇""嫉妒之手""不得民心""醉于酒""迷路不返""无声傀儡""药过量""独眠花田"等意象暗示，不直白点破"遗弃""抑郁"等词
- 铃色的日记本（主角）用 `She`，其余用 `One`，以区分主角与其他玩偶


## 增量更新（2026-08-28，基于提交 9e05930 之后）

### 寻龙杖（DOWSING_ROD，描述精简）

zhs 描述从两段精简为一段（删除"选择记录卡牌 + 挖宝"第二段，并将"花费{Gold}金币雇佣"改为"雇佣"），eng/jpn 同步。措辞与 `rest_site_ui.json` 的寻宝选项保持一致（`hire Nazrin for treasure hunting`）。

| 字段 | English |
|------|---------|
| `.description` | Unchosen [gold]Card Rewards[/gold] are recorded. You may hire Nazrin for [gold]treasure hunting[/gold] at [gold]Rest Sites[/gold]. |

### 狸之烟管（TUNAKI_SMOKING_PIPE，新增 selectionScreenPrompt）

zhs 新增 `selectionScreenPrompt`「选择要[gold]变化[/gold]的牌。」，eng/jpn 同步为 "Choose cards to [gold]Transform[/gold]."。

## 增量更新（2026-09-05，基于提交 03d562157257de8b5d7cd926ffbc74a48e21fff5）

| 键名 | English |
|------|---------|
| `TOUHOUANCIENTS-RELIABLE_TANUKI_DISCIPLE.description` | At the start of your turn, randomly add [blue]{Cards}[/blue] [gold]Minion Dive[/gold], [gold]Minion Strike[/gold], or [gold]Minion Sacrifice[/gold] to your [gold]Hand[/gold]. |
| `TOUHOUANCIENTS-RELIABLE_TANUKI_DISCIPLE.flavor` | Oh my, that universe boy's little underling is quite easy on the eyes too. |
| `TOUHOUANCIENTS-CRIMSON_CLOUD_KNUCKLES.flavor` | The boundary between humans and youkai has long since blurred beneath those iron fists. |
| `TOUHOUANCIENTS-SUNKEN_ANCHOR_GHOST.flavor` | Her soul was reborn twice: once as a ghost when her ship sank to the bottom of the sea, and again when that ship, laden with Buddha's light, came sailing anew. |
| `TOUHOUANCIENTS-WICKED_HERMIT_HAIRPIN.flavor` | People fear her name as a wicked hermit, yet they all yearn for that forbidden power. |
| `TOUHOUANCIENTS-NIDOMITEI_SPECIAL_BLEND.flavor` | Tengu, humans, oni—I don't mind who my drinking companions are. |
| `TOUHOUANCIENTS-DOWSING_ROD.flavor` | "My lady, how did you lose something important again?" |
| `TOUHOUANCIENTS-DRAGON_VEIN_VESSEL.flavor` | Feng shui is just a form of cheating when you get down to it. |
| `TOUHOUANCIENTS-ONE_EYED_KARAKASA.flavor` | Careful not to scare that poorly cute child. |
| `TOUHOUANCIENTS-HYAKKI_YAGYO_SCROLL.flavor` | Hehe, this is a treasure this old one paid dearly to acquire. |
| `TOUHOUANCIENTS-PSYCHIC_TELEKINESIS.flavor` | Empty string, per the localization rule. |
| `TOUHOUANCIENTS-TUNAKI_SMOKING_PIPE.flavor` | Wine and tobacco are the treasures of this world. |


## 增量更新（2026-09-23）

### 殷红之牙（BLOOD_FANG，失去量改为 33% 并实时显示）

「失去最大生命的一半」改为「失去最大生命值的 33%」（向下取整，最少 1 点）；`eventDescription` 改用 `{LoseHp}` 动态变量实时显示将要失去的最大生命值，变量在事件选项生成阶段由 `SetupForPlayer` 按玩家当前最大生命填好。最大生命为 1 时该遗物不再作为选项出现。

| 字段 | 中文原文 | English |
|------|---------|---------|
| `.description` | 拾起时，失去最大生命值的[blue]33%[/blue]，从[gold]牌组[/gold]中选择一张牌，为它[gold]附魔[/gold]：[purple]{EnchantmentName}[/purple]。 | Upon pickup, lose [blue]33%[/blue] of your Max HP. Choose a card from your [gold]Deck[/gold] and [gold]Enchant[/gold] it with [purple]{EnchantmentName}[/purple]. |
| `.eventDescription` | 失去[blue]{LoseHp}[/blue]点最大生命，从[gold]牌组[/gold]中选择一张牌，为它[gold]附魔[/gold]：[purple]{EnchantmentName}[/purple]。 | Lose [blue]{LoseHp}[/blue] Max HP. Choose a card from your [gold]Deck[/gold] and [gold]Enchant[/gold] it with [purple]{EnchantmentName}[/purple]. |

jpn 与 eng 保持一致（旧工作流下以英文填充，现改为独立日语翻译）。

### 命运吊坠（FATE_PENDANT，新增遗物）

**键名**: `TOUHOUANCIENTS-FATE_PENDANT`

#### 中文原文
```json
"TOUHOUANCIENTS-FATE_PENDANT.title": "命运吊坠",
"TOUHOUANCIENTS-FATE_PENDANT.description": "在你的回合开始时，蕾米莉亚会将随机[blue]{Cards}[/blue]张[gold]手牌[/gold]标记为[purple]命运[/purple]。如果本回合你打出的首张牌为[purple]命运[/purple]，获得{Energy:energyIcons()}。",
"TOUHOUANCIENTS-FATE_PENDANT.flavor": "命运之轮不停地旋转。",
"TOUHOUANCIENTS-FATE_PENDANT.fateTitle": "命运",
"TOUHOUANCIENTS-FATE_PENDANT.fateDescription": "如果你打出的首张牌为此牌，获得{Energy:energyIcons()}。",
"TOUHOUANCIENTS-FATE_PENDANT.fateExtraText": "命运的指引",
"TOUHOUANCIENTS-FATE_PENDANT.approval": "呵呵，这样才对~"
```

#### 英文翻译
| 字段 | 翻译 |
|------|------|
| `.title` | `Pendant of Fate` |
| `.description` | `At the start of your turn, Remilia marks [blue]{Cards}[/blue] random cards in your [gold]Hand[/gold] as [purple]Fate[/purple]. If the first card you play this turn is a [purple]Fate[/purple] card, gain {Energy:energyIcons()}.` |
| `.flavor` | `The wheel of fate never stops turning.` |
| `.fateTitle` | `Fate` |
| `.fateDescription` | `If the first card you play is this card, gain {Energy:energyIcons()}.` |
| `.fateExtraText` | `Guided by Fate` |
| `.approval` | `Hehe, that's Better` |

#### 说明
- 本遗物除标题与描述外，还有一组「命运」标记专用的本地化键（`fateTitle` / `fateDescription` / `fateExtraText`）与战斗中的赞许气泡（`approval`），因此条目数比其他遗物多。
- `.fateTitle` / `.fateDescription` 用于标记牌的 HoverTip；`.fateExtraText` 是卡面上追加的紫色额外文本；`.approval` 是打出首张命运牌触发效果时播放的气泡台词。
- `{Energy:energyIcons()}` 统一用能量图标渲染，因此 `.fateDescription` 与 `.approval` 中涉及能量的部分也走同一写法，便于日后统一调整数值。

jpn 与 eng 保持一致（旧工作流下以英文填充，现改为独立日语翻译）。

---

## 增量更新（2026-09-26，基于提交 28e0c4b 之后的 zhs 变更）

### 1. 哆来咪「梦境」系列遗物（新增，共 33 条键）

`zhs/relics.json` 在「灌铅骰子」之后新增整组梦境遗物，此前 `eng/`、`jpn/` 均无对应条目。顺序与 zhs 一致。

#### 虹光之梦 `IRIDESCENT_DREAM`

| 字段 | 翻译 |
|------|------|
| `.title` | `Iridescent Dream` |
| `.description` | `Upon pickup, {StarterRelic.StringValue:cond:replace [gold]{StarterRelic}[/gold] with [gold]{UpgradedRelic}[/gold]\|replace your Starter [gold]Relic[/gold] with its [gold]Ancient[/gold] version}, and remove {StarterCard.StringValue:cond:[gold]{StarterCard}[/gold]\|a Starter card} from your [gold]Deck[/gold].` |
| `.eventDescription` | `{StarterRelic.StringValue:cond:Replace [gold]{StarterRelic}[/gold] with [gold]{UpgradedRelic}[/gold]\|Replace your Starter [gold]Relic[/gold] with its [gold]Ancient[/gold] version}, and remove {StarterCard.StringValue:cond:[gold]{StarterCard}[/gold]\|a Starter card} from your [gold]Deck[/gold].` |
| `.flavor` | `""`（留空） |

#### 熔蜡之梦 `MELTING_WAX_DREAM`

| 字段 | 翻译 |
|------|------|
| `.title` | `Melting Wax Dream` |
| `.description` | `At the start of your turn, if your HP is below [blue]{HpThreshold}%[/blue], gain [blue]{RegenGain}[/blue] [gold]Regen[/gold]. If you gain [blue]{RegenLimit}[/blue] [gold]Regen[/gold] this way in a single combat, this relic permanently expires.` |
| `.flavor` | `""`（留空） |

#### 燎烛之梦 `BLAZING_FLAME_DREAM`

| 字段 | 翻译 |
|------|------|
| `.title` | `Blazing Candle Dream` |
| `.description` | `At the start of each combat, put [blue]{Cards}[/blue] [gold]Brightest Flame[/gold] into your [gold]Hand[/gold]. {Cards:plural:It has|They have} [gold]Exhaust[/gold] and [gold]Ethereal[/gold].` |
| `.flavor` | `""`（留空） |

#### 邪契之梦 `SINISTER_PACT_DREAM`

| 字段 | 翻译 |
|------|------|
| `.title` | `Sinister Pact Dream` |
| `.description` | `When you meet the [blue]{ShopIndex}[/blue]th [gold]Merchant[/gold], immediately obtain [red]ALL[/red] of his wares, then add a [red]Greed[/red] to your [gold]Deck[/gold].` |
| `.flavor` | `""`（留空） |

#### 瑰琦之梦 `FLOWING_SPLENDOR_DREAM`

| 字段 | 翻译 |
|------|------|
| `.title` | `Flowing Splendor Dream` |
| `.description` | `Upon pickup, [gold]Enchant[/gold] a pair of [gold]Strike[/gold] and [gold]Defend[/gold] in your [gold]Deck[/gold] with [purple]Glam[/purple].` |
| `.eventDescription` | `[gold]Enchant[/gold] a pair of [gold]Strike[/gold] and [gold]Defend[/gold] in your [gold]Deck[/gold] with [purple]Glam[/purple].` |
| `.flavor` | `""`（留空） |

#### 浴血之梦 `BLOODBATH_DREAM`

| 字段 | 翻译 |
|------|------|
| `.title` | `Bloodbath Dream` |
| `.description` | `Upon pickup, add [blue]{Cards}[/blue] [gold]Maul[/gold] and [blue]1[/blue] [red]Injury[/red] to your [gold]Deck[/gold].` |
| `.eventDescription` | `Add [blue]{Cards}[/blue] [gold]Maul[/gold] and [blue]1[/blue] [red]Injury[/red] to your [gold]Deck[/gold].` |
| `.flavor` | `""`（留空） |

#### 至高之梦 `SUPREME_DREAM`

| 字段 | 翻译 |
|------|------|
| `.title` | `Supreme Dream` |
| `.description` | `Whenever you enter a new [gold]Act[/gold]:\nGain [blue]{Potions}[/blue] [gold]{Potions:plural:Potion|Potions}[/gold].\nGain [blue]{Gold}[/blue] [gold]Gold[/gold].\nIncrease your [gold]Max HP[/gold] by [blue]{MaxHpGain}[/blue].\nGain [blue]{Cards}[/blue] {Cards:plural:card reward|card rewards}.\nRandomly [green]Upgrade[/green] [blue]{Upgrades}[/blue] {Upgrades:plural:card|cards}.` |
| `.eventDescription` | 同上，改为不换行的连续段落 |
| `.flavor` | `""`（留空） |

#### 复甦之梦 `REVIVAL_DREAM`

| 字段 | 翻译 |
|------|------|
| `.title` | `Revival Dream` |
| `.description` | `Enemies in your next [blue]{Combats}[/blue] combats will have only [blue]{Hp}[/blue] HP.` |
| `.flavor` | `""`（留空） |

#### 往昔之梦 `BYGONE_DREAM`

| 字段 | 翻译 |
|------|------|
| `.title` | `Bygone Dream` |
| `.description` | `Upon pickup, obtain a forgotten relic from the past and a forgotten card from the past.` |
| `.eventDescription` | `Obtain a forgotten relic from the past and a forgotten card from the past.` |
| `.flavor` | `""`（留空） |

---

## 增量更新（2026-10-03）

### 超能念力（PSYCHIC_TELEKINESIS，新增 flavor）

| 字段 | 中文原文 | English |
|------|---------|---------|
| `.flavor` | “在梦境之中，有什么是做不到的呢——呵呵哈哈！” | `"In the world of dreams, is there anything that can't be done—hehehaha!"` |

jpn 与 eng 保持一致（旧工作流下以英文填充，现改为独立日语翻译）。

#### 幻想之梦 `FANTASY_DREAM`（条目已存在，对应类暂未实现）

| 字段 | 翻译 |
|------|------|
| `.title` | `Fantasy Dream` |
| `.description` | `[gold]Merchants[/gold] now sell [gold]Ancient Relics[/gold].` |
| `.flavor` | `""`（留空） |

### 2. 旧条目刷新（zhs 已改，译文跟进）

| 键名 | 新译文要点 |
|------|-----------|
| `YIYANDINGZHEN.description` | `At the start of each turn, choose a card in your [gold]Hand[/gold]. It is free to play this turn.` |
| `NOBLE_BROOCH.description` | `At the start of each turn, [gold]Transform[/gold] up to [blue]2[/blue] cards, ...` |

---

## 启示之梦

**键名**: `TOUHOUANCIENTS-REVELATION_DREAM`

### 中文原文
```json
"TOUHOUANCIENTS-REVELATION_DREAM.title": "启示之梦",
"TOUHOUANCIENTS-REVELATION_DREAM.description": "拾起时，将[blue]1[/blue]张[gold]幻梦无垠[/gold]加入你的[gold]牌组[/gold]。每当你在休息处休息时，你可以随机变化这张牌的数值。",
"TOUHOUANCIENTS-REVELATION_DREAM.eventDescription": "将[blue]1[/blue]张[gold]幻梦无垠[/gold]加入你的[gold]牌组[/gold]。每当你在休息处休息时，你可以随机变化这张牌的数值。",
"TOUHOUANCIENTS-REVELATION_DREAM.flavor": "“先子星上一切生物的原始脑都已在被创造时就进化完毕——因此你的、我的、它们的大脑在梦境中并没有本质的不同。”"
```

### 英文翻译
| 字段 | 翻译 |
|------|------|
| `.title` | `Revelation Dream` |
| `.description` | `Upon pickup, add [blue]1[/blue] [gold]Illusory Dream Boundless[/gold] to your [gold]Deck[/gold]. Whenever you rest at a [gold]Rest Site[/gold], you may randomly change the values on this card.` |
| `.eventDescription` | `Add [blue]1[/blue] [gold]Illusory Dream Boundless[/gold] to your [gold]Deck[/gold]. Whenever you rest at a [gold]Rest Site[/gold], you may randomly change the values on this card.` |
| `.flavor` | `"On Preon, the primal brains of every living thing had already finished evolving the moment they were created—so within dreams, your brain, mine, and theirs are not essentially different."` |

### 备注
- 本次重做：不再三选一，固定给 1 张幻梦无垠；「深梦无觉」随卡删除，`Deep Dream Insensate` 不再出现。
- 第二句「每当你在休息处休息时，你可以随机变化这张牌的数值」与幻梦无垠自身卡面同句，指卡牌自身的「幻梦变化」效果（见 `docs/cards翻译.md`），遗物不重复实现。
- `eventDescription` 按本项目惯例去掉开头的「拾起时，」。

---

## 混沌之梦（新增）

**键名**: `TOUHOUANCIENTS-CHAOS_DREAM`

### 中文原文
```json
"TOUHOUANCIENTS-CHAOS_DREAM.title": "混沌之梦",
"TOUHOUANCIENTS-CHAOS_DREAM.description": "拾起时，获得[blue]{Relics}[/blue]件随机[gold]哆来咪·苏伊特遗物[/gold]，将[blue]1[/blue]张[gold]噩梦无终[/gold]加入你的[gold]牌组[/gold]。",
"TOUHOUANCIENTS-CHAOS_DREAM.eventDescription": "获得[blue]{Relics}[/blue]件随机[gold]哆来咪·苏伊特遗物[/gold]，将[blue]1[/blue]张[gold]噩梦无终[/gold]加入你的[gold]牌组[/gold]。",
"TOUHOUANCIENTS-CHAOS_DREAM.flavor": "穿过牛角门前来的访客，离开请走象牙色的门扉。"
```

### 英文翻译
| 字段 | 翻译 |
|------|------|
| `.title` | `Chaos Dream` |
| `.description` | `Upon pickup, gain [blue]{Relics}[/blue] random [gold]Doremy Sweet {Relics:plural:relic|relics}[/gold]. Add [blue]1[/blue] [gold]Ominous Dream Eternal[/gold] to your [gold]Deck[/gold].` |
| `.eventDescription` | `Gain [blue]{Relics}[/blue] random [gold]Doremy Sweet {Relics:plural:relic|relics}[/gold]. Add [blue]1[/blue] [gold]Ominous Dream Eternal[/gold] to your [gold]Deck[/gold].` |
| `.flavor` | `Guests who enter by the gate of horn shall depart by the door of ivory.` |

### 备注
- 句式模仿原版「涅奥骨骰」`NEOWS_BONES.description`（`获得[blue]{Relics}[/blue]件随机[gold]涅奥{Relics:plural:遗物|遗物}[/gold]。`）：把「涅奥」换成「哆来咪·苏伊特」（英文 `Doremy Sweet`），诅咒换成具体牌名「噩梦无终」（`Ominous Dream Eternal`），数量写死 `[blue]1[/blue]`。
- 中文不用 `plural`（两分支相同、没有意义）：`[gold]哆来咪·苏伊特遗物[/gold]`；英文/日文才用 `{Relics:plural:relic|relics}`。
- `.flavor` 取自希腊传说「梦境双门」——牛角门出真梦、象牙门出虚妄（见《奥德赛》《埃涅阿斯纪》），译 `Guests who enter by the gate of horn shall depart by the door of ivory.`。
| `DUSTY_ROSE.description` | `At the start of each turn, add [blue]1[/blue] [gold]The Closed Eye[/gold] to your [gold]Hand[/gold].`（随 cards.json 卡名统一为 `The Closed Eye`） |
| `MALICIOUS_FAIRY_TALE.description` | `... At the start of each turn, gain [blue]{Power}[/blue] [gold]Strength[/gold].` |
| `HOTOKE_MISHI_ISHI_NO_HACHI.description` / `.eventDescription` | 格挡变量由 `{StartBlock}` 改为 `{Block}` |
| `PRIMAL_SPIRIT.description` / `.eventDescription` | 删去已移除的「每场战斗开始时获得无实体」一句 |
| `EIENTEI_ZAKUSHI.description` / `.eventDescription` | `At the start of each turn, ...`；`Potion Slot` → `Potion Slots` |
| `PURGATORY_EMBERS.description` | `At the start of each turn, ...` |
| `SMOKED_FAN.description` | **英文保持原译不动**：`Whenever you defeat an Elite, add a [red]Guilty[/red] to your [gold]Deck[/gold].`。本轮曾画蛇添足补过 `afterwards`，已还原 —— 「每次击败精英**后**」的时序由 `Whenever ...` 句式承担，英文首句加尾缀 `afterwards` 是冗余。 |
| `RELIABLE_TANUKI_DISCIPLE.description` / `.flavor` | 仆从牌名更新为 `Minion Dive` / `Minion Strike` / `Minion Sacrifice`；风味文本改为 `Oh my, that universe boy's little underling is quite easy on the eyes too.` |
| `SUNKEN_ANCHOR_GHOST.description` | `... place [blue]{Cards}[/blue] random cards from your [gold]Draw Pile[/gold] into your [gold]Discard Pile[/gold].` |

> 「在你/每回合开始时」中的「每」在英文里统一用 `At the start of each turn`（仓库内既有 19 处同写法）。

### 2.1 独立复核后的修正（卡名与日文用词）

对照原版三语（`D:\STS2Code\localization`）与模组源码后修正：

| 键名 | 原译文 | 修正为 | 依据 |
|------|--------|--------|------|
| `eng` `BLAZING_FLAME_DREAM.description` | `[gold]Blazing Flame[/gold]` | `[gold]Brightest Flame[/gold]` | 该遗物创建原版卡 `BrightestFlame`（`BlazingFlameDream.cs:42`），原版英文标题 `Brightest Flame` |
| `jpn` `BLAZING_FLAME_DREAM.description` | `[gold]至亮の焰[/gold]` | `[gold]極光の炎[/gold]` | 原版日文 `BRIGHTEST_FLAME.title` |
| `jpn` `BLOODBATH_DREAM.description` / `.eventDescription` | `[gold]撕咬[/gold]` | `[gold]引き裂き[/gold]` | 原版日文 `MAUL.title` |
| `jpn` `BLOODBATH_DREAM.description` / `.eventDescription`（重做后新增的诅咒） | 「受伤」 | `[red]怪我[/red]` | 原版日文 `INJURY.title` |
| `jpn` `FLOWING_SPLENDOR_DREAM.*` | `ディフェンド` / `華彩` | `防御` / `魅惑` | 原版日文 `DEFEND_*.title` / `GLAM.title` |
| `jpn` `DUSTY_ROSE.description` | 英文整句 + `The Closed Eye` | 日文 `[gold]閉じた瞳[/gold]` | 本模组 `jpn/cards.json` 的 `THE_KOISHI_EYE.title` |
| `jpn` 梦境遗物各条 | `先古` / `拾得時` | `エンシェント` / `取得時` | 原版日文 relic 用词（`TOUCH_OF_OROBAS`、`ARCHAIC_TOOTH`）；本模组 `jpn/settings_ui.json` 也用 `エンシェント` |

---

## 时间仆从印记「银刃幻葬」（`powers.json`，新增）

**键名**: `TOUHOUANCIENTS-SERVANT_SAKUYA_MARK_POWER`

### 中文原文
```json
"TOUHOUANCIENTS-SERVANT_SAKUYA_MARK_POWER.title": "银刃幻葬",
"TOUHOUANCIENTS-SERVANT_SAKUYA_MARK_POWER.remoteDescription": "回合结束时，[gold]{Applier}[/gold]在本回合每[gold]消耗[/gold]过一张牌，[gold]{Applier}[/gold]就对目标造成[blue]{HitDamage}[/blue]点伤害一次。\n（[gold]{Applier}[/gold]在本回合已消耗了[blue]{Exhausted}[/blue]张牌，将造成[blue]{TotalDamage}[/blue]点伤害）\n[blue][i]「The World」[/i][/blue]",
"TOUHOUANCIENTS-SERVANT_SAKUYA_MARK_POWER.smartDescription": "回合结束时，你在本回合每[gold]消耗[/gold]过一张牌，就对目标造成[blue]{HitDamage}[/blue]点伤害一次。\n（你在本回合已消耗了[blue]{Exhausted}[/blue]张牌，将造成[blue]{TotalDamage}[/blue]点伤害）\n[blue][i]「The World」[/i][/blue]"
```

### 英文翻译
| 字段 | 翻译 |
|------|------|
| `.title` | `Silver Blade Burial` |
| `.smartDescription` | `At the end of this turn, for each card [gold]Exhausted[/gold] this turn, deal [blue]{HitDamage}[/blue] damage to the target.\n(You have [gold]Exhausted[/gold] [blue]{Exhausted}[/blue] {Exhausted:plural:card|cards} this turn, and will deal [blue]{TotalDamage}[/blue] damage)\n[blue][i]"The World"[/i][/blue]` |
| `.remoteDescription` | `At the end of this turn, [gold]{Applier}[/gold] deals [blue]{HitDamage}[/blue] damage to the target for each card they [gold]Exhausted[/gold] this turn.\n([gold]{Applier}[/gold] has [gold]Exhausted[/gold] [blue]{Exhausted}[/blue] {Exhausted:plural:card|cards} this turn, and will deal [blue]{TotalDamage}[/blue] damage)\n[blue][i]"The World"[/i][/blue]` |

### 日文翻译
| 字段 | 翻译 |
|------|------|
| `.title` | `銀刃幻葬` |
| `.smartDescription` | `このターン終了時、このターンに[gold]廃棄[/gold]したカード1枚につき、対象に[blue]{HitDamage}[/blue]ダメージを1回与える。\n（このターンに[blue]{Exhausted}[/blue]枚のカードを[gold]廃棄[/gold]した。合計[blue]{TotalDamage}[/blue]ダメージを与える）\n[blue][i]「The World」[/i][/blue]` |
| `.remoteDescription` | `このターン終了時、[gold]{Applier}[/gold]がこのターンに[gold]廃棄[/gold]したカード1枚につき、[gold]{Applier}[/gold]は対象に[blue]{HitDamage}[/blue]ダメージを1回与える。\n（[gold]{Applier}[/gold]はこのターンに[blue]{Exhausted}[/blue]枚のカードを[gold]廃棄[/gold]した。合計[blue]{TotalDamage}[/blue]ダメージを与える）\n[blue][i]「The World」[/i][/blue]` |

### 备注
- 英文标题：`銀刃` = `Silver Blade`，`幻葬` 译 `Burial`；用户要求避免长名，最终定为 `Silver Blade Burial`（不用 `Phantom`，与原版 `PHANTOM_BLADES_POWER` 的英文名重合）。
- 句式套用本 Mod 既有 `SERVANT_SAKUYA` 卡描述：`for each card [gold]Exhausted[/gold] this turn, deal ... damage to the target`（`eng/cards.json`）、`このターン終了時、このターンに[gold]廃棄[/gold]されたカード1枚につき、対象に…ダメージを与える`（`jpn/cards.json`）；消耗在日文按原版 `EXHAUST.title` 用「廃棄」。
- 新增动态变量 `{HitDamage}`（单段实时伤害）、`{TotalDamage}`（单段 × 已消耗张数）、`{Exhausted}`（本回合已消耗张数），数值由 `ServantSakuyaMarkPower` 悬停时现算，三语键名一致。
- 英文里 zhs 的 `「The World」` 改为直引号 `"The World"`（仓库 eng 本地化无 `「」` 用法）；日文保留 `「」`。
- `{Exhausted:plural:card|cards}` 只在英文用（参照 `HELL_OF_BULLETS_POWER` 的 `{Amount:plural:card|cards}` 写法）。
- 否定不采用 `Deal ... damage 1 time` 之类英式直译：`for each ...` 本身已含「每张一次」。
| `jpn` `REVIVAL_DREAM.description` | `HPは…だけになる` | `HPが…だけになる` | 助词 |

> 另：`eng`/`jpn` 的 `THE_FEAST.description` 卡名引号已去掉，改为 `[gold]Frenzied Feast[/gold]` / `[gold]「狂宴」[/gold]`。

### 3. 顺带修正：`HELL_ORIN.description` 变量嵌套

原译文写成 `[blue]{[gold]Corpse[/gold]PerKill}[/blue]`，变量名被 `[gold]` 标记切断，运行时无法解析。已按 zhs 的 `{CorpsePerKill}`（源码 `HellOrin.cs` 的 `DynamicVar("CorpsePerKill", 1)`）改为：

`Whenever a non-minion enemy dies, gain [blue]{CorpsePerKill}[/blue] [gold]Corpse[/gold], {Energy:energyIcons()} and heal [blue]{HealPerKill}[/blue] HP. ...`

---

## 增量更新（2026-10-05，哆来咪新增两件遗物 + 邪契之梦改动）

### 境界之梦 `BOUNDARY_DREAM`

**zhs 原文**
- `.description`: `拾起时，失去[blue]{HpLoss}[/blue]点生命。你可以无视当前的路线选择下一层的[gold]?[/gold]房间或[gold]商店[/gold]房间。`
- `.eventDescription`: `失去[blue]{HpLoss}[/blue]点生命。你可以无视当前的路线选择下一层的[gold]?[/gold]房间或[gold]商店[/gold]房间。`
- `.flavor`: `""`（留空，用户未给）

| 字段 | 翻译 |
|------|------|
| `.title` | `Boundary Dream` |
| `.description` | `Upon pickup, lose [blue]{HpLoss}[/blue] [red]HP[/red]. You may ignore the path to choose the next floor's [gold]?[/gold] or [gold]Shop[/gold] room.` |
| `.eventDescription` | `Lose [blue]{HpLoss}[/blue] [red]HP[/red]. You may ignore the path to choose the next floor's [gold]?[/gold] or [gold]Shop[/gold] room.` |
| `.flavor` | `""`（留空） |

### 风祝之梦 `WIND_PRIESTESS_DREAM`

**zhs 原文**
- `.description`: `你遇到的前[blue]{Cards}[/blue]次卡牌奖励将获得随机附魔：[purple]锋利[/purple][blue]2[/blue]/[purple]灵巧[/purple][blue]2[/blue]/[purple]迅捷[/purple][blue]1[/blue]。`
- `.flavor`: `""`（留空，用户未给）

| 字段 | 翻译 |
|------|------|
| `.title` | `Wind Priestess Dream` |
| `.description` | `The first [blue]{Cards}[/blue] card rewards you encounter get a random [gold]Enchantment[/gold]: [purple]Sharp[/purple] [blue]2[/blue]/[purple]Nimble[/purple] [blue]2[/blue]/[purple]Swift[/purple] [blue]1[/blue].` |
| `.flavor` | `""`（留空） |

> 无「拾起时」句，`.description` 与 `.eventDescription` 相同，按本项目规则省略 `.eventDescription`。附魔名沿用原版英文 `Sharp` / `Nimble` / `Swift`；`{Cards}` 对应源码 `CardsVar(3)`。

### 邪契之梦 `SINISTER_PACT_DREAM`（改）

删除「商店涨价 50%」，改为领取全部商品后加入一张原版诅咒「贪婪」（`Greed`）。

| 字段 | 新译文 |
|------|--------|
| `.description` | `When you meet the [blue]1st[/blue] [gold]Merchant[/gold], immediately obtain [red]ALL[/red] of his wares, then add a [red]Greed[/red] to your [gold]Deck[/gold].` |

zhs：`当你遇见第[blue]{ShopIndex}[/blue]个[gold]商人[/gold]时，立刻获得他所出售的[red]所有[/red]物品，然后将一张[red]贪婪[/red]加入你的[gold]牌组[/gold]。`

> **2026-10-08 序数词校准**：原译 `{ShopIndex}[/blue]th` 在 `ShopIndex=1` 时会显示 `1th`。经查源码，`{ShopIndex}` 恒为 `1`（`CanonicalVars` 里 `new DynamicVar("ShopIndex", 1)`，全仓库无其他赋值点），故直接硬编码 `1st`，与原版 STS2 序数词写法一致（`BRILLIANT_SCARF` 的 `5th` 等）。
> 曾尝试用 `{ShopIndex:choose(...)}` 动态生成后缀，但英文序数规则依赖末两位（11/12/13 用 `th`，21/22/23 用 `st/nd/rd`），有限枚举无法覆盖 41/42/43，会落到默认值产生 `41th`，故弃用。

---

## 增量更新（2026-10-03，哆来咪「梦境」系列 flavor）

10 条 flavor（`FANTASY_DREAM` 在 zhs 为空，留空）。按用户说明，每条均为「对应角色对哆来咪（或哆来咪本尊）的台词」，翻译时对照原版 `ancients.json` 中各先古之民的英文语气；说话者已由用户确认。

哆来咪的称呼「梦境使 / 梦境使者 / 梦的使者」统一译作 **Dream Manager**（称号与各条 flavor 一致）。

| 键名 | 说话者 | 中文原文 | English |
|------|--------|---------|---------|
| `IRIDESCENT_DREAM.flavor` | Orobas | “梦的使者？收集梦魂？像泡泡！有意思！把我的梦装起来！” | `"Dream Manager? Collect dream souls? Like bubbles! Interesting! Put my dream in a jar!!"` |
| `MELTING_WAX_DREAM.flavor` | Pael | [thinky_dots]“梦的使者？你应该见过很多我的梦……拿走以后就让我再睡一会儿吧……”[/thinky_dots] | `[thinky_dots]"Dream Manager? You must have seen many of my dreams... Now that you've taken it, let me sleep a little longer..."[/thinky_dots]` |
| `BLAZING_FLAME_DREAM.flavor` | Tezcatara | “哦，亲爱的！你想要特兹卡塔拉的梦境？你真是个可爱的小家伙呢。” | `"Oh, dear! You want Tezcatara's dream? You're such a cute little thing."` |
| `SINISTER_PACT_DREAM.flavor` | Vakuu | “呵呵，恶魔的梦可不是简单之物，我想你应该知道契约的小小代价……” | `"Heheh, a demon's dream is no simple thing. I'm sure you know the small price of a contract..."` |
| `FLOWING_SPLENDOR_DREAM.flavor` | Nonupeipe | “梦境使者，我会向你展示我的梦境，那自然是最上等与华美的。” | `"Dream Manager, I shall show you my dream. It is, naturally, the finest and most splendid of all."` |
| `BLOODBATH_DREAM.flavor` | Tanx | “梦境使者，与我一战！！！——……Zzzzz” | `"DREAM MANAGER, FIGHT ME!!!—...Zzzzz"` |
| `SUPREME_DREAM.flavor` | The Architect | “……” | `"..."` |
| `REVIVAL_DREAM.flavor` | Neow | “[sine]..安抚...我的... 傀儡.. ..自然... ...能拿到....[/sine]” | `"[sine]..soothe... my... puppet.. ..naturally... ...you.. will... receive....[/sine]"` |
| `BYGONE_DREAM.flavor` | Darv | “啊，我还记得你那些可爱的女孩同伴呢！她们可真不同寻常，不是吗？” | `"Ah, I still remember those cute girl companions of yours! They were quite the unusual bunch, ain't they?"` |
| `PIONEER_DREAM.flavor` | 系统备注 | （此遗物将在之后迁移给其他先古之民：阿加莎·克里斯Q。） | `(This relic will be migrated to another Ancient later: Agatha Chris Q.)` |

> 注：`PIONEER_DREAM.flavor` 原为哆来咪本尊台词（先子星原始脑），后由策划改为括号备注文本，三语言已同步替换。本次追加迁移目标「阿加莎·克里斯Q」（音译 `Agatha Chris Q`）。

> 对话拟声/标签（`[thinky_dots]`、`[sine]`）与引号原样保留；zhs 的 `“ ”` 在 eng/jpn 中转为转义直引号 `\"`（与仓库既有写法一致）。
>
> 说话者已确认：Orobas / Pael / Tezcatara / Vakuu / Nonupeipe / Tanx / The Architect / Neow / Darv，`PIONEER_DREAM` 为哆来咪本尊。

jpn 与 eng 保持一致（旧工作流下以英文填充，现改为独立日语翻译）。

### 4. 关于 `GREED.description` 的 `{Times}`（已按源码改回变量）

zhs 写的是 `[gold]重放[/gold][blue]{Times}[/blue]`，复核确认 `scripts/Enchantment/Greed.cs` 确实定义了 `new DynamicVar("Times", 1m)` 并交给 `StaticHoverTip.ReplayDynamic` 使用，因此**不能**硬编码成 `1`。英日均已改回 `{Times}`。此条已从 `docs/翻译待沟通.md` 的待确认清单中移除。

jpn 与 eng 保持一致（旧工作流下以英文填充，现改为独立日语翻译；梦境遗物标题按现有日文风格译为「XXの夢」）。

---

## 增量更新（2026-10-03，辉夜姬秘宝 flavor 重译）

zhs flavor 改为「见证永恒与无限的未来。」，与绀珠之药「净化掉污秽的过去。」构成对仗。

| 字段 | 中文原文 | English |
|------|---------|---------|
| `.flavor` | 见证永恒与无限的未来。 | `Witness the eternal and infinite future.` |

对仗对照（动词 + the + 修饰语 + 时间名词）：

- 绀珠之药：`Purify away the defiled past.`
- 辉夜姬秘宝：`Witness the eternal and infinite future.`

jpn 与 eng 保持一致（旧工作流下以英文填充，现改为独立日语翻译）。

---

## 增量更新（2026-10-09，百鬼夜行 cards.json 后半段重译）

zhs 尾段台词改为「就让老朽看看你有几分能耐！」，eng/jpn 同步（旧译 `Let this old one have a bout with you!` 作废）。

| 字段 | 中文原文 | English |
|------|---------|---------|
| `HYAKKI_YAGYO.description`（尾段） | `[b][thinky_dots]呵，呵，呵！就让老朽看看你有几分能耐！[/thinky_dots][/b]` | `[b][thinky_dots]Heh, heh, heh! Let this old one see what you're made of![/thinky_dots][/b]` |

- 前两句（`Play {Cards} random recorded cards…` / `Once all records are removed…`）未改动。
- 自称沿用猯藏既有译法 `this old one`（见 `ancients翻译.md`）。

jpn 与 eng 保持一致（旧工作流下以英文填充，现改为独立日语翻译）。

---

## 增量更新（2026-10-03，超能念力 flavor 重译）

zhs flavor 改为一段口语台词（说话者自称拥有「超能力」、目的地为「先子星」，语气自信张扬）。

| 字段 | 中文原文 | English |
|------|---------|---------|
| `.flavor` | “这次的目的地是叫先子星是吗？——放心吧，只要是在梦境里，我的超能力就是无敌的！呼哈哈！！” | `"So this time, the destination is a place called Preon, huh? —Don't worry! As long as we're inside a dream, my psychic powers are invincible! Fwahaha!!"` |

- 「先子星」沿用既有译名 `Preon`。
- 破折号「——」用 `—`；「呼哈哈」拟声译为 `Fwahaha`（得意、自信的笑声，配合句末 `!!`）。

jpn 与 eng 保持一致（旧工作流下以英文填充，现改为独立日语翻译）。

---

## 增量更新（2026-09-27，渡里贝子新增遗物 2 件）

`zhs/relics.json` 在「亘古不变的数字」之后新增 `WUQIONGWUJINDEFENNU`（3 条键）与 `JINSILIANGJIDEYINGZHANG`（5 条键），此前 `eng/`、`jpn/` 均无对应条目。顺序与 zhs 一致，两件均为渡里贝子（妮娜）先古的遗物。

### 1. 无穷无尽的愤怒（WUQIONGWUJINDEFENNU，新增遗物）

**键名**: `TOUHOUANCIENTS-WUQIONGWUJINDEFENNU`

#### 中文原文
```json
"TOUHOUANCIENTS-WUQIONGWUJINDEFENNU.title": "无穷无尽的愤怒",
"TOUHOUANCIENTS-WUQIONGWUJINDEFENNU.description": "在你的回合开始时，将一张带有随机[gold]附魔[/gold]的[gold]群情激愤[/gold]（多人）/[gold]愤怒[/gold]（单人）加入你的[gold]手牌[/gold]。",
"TOUHOUANCIENTS-WUQIONGWUJINDEFENNU.flavor": "不要愤怒，愤怒会降低你的理智。"
```

#### 英文翻译
| 字段 | 翻译 |
|------|------|
| `.title` | `Endless Fury` |
| `.description` | `At the start of your turn, add a [gold]Outrage[/gold] (multiplayer)/[gold]Anger[/gold] (singleplayer) with a random [gold]Enchantment[/gold] to your [gold]Hand[/gold].` |
| `.flavor` | `Don't be angry. Anger dulls your reason.` |

#### 说明
- 卡名取 STS2 原版 `cards.json`：`OUTRAGE.title` = `Outrage`（多人限定牌「群情激愤」）、`ANGER.title` = `Anger`（单人替代牌「愤怒」），不另行翻译。
- 「回合开始」沿用仓库既有写法 `At the start of your turn`；「加入手牌」沿用 `add … to your [gold]Hand[/gold]`（参考 `DUSTY_ROSE` / `THE_THIRD_EYE`）。
- 「（多人）/（单人）」为原版没有的写法，按原版 `ftues.json` 的拼写取 `(multiplayer)` / `(singleplayer)`，保留中文的斜杠并列结构。
- 「带有随机附魔的」译为 `with a random [gold]Enchantment[/gold]`，与仓库既有 `enchanted with [purple]{EnchantmentName}[/purple]` 系列句式一致。

### 2. 近似两级的营帐（JINSILIANGJIDEYINGZHANG，新增遗物）

**键名**: `TOUHOUANCIENTS-JINSILIANGJIDEYINGZHANG`

#### 中文原文（2026-09-27 用户改稿后的最新版本）
```json
"TOUHOUANCIENTS-JINSILIANGJIDEYINGZHANG.title": "近似两级的营帐",
"TOUHOUANCIENTS-JINSILIANGJIDEYINGZHANG.description": "拾起时，[red]降级[/red]一张牌，随机[red]降级[/red]一张牌。获得[gold]微型帐篷[/gold]和随机[blue]{Relics}[/blue]件非先古的[gold]休息处[/gold]遗物。",
"TOUHOUANCIENTS-JINSILIANGJIDEYINGZHANG.eventDescription": "[red]降级[/red]一张牌，随机[red]降级[/red]一张牌。获得[gold]微型帐篷[/gold]和随机[blue]{Relics}[/blue]件非先古的[gold]休息处[/gold]遗物。",
"TOUHOUANCIENTS-JINSILIANGJIDEYINGZHANG.selectionScreenPrompt": "选择一张牌[red]降级[/red]",
"TOUHOUANCIENTS-JINSILIANGJIDEYINGZHANG.flavor": "游戏领域大神！"
```

#### 英文翻译
| 字段 | 翻译 |
|------|------|
| `.title` | `The Nearly Two-Level Tent` |
| `.description` | `Upon pickup, [red]Downgrade[/red] a card, then [red]Downgrade[/red] a random card. Gain a [gold]Miniature Tent[/gold] and [blue]{Relics}[/blue] random non-Ancient [gold]Rest Site[/gold] Relics.` |
| `.eventDescription` | `[red]Downgrade[/red] a card, then [red]Downgrade[/red] a random card. Gain a [gold]Miniature Tent[/gold] and [blue]{Relics}[/blue] random non-Ancient [gold]Rest Site[/gold] Relics.` |
| `.selectionScreenPrompt` | `Choose a card to [red]Downgrade[/red]` |
| `.flavor` | `Miniature Tent is the best!` |

#### 说明
- 「降级」用原版术语 `[red]Downgrade[/red]`（原版 `REFLECTIONS` / `WELCOME_TO_WONGOS` 事件均为此写法），不用 Upgrade 的反义自造词。
- 「微型帐篷」取原版遗物标题 `MINIATURE_TENT.title` = `Miniature Tent`；「休息处」取原版 `GIRYA` / `SHOVEL` / `MINIATURE_TENT` 描述里的 `[gold]Rest Sites[/gold]`。
- 「非先古的」译为 `non-Ancient`：`Ancient` 既是原版稀有度（`RelicRarity.Ancient`）也是先古之民，此处指非先古版本的原版休息处遗物，故保留该修饰语。
- 英文首句补 `then` 以承接中文逗号隐含的先后顺序（先玩家指定、后随机）。
- **flavor 为用户指定的中英不一致**：zhs 保持「游戏领域大神！」，eng/jpn 写 `Miniature Tent is the best!`（用户明确指定，不做字面对应）。
- 用户改稿删去了此前的「从牌组中选择一张已升级的牌」「以奖励列表的方式」「不会出现你已经拥有的」等措辞，译文随之删去，未做补充说明。

jpn 与 eng 保持一致（旧工作流下以英文填充，现改为独立日语翻译）。

---

## 增量更新（2026-10-01）

### 1. 百鬼夜行绘卷（HYAKKI_YAGYO_SCROLL，补充 `transcribedDescriptionEmpty`）

zhs 新增 `transcribedDescriptionEmpty`（收录记录界面在该角色尚无记录时显示的占位文本），此前 eng/jpn 直接复制了中文，本次补齐译文。

| 字段 | 中文原文 | English |
|------|---------|---------|
| `.transcribedDescriptionEmpty` | 这名角色还没有任何牌被记录在[gold]百鬼夜行[/gold]中。 | No cards from this character have been recorded in [gold]Hyakki Yagyo[/gold] yet. |

#### 说明
- 动词沿用同组 `transcribeDescription` 已定的 `record`（`[gold]Hyakki Yagyo[/gold]'s record`），不另造 `log` / `save` 等词。
- 「这名角色」在英文里用 `this character` 指代当前查看记录的角色，与 `transcribeDescription` 中的 `the specified character` 区分：前者是界面当前角色，后者是收录目标角色。
- 原版无同类空状态句式，按英文空状态文案习惯用 `yet` 收尾。

jpn 与 eng 保持一致（旧工作流下以英文填充，现改为独立日语翻译）。

### 2. 校对：百鬼夜行系列（HYAKKI_YAGYO_SCROLL / HYAKKI_YAGYO）

逐条核对 zhs / eng / jpn 后修正 4 处：

| 键名 | 原译文 | 修正为 | 依据 |
|------|--------|--------|------|
| `...SCROLL.transcribeDescription` | `...the chosen card is added to [gold]Hyakki Yagyo[/gold]'s record. [gold]Hyakki Yagyo[/gold] can record only one card per character; recording a card for a character that already has a record replaces that record.` | `...the chosen card is added to the record of every [gold]Hyakki Yagyo[/gold]. If a record for that character already exists, the chosen card replaces the previously recorded card.` | zhs 是「加入**所有**百鬼夜行的记录中」，`TranscribeReward.OnSelect` 也确实对牌组里每张百鬼夜行各写一份；后半句原文把同一件事解释了两遍，按 zhs 精简 |
| `...SCROLL.transcribedTitle` | `Transcribed` | `Transcribed Cards` | zhs 是名词「收录记录」，该 HoverTip 列出的就是牌名列表，过去分词单独作标题读不通 |
| `...SCROLL.description` | `...one set of [gold]Card Rewards[/gold] from each of ...`；`Whenever you [gold]kill[/gold] an enemy` | `...a card from each of ...`；`Whenever [gold]Fatal[/gold]` | 前半句是旧 zhs「各一组卡牌奖励」的遗留措辞；后半句按原版关键字映射——zhs`[gold]斩杀[/gold]时` ↔ eng `If [gold]Fatal[/gold],`（`FEED` / `THE_HUNT` / `HAND_OF_GREED`），eng 里 `kill` 不是关键字 |
| `HYAKKI_YAGYO.description`（cards.json） | 比 zhs 多出第三句 `At the start of combat, if Hyakki Yagyo's record pool is empty, remove it from the game (into the None pile).` | 删去该句 | zhs 只有两句，译文不得多于原文；该机制仍由 `HyakkiYagyo.BeforeCombatStart` 实现，只是不写进卡面 |

> 未改动项：`title`、`flavor`、`transcribedDescription` 的分隔符（`，` ↔ `, `）、`transcribedDescriptionEmpty`、五个角色名（The Ironclad / The Silent / The Regent / The Necrobinder / The Defect，与 `characters.json` 一致）、关联键 `TOUHOUANCIENTS-TRANSCRIBE_REWARD`（gameplay_ui）中英一致。

jpn 与 eng 保持一致（旧工作流下以英文填充，现改为独立日语翻译）。

---

## 增量更新（2026-10-03，至高之梦 flavor 重译）

zhs flavor 改为 `[red]“……离·开·我·的·领·域。”[/red]`（说话者为 The Architect，用「·」逐字分隔强化威压感）。

| 字段 | 中文原文 | English |
|------|---------|---------|
| `.flavor` | [red]“……离·开·我·的·领·域。”[/red] | `[red]"...LEAVE. MY. DOMAIN."[/red]` |

- 中文用「·」逐字分隔表示强调；英文按用户要求**用大写表示强调**，并用句号切分单词以还原一字一顿的威压感。
- 保留 `[red]` 包裹、引号（`“ ”` → 转义直引号 `\"`）与开头的省略号。

jpn 与 eng 保持一致（旧工作流下以英文填充，现改为独立日语翻译）。

---

## 增量更新（2026-10-06，猯藏 / 哆来咪新增遗物 + 梦境 flavor 补全）

基准提交 `8b336bfa`（`i18n: 更新本地化文本`）之后新增的四件遗物，以及两条新补写的梦境 flavor。

### 亡灵雷云 `GHOST_THUNDER_CLOUD`（猯藏）

**zhs 原文**
- `.description`: `在你的回合开始时，如果你上回合受到过来自敌人的伤害，获得{Energy:energyIcons()}、抽[blue]{Cards}[/blue]张牌并在本回合获得[blue]{Strength}[/blue]点[gold]力量[/gold]。`
- `.flavor`: `哔哩哔哩~`

| 字段 | 翻译 |
|------|------|
| `.title` | `Ghost Thundercloud` |
| `.description` | `At the start of your turn, if you took damage from an enemy last turn, gain {Energy:energyIcons()}, draw [blue]{Cards}[/blue] cards, and gain [blue]{Strength}[/blue] [gold]Strength[/gold] this turn.` |
| `.flavor` | `Bzzt bzzt~` |

> 无「拾起时」句，按项目规则省略 `.eventDescription`。临时力量由 `GhostThunderCloudStrengthPower`（`TouhouAncientTemporaryStrengthPower`）承载，故译作 `this turn`。
> flavor 的「哔哩哔哩」为电流拟声词（非视频网站梗），英文取 `Bzzt bzzt~`；同源的「哔哩电池」已译 `Zap Battery`。

### 回音话筒 `ECHO_MICROPHONE`（猯藏）

**zhs 原文**
- `.description`: `拾起时，选择至多[blue]{Cards}[/blue]张牌，为它们[gold]附魔[/gold]：[purple]{EnchantmentName}[/purple]。`
- `.eventDescription`: `选择至多[blue]{Cards}[/blue]张牌，为它们[gold]附魔[/gold]：[purple]{EnchantmentName}[/purple]。`
- `.flavor`: `""`（留空）

| 字段 | 翻译 |
|------|------|
| `.title` | `Echo Microphone` |
| `.description` | `Upon pickup, choose up to [blue]{Cards}[/blue] cards and [gold]enchant[/gold] them with [purple]{EnchantmentName}[/purple].` |
| `.eventDescription` | `Choose up to [blue]{Cards}[/blue] cards and [gold]enchant[/gold] them with [purple]{EnchantmentName}[/purple].` |
| `.flavor` | `""`（留空） |

> 「选择至多 N 张」沿用项目既有句式 `choose up to [blue]{N}[/blue] cards`（`GHOST_FAN` / `CARROT_NECKLACE`）；`{Cards}` 对应源码 `CardsVar(3)`。
> 选择界面提示复用原版 `CardSelectorPrefs.EnchantSelectionPrompt`，项目无需额外键。
> 附魔名 `{EnchantmentName}` 由 `StringVar` 传入 `ModelDb.Enchantment<Echo>().Title`。

### 流星之梦 `METEOR_DREAM`（哆来咪）

**zhs 原文**
- `.description`: `拾起时，随机标记[blue]{Combats}[/blue]处战斗，这些战斗额外掉落一件随机遗物奖励。`
- `.eventDescription`: `随机标记[blue]{Combats}[/blue]处战斗，这些战斗额外掉落一件随机遗物奖励。`
- `.flavor`: `“嘿嘿，那个能让人做清醒梦的眼罩是不是真的？如果是的话麻烦之后回去为我也准备一份Da☆Ze！”`

| 字段 | 翻译 |
|------|------|
| `.title` | `Meteor Dream` |
| `.description` | `Upon pickup, mark [blue]{Combats}[/blue] random combats. Those combats drop an additional random [gold]Relic[/gold] reward.` |
| `.eventDescription` | `Mark [blue]{Combats}[/blue] random combats. Those combats drop an additional random [gold]Relic[/gold] reward.` |
| `.flavor` | `"Heheh, is that eye mask that lets you have lucid dreams for real? If it is, then do me a favor and get one ready for me too when you go back Da☆Ze!"` |

> 标记句照抄原版「皮草大衣」`FUR_COAT.description`：`Upon pickup, mark [blue]{Combats}[/blue] random combats.`；`{Combats}` 对应源码 `DynamicVar("Combats", 4m)`。
> **2026-10-06 重译 flavor**：zhs 由哆来咪口吻改为魔理沙向哆来咪索要清醒梦眼罩，译文随之重写（旧译 `"Heheh, haven't you seen enough of my dreams in Gensokyo? Take as much as you like."` 作废）。
> 「Da☆Ze」沿用项目既有魔理沙口癖译法，不译不拆（`LOVE_COLOR_FLASHLIGHT` / `MASTER_SPARK` / `KIRISAME_MARISA_ANCIENT`）。
> 「眼罩」原版与项目均无既有术语，按字面取 `eye mask`；「做清醒梦」取 `have lucid dreams`（对应「清醒梦」lucid dream 通称）。

### 乐园之梦 `PARADISE_DREAM`（哆来咪）

**zhs 原文**
- `.description`: `拾起时，将一张[gold]妖怪治退[/gold]加入你的[gold]牌组[/gold]。击败第一幕的[gold]Boss[/gold]后，将此牌从你的[gold]牌组[/gold]中移除，其每有[blue]1[/blue]点伤害就获得[blue]{Gold}[/blue][gold]金币[/gold]。`
- `.eventDescription`: `将一张[gold]妖怪治退[/gold]加入你的[gold]牌组[/gold]。击败第一幕的[gold]Boss[/gold]后，将此牌从你的[gold]牌组[/gold]中移除，其每有[blue]1[/blue]点伤害就获得[blue]{Gold}[/blue][gold]金币[/gold]。`
- `.flavor`: `“喂喂，我说，就算是在梦里，让我的[gold]赛钱箱[/gold]塞满钱一回行不行？拜托！”`

| 字段 | 翻译 |
|------|------|
| `.title` | `Paradise Dream` |
| `.description` | `Upon pickup, add a [gold]Youkai Extermination[/gold] to your [gold]Deck[/gold]. After defeating the Act 1 [gold]Boss[/gold], remove it from your [gold]Deck[/gold] and gain [blue]{Gold}[/blue] [gold]Gold[/gold] for each [blue]1[/blue] damage it has.` |
| `.eventDescription` | `Add a [gold]Youkai Extermination[/gold] to your [gold]Deck[/gold]. After defeating the Act 1 [gold]Boss[/gold], remove it from your [gold]Deck[/gold] and gain [blue]{Gold}[/blue] [gold]Gold[/gold] for each [blue]1[/blue] damage it has.` |
| `.flavor` | `"Hey, hey, I'm saying—even in a dream, can't you fill my [gold]Offerings Box[/gold] with money just once? Please!"` |

> 卡名 `妖怪治退` 译 `Youkai Extermination`（东方「妖怪退治」），必须与 `cards.json` 的 `YOUKAI_EXTERMINATION.title` 完全一致（两处均引用同一字符串）。
> `Act 1 Boss` 取原版 `LAVA_ROCK.description`（`The Act 1 Boss drops ...`）；源码按 `CurrentActIndex != 0` 判定第一幕。

### 补写的两条 flavor

| 键名 | 中文原文 | English |
|------|---------|---------|
| `WIND_PRIESTESS_DREAM.flavor` | “哇哦！搞什么啊！在梦里推销东西也太犯规了吧！带我一个啊！” | `"Whoa! What the heck! Pushing your wares in a dream is way too unfair! Let me in on it!"` |
| `BOUNDARY_DREAM.flavor` | “呵呵，梦之支配者……幻想乡和先子星的未来这一次还请拜托你的[sine]干涉[/sine]了……” | `"Heheh, Dream Manager... I'll leave the future of Gensokyo and Preon to your [sine]intervention[/sine] this time..."` |

> 两条 zhs 原为空串（上一轮增量记为「用户未给」），本次补齐。「梦之支配者」沿用既有称呼 `Dream Manager`；`[sine]` 标记与引号（`“ ”` → 转义直引号）原样保留。

jpn 与 eng 保持一致（旧工作流下以英文填充，现改为独立日语翻译）。





---

## 增量更新（基准提交 db32c0f 之后）

### 亡灵雷云 `GHOST_THUNDER_CLOUD`（描述补「未被格挡的」）

zhs 追加「未被格挡的」，eng/jpn 跟进。

| 字段 | 翻译 |
|------|------|
| `.description` | `At the start of your turn, if you took unblocked damage from an enemy last turn, gain {Energy:energyIcons()}, draw [blue]{Cards}[/blue] cards, and gain [blue]{Strength}[/blue] [gold]Strength[/gold] this turn.` |

> 「未被格挡的伤害」沿用原版 `unblocked damage` 表述（`ENVENOM` / `THE_GAMBIT` / `PAINFUL_STABS_POWER` 等）。

### 回音话筒 → 回音喇叭 `ECHO_MICROPHONE`（标题变更）

| 字段 | 翻译 |
|------|------|
| `.title` | `Echo Microphone` |

> **2026-10-08 校准**：zhs 标题由「回音话筒」改为「回音喇叭」，英文仍保留 `Echo Microphone`（`Echo` 附魔名一致）。

---

## 增量更新（2026-10-09，纳兹琳灵摆新增「失物招领」hover tip）

`DowsingRod.ExtraHoverTips` 新增一条记录列表提示（写法沿用 `BRAIN_IN_A_VAT` 的 `.forgetTitle` / `.forgetNothing` / `.forget` 三键结构），原有的「寻宝」休息处提示保留在其前。

---

## 万宝槌 `MAGIC_MALLET`（flavor 重译，2026-10-29）

zhs flavor 已改为短句诗体，eng / jpn 按新原文重译并要求对仗；旧的描述性 flavor（`A treasure of the Oni, held by the ruler of Shining Needle Castle.` / `小人城主が持つ、鬼の秘宝。`）作废。

### 中文原文
```json
"TOUHOUANCIENTS-MAGIC_MALLET.flavor": "遥遥梦间国 乾坤倾覆 万宝锤落 铿锵涌星火"
```

### 翻译
| 语言 | 字段 | 翻译 |
|------|------|------|
| eng | `.flavor` | `Far-off dreamland, heaven and earth overturned. Miracle Mallet falls, sparks of starlight gush forth.` |
| jpn | `.flavor` | `遥けき夢の国に天地は覆り、落つる万宝槌に星火は湧く。` |

### 说明
- 原文为 5/4/4/5 的短句诗体，译文按两组对句处理：eng 的 `Far-off dreamland` / `Miracle Mallet`、`heaven and earth` / `sparks of starlight`、`overturned` / `gush forth`；jpn 的「～に～は…」句式（`遥けき夢の国に` / `落つる万宝槌に`、`天地は覆り` / `星火は湧く`）。
- 万宝槌沿用原版日文写法 `万宝槌`（即「打ち出の小槌」的汉名）；英文 `Miracle Mallet` 与遗物 `.title` 的 `Miracle Mallet` 呼应。
- 译文均为单行，未使用 `\n` 换行。

| 键名 | 中文原文 | English |
|------|---------|---------|
| `.recordTitle` | 失物招领 | `Lost and Found` |
| `.recordNothing` | 你还没有记录任何卡牌。 | `You haven't recorded any cards yet.` |
| `.record` | 已记录的卡牌：\n{Cards:list:{}`\|`\n} | `Recorded cards:\n{Cards:list:{}`\|`\n}` |

jpn 与 eng 保持一致（旧工作流下以英文填充，现改为独立日语翻译）。

---

## 增量更新（2026-10-12，妖魔图鉴新增「人妖名鉴」hover tip）

`YokaiBestiary.ExtraHoverTips` 新增一条记录列表提示，显示本局已入册的怪物名（怪物名走 `MonsterModel.L10NMonsterLookup("{Id.Entry}.name")`，与 `MonsterModel.Title` 同一实现）。

| 键名 | 中文原文 | English |
|------|---------|---------|
| `.recordTitle` | 人妖名鉴 | `Human-Yokai Register` |
| `.record` | 已记录的怪物：\n{Monsters:list:{}`\|`\n} | `Recorded monsters:\n{Monsters:list:{}`\|`\n}` |

jpn 与 eng 保持一致（旧工作流下以英文填充，现改为独立日语翻译）。

**行为变更（同批）**：三个遗物的空态 hover tip 全部取消 —— 没有记录时整条提示不出现。

- `YokaiBestiary`（妖魔图鉴）：`recorded.Count == 0` → 返回空列表
- `BrainInAVat`（缸中之脑）：`!HasBlockedCard` → 返回空列表
- `DowsingRod`（寻龙尺）：`_storedCards.Count == 0` → 只保留原有的「寻宝」休息处提示

**副作用**：`TOUHOUANCIENTS-BRAIN_IN_A_VAT.forgetNothing` 与 `TOUHOUANCIENTS-DOWSING_ROD.recordNothing` 两个键现已无代码引用（三语文件里仍保留，未删除）。

---

## 增量更新（基准提交 ec95c32 之后，2026-10-12，稗田阿求 16 件遗物）

阿求遗物池（`HiedaNoAkyuuAncient.MainPool`）共 16 件，本轮全部补齐 eng/jpn。

| 键名（去前缀 `TOUHOUANCIENTS-`） | 中文标题 | English |
|---|---|---|
| `MIARE_BRUSH` | 御阿礼·笔 | `Miare Brush` |
| `MIARE_INK` | 御阿礼·墨 | `Miare Ink` |
| `MIARE_PAPER` | 御阿礼·纸 | `Miare Paper` |
| `MIARE_INKSTONE` | 御阿礼·砚 | `Miare Inkstone` |
| `YOUGAKUDAN_COLLECTION` | 幺乐藏品 | `Yougakudan Collection` |
| `READING_GLASSES` | 老花镜 | `Reading Glasses` |
| `YOKAI_BESTIARY` | 妖魔图鉴 | `Yokai Bestiary` |
| `CALMING_TEA` | 宁神红茶 | `Calming Tea` |
| `DETECTIVE_MANUSCRIPT` | 侦探小说手稿 | `Detective Novel Manuscript` |
| `SIGNED_SHIKISHI` | 签名色纸 | `Signed Shikishi` |
| `CAMELLIA_HAIRPIN` | 山茶花发饰 | `Camellia Hairpin` |
| `HARDCOVER_BINDING` | 精装封皮 | `Hardcover Binding` |
| `SAKURA_COMB` | 樱色发梳 | `Sakura Comb` |
| `ANCIENT_SPECIMEN` | 古代标本 | `Ancient Specimen` |
| `BLANK_ROSTER` | 空白名册 | `Blank Roster` |
| `BELL_BOOKMARK` | 铃铛书签 | `Bell Bookmark` |

### 描述原文与译文

| 键名 | 中文原文 | English |
|------|---------|---------|
| `MIARE_BRUSH.description` | 接下来的[blue]{Combats}[/blue]场战斗额外掉落[blue]1[/blue]组[gold]卡牌奖励[/gold]。 | `For the next [blue]{Combats}[/blue] combats, gain [blue]1[/blue] additional [gold]Card Reward[/gold].` |
| `MIARE_INK.description` | 拾起时，为你[gold]牌组[/gold]中所有除[gold]打击[/gold]与[gold]防御[/gold]以外的[gold]初始牌[/gold][gold]附魔[/gold]：[purple]{EnchantmentName}[/purple]。 | `Upon pickup, [gold]Enchant[/gold] all [gold]Starter[/gold] cards in your [gold]Deck[/gold] other than [gold]Strike[/gold] and [gold]Defend[/gold] with [purple]{EnchantmentName}[/purple].` |
| `MIARE_INK.eventDescription` | 为你[gold]牌组[/gold]中所有除[gold]打击[/gold]与[gold]防御[/gold]以外的[gold]初始牌[/gold][gold]附魔[/gold]：[purple]{EnchantmentName}[/purple]。 | `[gold]Enchant[/gold] all [gold]Starter[/gold] cards in your [gold]Deck[/gold] other than [gold]Strike[/gold] and [gold]Defend[/gold] with [purple]{EnchantmentName}[/purple].` |
| `MIARE_PAPER.description` | 拾起时，获得[blue]1[/blue]组[green]升级过[/green]的[gold]卡牌奖励[/gold]。 | `Upon pickup, gain [blue]1[/blue] [green]Upgraded[/green] [gold]Card Reward[/gold].` |
| `MIARE_PAPER.eventDescription` | 获得[blue]1[/blue]组[green]升级过[/green]的[gold]卡牌奖励[/gold]。 | `Gain [blue]1[/blue] [green]Upgraded[/green] [gold]Card Reward[/gold].` |
| `MIARE_INKSTONE.description` | 拾起时，从[blue]3[/blue]张[gold]能力牌[/gold]中选择[blue]1[/blue]张加入你的[gold]牌组[/gold]。 | `Upon pickup, choose [blue]1[/blue] of [blue]3[/blue] [gold]Power[/gold] cards to add to your [gold]Deck[/gold].` |
| `MIARE_INKSTONE.eventDescription` | 从[blue]3[/blue]张[gold]能力牌[/gold]中选择[blue]1[/blue]张加入你的[gold]牌组[/gold]。 | `Choose [blue]1[/blue] of [blue]3[/blue] [gold]Power[/gold] cards to add to your [gold]Deck[/gold].` |
| `YOUGAKUDAN_COLLECTION.description` | 拾起时，将随机一张[purple]上一场游戏[/purple]的非初始卡牌加入你的[gold]牌组[/gold]。 | `Upon pickup, add a random non-Basic card from [purple]your previous run[/purple] to your [gold]Deck[/gold].` |
| `YOUGAKUDAN_COLLECTION.eventDescription` | 将随机一张[purple]上一场游戏[/purple]的非初始卡牌加入你的[gold]牌组[/gold]。 | `Add a random non-Basic card from [purple]your previous run[/purple] to your [gold]Deck[/gold].` |
| `READING_GLASSES.description` | 拾起时，将一张[gold]迷之树叶[/gold]加入你的[gold]牌组[/gold]。每当你将一张牌加入你的[gold]牌组[/gold]时，此牌将[purple]伪装[/purple]为那张牌。 | `Upon pickup, add a [gold]Mysterious Leaf[/gold] to your [gold]Deck[/gold]. Whenever you add a card to your [gold]Deck[/gold], it becomes a [purple]Disguise[/purple] of that card.` |
| `READING_GLASSES.eventDescription` | 将一张[gold]迷之树叶[/gold]加入你的[gold]牌组[/gold]。每当你将一张牌加入你的[gold]牌组[/gold]时，此牌将[purple]伪装[/purple]为那张牌。 | `Add a [gold]Mysterious Leaf[/gold] to your [gold]Deck[/gold]. Whenever you add a card to your [gold]Deck[/gold], it becomes a [purple]Disguise[/purple] of that card.` |
| `YOKAI_BESTIARY.description` | 每当你遇到敌人时，记录其名称。再次遇到的名称存在于记录中的敌人将只有[blue]1[/blue]点生命值。 | `Whenever you encounter an enemy, record its name. Enemies you encounter again whose names are recorded have only [blue]1[/blue] HP.` |
| `CALMING_TEA.description` | 回合结束时，若你处于负面状态，获得[blue]{Block}[/blue]点[gold]格挡[/gold]。 | `At the end of your turn, if you are affected by a debuff, gain [blue]{Block}[/blue] [gold]Block[/gold].` |
| `DETECTIVE_MANUSCRIPT.description` | 在[gold]?[/gold]房间中，阻止你第一次受到的生命值损伤。 | `In [gold]?[/gold] rooms, prevent the first time you would lose HP.` |
| `SIGNED_SHIKISHI.description` | 每次卡牌奖励中，都会有随机一张牌被[gold]附魔[/gold]：[purple]{EnchantmentName}[/purple]。你可以在[gold]休息处[/gold][pink]签售[/pink]。 | `A random card in each card reward is [gold]Enchanted[/gold] with [purple]{EnchantmentName}[/purple]. You may hold a [pink]Signing Session[/pink] at [gold]Rest Sites[/gold].` |
| `CAMELLIA_HAIRPIN.description` | 每当你在[gold]休息处[/gold]休息时，你可以[gold]变化[/gold]一张牌。 | `Whenever you rest at a [gold]Rest Site[/gold], you may [gold]Transform[/gold] a card.` |
| `HARDCOVER_BINDING.description` | 你在非战斗房间中获得的卡牌将自动[green]升级[/green]。 | `Cards you obtain in non-combat rooms are automatically [green]Upgraded[/green].` |
| `SAKURA_COMB.description` | 每当你进入[gold]休息处[/gold]或遇到[gold]先古之民[/gold]时，获得[blue]{MaxHp}[/blue]点[gold]最大生命[/gold]，然后将一张[red]阎罗之罪罚[/red]加入你的[gold]牌组[/gold]。 | `Whenever you enter a [gold]Rest Site[/gold] or encounter an [gold]Ancient[/gold], gain [blue]{MaxHp}[/blue] [gold]Max HP[/gold], then add a [red]Yama's Punishment[/red] to your [gold]Deck[/gold].` |
| `ANCIENT_SPECIMEN.description` | [gold]精英[/gold]敌人的生命值减少[blue]{Percent}%[/blue]。 | `[gold]Elite[/gold] enemies have [blue]{Percent}%[/blue] less HP.` |
| `BLANK_ROSTER.description` | 拾起时，随机获得[blue]{Count}[/blue]件[gold]稗田阿求遗物[/gold]，将一张[red]积劳成疾[/red]加入你的[gold]牌组[/gold]。 | `Upon pickup, gain [blue]{Count}[/blue] random [gold]Hieda no Akyuu {Count:plural:relic|relics}[/gold]. Add a [red]Overwork[/red] to your [gold]Deck[/gold].` |
| `BLANK_ROSTER.eventDescription` | 随机获得[blue]{Count}[/blue]件[gold]稗田阿求遗物[/gold]，将一张[red]积劳成疾[/red]加入你的[gold]牌组[/gold]。 | `Gain [blue]{Count}[/blue] random [gold]Hieda no Akyuu {Count:plural:relic|relics}[/gold]. Add a [red]Overwork[/red] to your [gold]Deck[/gold].` |
| `BELL_BOOKMARK.description` | 在第一幕，[gold]卡牌奖励[/gold]额外增加一张[gold]无色牌[/gold]，且[gold]?[/gold]房间出现怪物的概率大幅提升。 | `In Act 1, [gold]Card Rewards[/gold] contain an additional [gold]Colorless[/gold] card, and the chance of encountering a monster in [gold]?[/gold] rooms is greatly increased.` |

### 备注（原版句式来源）
- `拾起时，…` → `Upon pickup, ...`（原版 `LEAD_PAPERWEIGHT` / `NUTRITIOUS_SOUP`）。
- `初始牌` → `[gold]Starter[/gold]`，与既有 `REBELLION_HORN`（反叛号角）译法一致；`打击/防御` → `[gold]Strike[/gold]` / `[gold]Defend[/gold]`（原版 `GHOST_SEED` / `PAELS_CLAW`）。
- `非初始卡牌` → `non-Basic card`，与既有 `PIONEER_DREAM`（拓荒之梦）同句完全一致（两键中文原文相同）。
- `卡牌奖励` → `[gold]Card Reward[/gold]`（既有 `DOWSING_ROD`）；`额外掉落` → `additional`（原版 `PRAYER_WHEEL` / `WHITE_STAR`）。
- `负面状态` → `a debuff`（原版 `UNSETTLING_LAMP` / `ARTIFACT_POWER`）；`给予自身…` → `apply … to yourself`（原版 `NEUROSURGE`）。
- `处于攻击意图` → `intents to Attack`（既有 `DREAM_SEAL`）。
- `[gold]?[/gold]房间` → `[gold]?[/gold] rooms`（原版 `JUZU_BRACELET` 句式；半角 `?` + `[gold]` 包裹，zhs 亦统一为半角）。
- `御阿礼` → `Miare`；`幺乐藏品` → `Yougakudan Collection`（用户确认）；`积劳成疾` → `Overwork`（用户确认）。
- 卡名互引：`[gold]迷之树叶[/gold]` = `Mysterious Leaf`、`[red]阎罗之罪罚[/red]` = `Yama's Punishment`、`[red]积劳成疾[/red]` = `Overwork`，须与 `cards.json` 卡名逐字一致。
- `稗田阿求遗物` → `[gold]Hieda no Akyuu {Count:plural:relic|relics}[/gold]`，句式仿既有 `CHAOS_DREAM`（混沌之梦）。
- jpn 与 eng 一致（旧工作流下以英文填充，现改为独立日语翻译）。

---

## 增量更新（2026-10-13，稗田阿求新增「调理药膳」与配套药水「分装药膳」）

**键名**: `TOUHOUANCIENTS-MEDICINAL_CUISINE`（`relics.json`）、`TOUHOUANCIENTS-PORTIONED_MEDICINAL_CUISINE_POTION`（`potions.json`）

### 中文原文
```json
"TOUHOUANCIENTS-MEDICINAL_CUISINE.title": "调理药膳",
"TOUHOUANCIENTS-MEDICINAL_CUISINE.description": "拾起时，获得[blue]{Potions}[/blue]瓶[gold]分装药膳[/gold]。",
"TOUHOUANCIENTS-MEDICINAL_CUISINE.flavor": "",

"TOUHOUANCIENTS-PORTIONED_MEDICINAL_CUISINE_POTION.title": "分装药膳",
"TOUHOUANCIENTS-PORTIONED_MEDICINAL_CUISINE_POTION.description": "回复你最大生命值的[blue]{HealPercent}%[/blue]。战斗结束时，若此药水仍在你的[gold]药水栏位[/gold]中，你回复[blue]{CombatEndHeal}[/blue]点生命值。",
"TOUHOUANCIENTS-PORTIONED_MEDICINAL_CUISINE_POTION.flavor": ""
```

### 英文翻译
| 字段 | 翻译 |
|------|------|
| `MEDICINAL_CUISINE.title` | `Medicinal Cuisine` |
| `MEDICINAL_CUISINE.description` | `Upon pickup, gain [blue]{Potions}[/blue] [gold]Portioned Medicinal Cuisine[/gold].` |
| `PORTIONED_MEDICINAL_CUISINE_POTION.title` | `Portioned Medicinal Cuisine` |
| `PORTIONED_MEDICINAL_CUISINE_POTION.description` | `Heal for [blue]{HealPercent}%[/blue] of your [gold]Max HP[/gold]. At the end of combat, if this potion is still in your [gold]Potion Slots[/gold], heal [blue]{CombatEndHeal}[/blue] HP.` |

### 备注（原版句式来源）
- 遗物 `description` 与 `eventDescription` 逐字相同 → 按规范省略 `.eventDescription`。
- 两条 flavor 均为空（阿求池其余 16 件遗物同样为空）。
- `拾起时，…` → `Upon pickup, ...`（原版 `LEAD_PAPERWEIGHT` / `NUTRITIOUS_SOUP`）。
- `回复你最大生命值的X%` → `Heal for X% of your Max HP`，句式取自原版 `BLOOD_POTION`，但数值标记改用本 Mod 规范的 `[blue]`（`BLOOD_POTION` 原文用 `[green]`）。
- 药水名引用色取 `[gold]`，与 `NIDOMITEI_SPECIAL_BLEND`（`[gold]超ZUN啤酒[/gold]`）一致；`CHILDHOOD_BAG` 的 `[purple]` 写法不采用。
- `药水栏位` → `[gold]Potion Slots[/gold]`（术语表）；`最大生命` → `[gold]Max HP[/gold]`。
- 药水名 `分装药膳` → `Portioned Medicinal Cuisine`（用户确认）；遗物名 `调理药膳` → `Medicinal Cuisine`（用户确认）。
- jpn 与 eng 一致（旧工作流下以英文填充，现改为独立日语翻译）。

---

## 增量更新（2026-10-14，药水「分装药膳」改名「养生汤」）

**键名**: `TOUHOUANCIENTS-PORTIONED_MEDICINAL_CUISINE_POTION`（`potions.json`）、`TOUHOUANCIENTS-MEDICINAL_CUISINE`（`relics.json`，仅引用名）

| 键名 | 改前 | 改后 |
|------|------|------|
| `PORTIONED_MEDICINAL_CUISINE_POTION.title` | `Portioned Medicinal Cuisine` | `Wellness Soup` |
| `MEDICINAL_CUISINE.description` 中的药水名引用 | `[gold]Portioned Medicinal Cuisine[/gold]` | `[gold]Wellness Soup[/gold]` |

### 备注
- zhs 侧药水名由「分装药膳」改为「养生汤」（`zhs/potions.json`、`zhs/relics.json` 描述引用同步），英文名 **`Wellness Soup`**（用户确认）。
- 药水 `description` 正文、遗物 `title` / `flavor` 未变，未改动。
- 参照源：原版 `NUTRITIOUS_SOUP` = `Nutritious Soup`、`NUTRITIOUS_OYSTER` = `Nutritious Oyster`；本次按用户指定改用 `Wellness Soup`。
- jpn 与 eng 一致（旧工作流下以英文填充，现改为独立日语翻译）。

---

## 增量更新（2026-10-14，百鬼夜行机制术语统一为「收录」）

zhs 侧将机制唯一称谓统一为「收录」（原先散落的「记录」写法全部改掉），eng/jpn 的 `record` 系列随之对齐为 `transcribe` 系列。

| 键名 | 改前 | 改后 |
|------|------|------|
| `zhs` `...SCROLL.transcribeDescription` | …所有[gold]百鬼夜行[/gold]的**记录**中，若已存在该角色的**记录**则替换原先的**记录**牌。 | …所有[gold]百鬼夜行[/gold]的**收录**中，若已存在该角色的**收录**则替换原先的**收录**牌。 |
| `zhs` `...SCROLL.transcribedTitle` | 收录记录 | 收录 |
| `zhs` `...SCROLL.transcribedDescriptionEmpty` | …还没有任何牌被**记录**在… | …还没有任何牌被**收录**在… |
| `eng/jpn` `...SCROLL.transcribeDescription` | …added to the **record** of every …；If a **record** … replaces the previously **recorded** card. | …added to the **transcription** of every …；If a **transcription** … replaces the previously **transcribed** card. |
| `eng/jpn` `...SCROLL.transcribedDescriptionEmpty` | No cards … have been **recorded** in … | No cards … have been **transcribed** into … |
| `eng/jpn` `HYAKKI_YAGYO.description`（cards.json） | Play {Cards} random **recorded** cards, then remove them from the **record** for this combat.\nOnce all **records** are removed, … | Play {Cards} random **transcribed** cards, then remove them from the **transcription** for this combat.\nOnce the **transcription is emptied**, … |

### 备注
- 词性对应：动词 **Transcribe**、收录池名词 **transcription**、收录的牌 **transcribed**（用户选定方案 A）。
- `transcribedTitle` 的 `Transcribed Cards` 本来就是 `transcribed`，无需改动。
- 未改动：`...SCROLL.description`、`...SCROLL.transcribeTitle`、`...SCROLL.transcribedDescription`、`HYAKKI_YAGYO.title`、`TRANSCRIBE_REWARD`（gameplay_ui）。
- `DOWSING_ROD.*`（纳兹琳灵摆的「记录」）是另一套机制，保留原 `record` 系列不动。
- jpn 与 eng 一致（旧工作流下以英文填充，现改为独立日语翻译）。

---

## 增量更新（2026-10-15，回音喇叭只附魔耗能不为 X 的牌）

`Echo.CanEnchant` 拒绝 `EnergyCost.CostsX`。附魔 `TOUHOUANCIENTS-ECHO` 的描述未改。遗物描述补上选牌限制。

| 字段 | 翻译 |
|------|------|
| `.description` | `Upon pickup, choose up to [blue]{Cards}[/blue] non-X-cost cards and [gold]enchant[/gold] them with [purple]{EnchantmentName}[/purple].` |
| `.eventDescription` | `Choose up to [blue]{Cards}[/blue] non-X-cost cards and [gold]enchant[/gold] them with [purple]{EnchantmentName}[/purple].` |

> 「不为X」沿用本项目 `PURE_GOLD_BRACELET` 已有译法 `non-X-cost`。辉星 X 不在限制内。
> 旧工作流下 jpn 与 eng 一致（现改为独立日语翻译）。

---

## 增量更新（2026-10-15，药水「养生汤」改名「养生补品」）

**键名**: `TOUHOUANCIENTS-PORTIONED_MEDICINAL_CUISINE_POTION`（`potions.json`）、`TOUHOUANCIENTS-MEDICINAL_CUISINE`（`relics.json`，引用名）、`TOUHOUANCIENTS-HEALTH_CONSCIOUS`（`badges.json`，引用名）

| 键名 | 改前 | 改后 |
|------|------|------|
| `PORTIONED_MEDICINAL_CUISINE_POTION.title`（zhs） | 养生汤 | 养生补品 |
| `PORTIONED_MEDICINAL_CUISINE_POTION.title`（eng/jpn） | `Wellness Soup` | `Wellness Tonic` |
| `MEDICINAL_CUISINE.description` 引用（zhs） | `[gold]养生汤[/gold]` | `[gold]养生补品[/gold]` |
| `MEDICINAL_CUISINE.description` 引用（eng/jpn） | `[gold]Wellness Soup[/gold]` | `[gold]Wellness Tonic[/gold]` |
| `HEALTH_CONSCIOUS.description` 引用（zhs） | `[gold]养生汤[/gold]` | `[gold]养生补品[/gold]` |

### 备注
- 药水名称已不再是「汤」，故英文由 `Wellness Soup` 改为 **`Wellness Tonic`**（用户确认，保留 `Wellness` 基底）；术语表「十九」节同步。
- 药水 `description` / `flavor`、遗物 `title`（`调理药膳` / `Medicinal Cuisine`）未变，未改动。
- `HealthConscious.cs` / `HealthConsciousTracker.cs` 的中文注释同步改名。
- `eng/jpn` 的 `badges.json` 尚无 `HEALTH_CONSCIOUS` 条目（既有缺口，本次未补）。
- jpn 与 eng 一致（旧工作流下以英文填充，现改为独立日语翻译）。

---

## 增量更新（2026-10-15，药水「养生补品」改名「养生药汤」）

**键名**: `TOUHOUANCIENTS-PORTIONED_MEDICINAL_CUISINE_POTION`（`potions.json`）、`TOUHOUANCIENTS-MEDICINAL_CUISINE`（`relics.json`，引用名）、`TOUHOUANCIENTS-HEALTH_CONSCIOUS`（`badges.json`，引用名）

| 键名 | 改前 | 改后 |
|------|------|------|
| `PORTIONED_MEDICINAL_CUISINE_POTION.title`（zhs） | 养生补品 | 养生药汤 |
| `MEDICINAL_CUISINE.description` 引用（zhs） | `[gold]养生补品[/gold]` | `[gold]养生药汤[/gold]` |
| `HEALTH_CONSCIOUS.description` 引用（zhs） | `[gold]养生补品[/gold]` | `[gold]养生药汤[/gold]` |

### 备注
- **本次仅改 zhs**：英文名 `Wellness Tonic` 不变（`tonic` 兼指补药/汤药，用户确认），故 `eng/jpn` 的 `potions.json` / `relics.json` 无需改动。
- 药水 `description` / `flavor`、遗物 `title`（`调理药膳` / `Medicinal Cuisine`）未变，未改动。
- `HealthConscious.cs` / `HealthConsciousTracker.cs` 的中文注释同步改名。
- jpn 与 eng 一致（旧工作流下以英文填充，现改为独立日语翻译）。

---

## 增量更新（2026-10-15，无穷无尽的愤怒补 `eventDescription`）

**键名**: `TOUHOUANCIENTS-WUQIONGWUJINDEFENNU.eventDescription`（`relics.json`）

事件描述在 `SetupForPlayer` 阶段由 `StringVar AngryCard` 填入当前人数对应的牌名（多人「群情激愤」/ 单人「愤怒」），未填值时（图鉴、控制台枚举）走 `cond:` 兜底分支。

| 字段 | 翻译 |
|------|------|
| `.eventDescription` | `At the start of your turn, add a {AngryCard.StringValue:cond:[gold]{AngryCard}[/gold]\|[gold]Outrage[/gold] (multiplayer)/[gold]Anger[/gold] (singleplayer)} with a random [gold]Enchantment[/gold] to your [gold]Hand[/gold].` |

### 说明
- 该键为此前遗漏（`eng/jpn` 当初只补了 `.title` / `.description` / `.flavor`），本次随翻译一并补齐。
- `{X.StringValue:cond:A|B}` 写法沿用仓库既有 `IRIDESCENT_DREAM` / `BOTTLED_GALAXY`；A 分支内嵌 `{AngryCard}` 变量。
- 兜底分支的牌名与 `(multiplayer)` / `(singleplayer)` 沿用 `.description` 既有写法（`Outrage` / `Anger`，源自原版 `ftues.json`）。
- jpn 与 eng 一致（旧工作流下以英文填充，现改为独立日语翻译）。

---

## 增量更新（2026-10-26，阿加莎·克里斯Q侦探集）

手稿 + 小说集拾起时合体（移除对方、把自身替换为本遗物）而来的彩蛋遗物，只进 `EventRelicPool`，不出现在任何先古之民的选项列表。

**键名**: `TOUHOUANCIENTS-AGATHA_CHRIS_Q_COLLECTION`

**zhs 原文**
- `.title`: `阿加莎·克里斯Q侦探集`
- `.description`: `在[gold]?[/gold]房间中，阻止你第一次受到的生命值损伤。攻击牌对意图不是攻击的敌人额外造成[blue]{Damage}[/blue]点伤害。回合结束时，场上每有一个敌人，额外最多[gold]保留[/gold][blue]{RetainCard}[/blue]张手牌。`
- `.flavor`: `""`（留空）
- `.selectionScreenPrompt`: `选择{Amount}张牌保留。`

| 字段 | 翻译 |
|------|------|
| `.title` | `Agatha Chris Q's Detective Collection` |
| `.description` | `In [gold]?[/gold] rooms, prevent the first time you would lose HP. Attacks deal [blue]{Damage}[/blue] additional damage to enemies not intending to Attack. At the end of your turn, [gold]Retain[/gold] [blue]{RetainCard}[/blue] additional card for each enemy.` |
| `.flavor` | `""`（留空） |
| `.selectionScreenPrompt` | `Choose {Amount:plural:a card|{} cards} to Retain.` |

### 说明
- 三句分别沿用 `DETECTIVE_MANUSCRIPT` / `DETECTIVE_STORY` 的既有句式；`.selectionScreenPrompt` 与 `DETECTIVE_STORY` 完全一致。
- `{Damage}` = 6、`{RetainCard}` = 1，均由 `CanonicalVars` 提供。
- 无「拾起时」句，按项目规则省略 `.eventDescription`。
- jpn 与 eng 一致（旧工作流下以英文填充，现改为独立日语翻译）。

---

## 文案修订（2026-10-26，独眼唐伞）

仅改描述措辞、不动效果，zhs 补上「首次」，与代码「同一敌人在本回合只结算一次」对齐。

**键名**: `TOUHOUANCIENTS-ONE_EYED_KARAKASA.description`

**zhs 原文（现行）**
- `.description`: `当你本回合对意图为[gold]攻击[/gold]的敌人造成的伤害总和首次高于其意图伤害总和时，令其在本回合失去[blue]{StrengthDown}[/blue]点[gold]力量[/gold]。当你[gold]斩杀[/gold][gold]力量[/gold]为负的敌人时，战斗奖励增加[green]升级[/green]一张牌的奖励。`

| 字段 | 翻译 |
|------|------|
| `.description` | `When the total damage you deal this turn to an enemy whose intent is [gold]Attack[/gold] first exceeds its total intent damage, it loses [blue]{StrengthDown}[/blue] [gold]Strength[/gold] this turn. Whenever you [gold]Fatal[/gold] an enemy with negative [gold]Strength[/gold], combat rewards gain a reward to [green]Upgrade[/green] one card.` |

### 说明
- 只插入 `first`，其余句式与 2026-07-21 版一致；`.title` / `.flavor` 未变。
- jpn 与 eng 一致（旧工作流下以英文填充，现改为独立日语翻译）。

---

## 效果与文案修订（2026-10-26，独眼唐伞·斩杀奖励）

斩杀负力量敌人的奖励由「战斗奖励中额外多一次自选升级」改为「随机升级牌组中一张牌」，文案随之改写。

**键名**: `TOUHOUANCIENTS-ONE_EYED_KARAKASA.description`

**zhs 原文（现行）**
- `.description`: `当你本回合对意图为[gold]攻击[/gold]的敌人造成的伤害总和首次高于其意图伤害总和时，令其在本回合失去[blue]{StrengthDown}[/blue]点[gold]力量[/gold]。当你[gold]斩杀[/gold][gold]力量[/gold]为负的敌人时，随机[green]升级[/green]一张牌。`

| 字段 | 翻译 |
|------|------|
| `.description` | `When the total damage you deal this turn to an enemy whose intent is [gold]Attack[/gold] first exceeds its total intent damage, it loses [blue]{StrengthDown}[/blue] [gold]Strength[/gold] this turn. Whenever you [gold]Fatal[/gold] an enemy with negative [gold]Strength[/gold], randomly [green]Upgrade[/green] one card.` |

### 说明
- 仅第二句改写：`战斗奖励增加升级一张牌的奖励` → `随机升级一张牌`，译文 `combat rewards gain a reward to Upgrade one card` → `randomly Upgrade one card`。
- 随机源用 `RunState.Rng.CombatCardGeneration`，与 `MagicBombPotion` 一致，多人各端同选牌；牌组无牌可升时不给奖励。
- jpn 与 eng 一致（旧工作流下以英文填充，现改为独立日语翻译）。

---

## 效果互换（2026-10-27，博丽灵札 ↔ 巫女蝴蝶结）

两件遗物的效果互换：博丽灵札改为「开场削力 + 阻止敌方首次获得力量」，巫女蝴蝶结改为原本属于灵札的阈值减伤。

**键名**: `TOUHOUANCIENTS-HAKUREI_AMULET` / `TOUHOUANCIENTS-MIKO_RIBBON`

### 中文原文（现行）
```json
"TOUHOUANCIENTS-MIKO_RIBBON.title": "巫女蝴蝶结",
"TOUHOUANCIENTS-MIKO_RIBBON.description": "受到不高于[blue]{Threshold}[/blue]的未被格挡伤害时，将伤害降低至[blue]1[/blue]点，并在本场战斗中减少[blue]1[/blue]触发阈值，最低降低至[blue]{MinThreshold}[/blue]。",
"TOUHOUANCIENTS-MIKO_RIBBON.flavor": "博丽巫女世世代代传承的（超巨大）蝴蝶结。",
"TOUHOUANCIENTS-HAKUREI_AMULET.description": "每场战斗开始时，所有敌人失去[blue]{StrengthLoss}[/blue]点[gold]力量[/gold]。每场战斗中，阻止每个敌人第一次尝试获得的[gold]力量[/gold]。"
```

### 英文翻译
| 字段 | 翻译 |
|------|------|
| `MIKO_RIBBON.title` | `Miko's Ribbon` |
| `MIKO_RIBBON.description` | `When you take unblocked damage no higher than [blue]{Threshold}[/blue], reduce it to [blue]1[/blue] and decrease the threshold by [blue]1[/blue] for this combat, to a minimum of [blue]{MinThreshold}[/blue].` |
| `MIKO_RIBBON.flavor` | `A (gigantic) ribbon passed down through generations of shrine maidens of Hakurei.` |
| `HAKUREI_AMULET.description` | `At the start of each combat, ALL enemies lose [blue]{StrengthLoss}[/blue] [gold]Strength[/gold]. Each combat, prevent the first [gold]Strength[/gold] each enemy tries to gain.` |

### 说明
- 阈值减伤文本从灵札原样搬到蝴蝶结；灵札改写的英文沿用 `Strength` 术语。
- `.title` / `.flavor` 随遗物名保留，不参与互换。
- jpn 与 eng 一致（旧工作流下以英文填充，现改为独立日语翻译）。

---

## flavor 补译（2026-10-30，纯狐遗物 9 条）

纯狐 8 件遗物的 `.flavor` 在 eng/jpn 中原本是空字符串占位，本次补全；另新增 `PARE_LIGHT_OF_THE_PALM.flavor`（eng/jpn 原本整条键缺失）。

| 键 | 中文 | English | 日本語 |
|------|------|---------|--------|
| `CEASELESS_RESENTMENT.flavor` | 旧仇未雪，此恨不共天。 | An old grudge unavenged—a hatred that cannot share the same sky. | 旧怨いまだ雪げず、この恨み同じ天を戴かず。 |
| `DEATH_BLACK_CROWN.flavor` | 予以汝昏黑之死亡。 | I grant thee a death of utter black. | 汝に昏黒の死を授けん。 |
| `HELL_OF_BULLETS.flavor` | 只要是活着的东西，就算是神也杀给你看。 | If it's alive, I can kill it—even a god. | 生きているのなら、神様だって殺してみせる。 |
| `ILLUSORY_PROJECTION.flavor` | 挣扎吧，在无尽的恐惧中等待末日的降临。 | Struggle on, and await the end in endless dread. | 足掻け、終わりのない恐怖の中で終末を待つのだ。 |
| `MURDEROUS_LILY.flavor` | 彼岸花开，花叶两不见。 | The spider lily blooms, yet flower and leaf never meet. | 彼岸花咲けど、花と葉は互いに見えず。 |
| `OVERFLOWING_DEFILEMENT.flavor` | 燃烧吧，让这静海成为污秽生命的地狱与乐园。 | Burn—let this silent sea become the hell and paradise of defiled life. | 燃え上がれ、この静海を穢れた命の地獄と楽園にせよ。 |
| `PRIMAL_SPIRIT.flavor` | 在万物具有名字之前就存在的纯粹之力。 | A pure power that existed before all things had names. | 万物が名を持つより前に在った、純粋なる力。 |
| `TREMBLING_FROZEN_STAR.flavor` | 「提西福涅」、「阿莱克托」、「墨盖拉」。 | "Tisiphone," "Alecto," "Megaera." | 「ティーシポネー」「アレークトー」「メガイラ」。 |
| `PARE_LIGHT_OF_THE_PALM.flavor` | 神说：“要有光。” | And God said, "Let there be light." | 神は言われた。「光あれ。」 |

### 说明
- `HELL_OF_BULLETS` 引用自《空之境界》**两仪式**的名台词「生きているのなら、神様だって殺してみせる」；英文取流传最广的 `I can kill it` 形态（保留日文 `〜てみせる` 的能力+决心双重语感）。
- `TREMBLING_FROZEN_STAR`：希腊复仇三女神，日文用通行片假名（ティーシポネー / アレークトー / メガイラ）。
- `MURDEROUS_LILY`：「彼岸花」用东方英文圈通行译法 `spider lily`，`flower and leaf never meet` 保留「花叶不相见」典故。
- `DEATH_BLACK_CROWN` / `CEASELESS_RESENTMENT`：中文带文言色彩，英文用 `thee` + 短句、日文用「汝」「〜ん」「〜ず」对应古意。
- `PARE_LIGHT_OF_THE_PALM`：日文采用日本圣经协会通行译法「神は言われた。「光あれ。」」。
- **注意**：`PARE_LIGHT_OF_THE_PALM` 在 eng/jpn 目前**只有 `.flavor`**，`.title` / `.description` 仍缺（zhs 的 `.description` 本身就是空串），且 `scripts/relics/Junko/` 下暂无对应 C# 类。后续启用该遗物前需补齐 title/description 三语。

---

## 标题补译（2026-10-30，掌上的纯光）

`PARE_LIGHT_OF_THE_PALM` 是纯狐批次的 **未完成遗物**：`scripts/relics/Junko/` 下没有对应 C# 类，zhs 的 `.description` 是空串。本次只补 `.title`，`.description` 三语均留空串。

| 字段 | 中文 | English | 日本語 |
|------|------|---------|--------|
| `.title` | 掌上的纯光 | Pure Light Upon the Palm | 掌上の純光 |
| `.description` | （空，待设计） | （空） | （空） |

### 说明
- **flavor 出典**：《圣经·创世记》1:3「神说，要有光，就有了光」。中文是和合本的简写；English 用 KJV 通引形式 `And God said, "Let there be light."`；日本語用新共同訳「神は言われた。「光あれ。」」（「あれ」为命令形，对应创世语感）。
- `.title` 日语「掌上の純光」贴符卡式命名；英文 `Upon the Palm` 保留中文「掌上」的空间感。
- 待办：拿到玩法设计后再补三语 `.description`，并新建 C# 类（`[Pool(typeof(SharedRelicPool))]`，见 `.agents` 遗物开发规则）。
---

## 增量更新（2026-10-30，妖魔图鉴新增「灵感来源」hover tip）

`YokaiBestiary.ExtraHoverTips` 现在固定追加一条彩蛋提示：标题走本地化键，描述为固定英文 `Fumo the Spire`（三语一致，不入本地化表）。

| 键名 | 中文 | English | 日本語 |
|------|------|---------|--------|
| `YOKAI_BESTIARY.inspirationTitle` | 灵感来源 | `Inspiration Source` | 「着想元」 |
| `.description`（字面量） | `Fumo the Spire` | `Fumo the Spire` | `Fumo the Spire` |

### 说明
- 日语「着想元」沿用原版常用表达的「着想」+「元」，指灵感出处。
- **行为变更（同批）**：`YokaiBestiary` 不再在无记录时返回空列表 —— 无记录时仍显示「灵感来源」这一条。

---

## 新增翻译（2026-10-31，玉露茶 / 神秘果）

`GYOKURO_TEA`、`MYSTERY_FRUIT` 在 eng/jpn 中原本整条缺失，本次补齐。巫女蝴蝶结、博丽灵札在 2026-10-27 效果互换批次已译好，中文未变，不重复处理。

### 中文原文（现行）
```json
"TOUHOUANCIENTS-GYOKURO_TEA.title": "玉露茶",
"TOUHOUANCIENTS-GYOKURO_TEA.description": "你每抽[blue]{Cards}[/blue]张牌，获得{Energy:energyIcons()}。",
"TOUHOUANCIENTS-GYOKURO_TEA.flavor": "几乎是日本茶中最高级的茶叶，需要用较低的水温来冲泡，甘醇飘香，口感独特。",
"TOUHOUANCIENTS-MYSTERY_FRUIT.title": "神秘果",
"TOUHOUANCIENTS-MYSTERY_FRUIT.description": "在每场战斗的前[blue]{Turns}[/blue]回合开始时，额外获得{Energy:energyIcons()}，额外抽[blue]{Cards}[/blue]张牌。",
"TOUHOUANCIENTS-MYSTERY_FRUIT.flavor": ""
```

### 翻译
| 字段 | 中文 | English | 日本語 |
|------|------|---------|--------|
| `GYOKURO_TEA.title` | 玉露茶 | Jade Dew Tea | 玉露 |
| `GYOKURO_TEA.description` | 你每抽 N 张牌，获得 1 能量。 | Every time you draw [blue]{Cards}[/blue] {Cards:plural:card\|cards}, gain {Energy:energyIcons()}. | カードを[blue]{Cards}[/blue]枚引くたび、{Energy:energyIcons()}を得る。 |
| `GYOKURO_TEA.flavor` | （见上） | High-quality Japanese tea. It needs to be brewed at a lower water temperature, and offers a sweet and fragrant flavor with a distinct taste. | 日本中で最高級と言われる茶葉。ちょっと低めの温度で時間をかけて淹れることがうま味を引き出すコツ。独特な味わいで、ほんのりとした甘みを感じさせる。 |
| `MYSTERY_FRUIT.title` | 神秘果 | Mysterious Fruit | 神秘の果実 |
| `MYSTERY_FRUIT.description` | 见上 | At the start of your first [blue]{Turns}[/blue] turns each combat, gain an additional {Energy:energyIcons()} and draw [blue]{Cards}[/blue] additional {Cards:plural:card\|cards}. | 各戦闘の最初の[blue]{Turns}[/blue]ターン開始時、追加で{Energy:energyIcons()}を得て、追加でカードを[blue]{Cards}[/blue]枚引く。 |
| `MYSTERY_FRUIT.flavor` | （空） | （空） | （空） |

### 说明
- 标题与 flavor 按用户指定：玉露茶 = `Jade Dew Tea` / 「玉露」，flavor 由用户提供。
- 「每抽 N 张牌」句式照原版 `INK_BOTTLE`（`Every time you play ... cards, draw ...`）改写；日语无原版「枚引くたび」范例，按 `〜するたび、` 通用句式处理。
- 神秘果「前 N 回合」句式对照原版 `RING_OF_THE_DRAKE`（`At the start of your first {Turns} turns ...`、`最初の{Turns}ターンの開始時`）。
- 神秘果日语标题取「神秘の果実」，与「玉露」同属意译而非逐字照搬。
- **代码同步**：`MysteryFruit` 由「战斗开始按类型抓牌」改为 `ModifyHandDraw`（额外抽牌，数值取自 `CardsVar`）+ `BeforeHandDraw` 给能量（`EnergyVar`），回合上限走 `DynamicVar("Turns", 3)`；zhs 描述的 3 / 1 同步改为 `{Turns}` / `{Cards}`。

---

## 新增翻译（2026-10-31，阿求遗物「幻想万象录」）

阿求第三行遗物 `FANTASY_CHRONICLE`。三语键位都插在 `BELL_BOOKMARK` 之后（对齐 zhs 相对位置）。

### 中文原文（现行）
```json
"TOUHOUANCIENTS-FANTASY_CHRONICLE.title": "幻想万象录",
"TOUHOUANCIENTS-FANTASY_CHRONICLE.description": "拾起时，将[blue]1[/blue]张[gold]幻想万象录[/gold]加入你的[gold]牌组[/gold]。",
"TOUHOUANCIENTS-FANTASY_CHRONICLE.eventDescription": "将[blue]1[/blue]张[gold]幻想万象录[/gold]加入你的[gold]牌组[/gold]。",
"TOUHOUANCIENTS-FANTASY_CHRONICLE.flavor": ""
```

### 翻译
| 字段 | English | 日本語 |
|------|---------|--------|
| `.title` | Fantasy Chronicle | 幻想万象録 |
| `.description` | Upon pickup, add [blue]1[/blue] [gold]Fantasy Chronicle[/gold] to your [gold]Deck[/gold]. | 入手時、[gold]幻想万象録[/gold]を[blue]1[/blue]枚[gold]デッキ[/gold]に加える。 |
| `.eventDescription` | Add [blue]1[/blue] [gold]Fantasy Chronicle[/gold] to your [gold]Deck[/gold]. | [gold]幻想万象録[/gold]を[blue]1[/blue]枚[gold]デッキ[/gold]に加える。 |
| `.flavor` | （空） | （空） |

### 说明
- 与遗物同名的任务牌 `FANTASY_CHRONICLE_CARD` 的译名保持完全一致（同名不同表，键不冲突）。
- 「拾起时」照本 mod 惯例作 `Upon pickup` / 「入手時」；`.eventDescription` 因描述含「拾起时，」前缀而与 `.description` 不同，故保留。
- 配套卡牌「幻想乡缘起」「高塔英雄传」的译法见 `docs/cards翻译.md`。

---

## 新增翻译（2026-11-06，阿求遗物「调理药膳」补键 + 「授业儒冠」「神事旧篇」）

`MEDICINAL_CUISINE` 仅补缺的 `.eventDescription`；`SCHOLAR_CROWN`、`OLD_NEWSPAPER` 在 eng/jpn 中整条缺失，按 zhs 顺序追加在 `MEDICINAL_CUISINE` 之后。zhs 未改动。

### 中文原文（现行）
```json
"TOUHOUANCIENTS-MEDICINAL_CUISINE.eventDescription": "获得[blue]{Potions}[/blue]瓶[gold]养生药汤[/gold]。",
"TOUHOUANCIENTS-SCHOLAR_CROWN.title": "授业儒冠",
"TOUHOUANCIENTS-SCHOLAR_CROWN.description": "每[blue]{Combats}[/blue]场战斗，额外掉落[blue]1[/blue]组[gold]稀有卡牌奖励[/gold]。",
"TOUHOUANCIENTS-OLD_NEWSPAPER.title": "神事旧篇",
"TOUHOUANCIENTS-OLD_NEWSPAPER.description": "拾起时，获得[blue]{MaxHpGain}[/blue]点[gold]最大生命[/gold]。每当你受到未被格挡的伤害时，失去[blue]{MaxHpLoss}[/blue]点[gold]最大生命[/gold]，最多失去[blue]{MaxHpLossTotal}[/blue]点。",
"TOUHOUANCIENTS-OLD_NEWSPAPER.eventDescription": "获得[blue]{MaxHpGain}[/blue]点[gold]最大生命[/gold]。每当你受到未被格挡的伤害时，失去[blue]{MaxHpLoss}[/blue]点[gold]最大生命[/gold]，最多失去[blue]{MaxHpLossTotal}[/blue]点。"
```

### 翻译
| 字段 | 中文 | English | 日本語 |
|------|------|---------|--------|
| `MEDICINAL_CUISINE.eventDescription` | 获得 {Potions} 瓶养生药汤。 | Gain [blue]{Potions}[/blue] [gold]Wellness Tonic[/gold]. | [gold]養生薬湯[/gold]を[blue]{Potions}[/blue]本得る。 |
| `SCHOLAR_CROWN.title` | 授业儒冠 | Scholar's Crown | 授業の儒冠 |
| `SCHOLAR_CROWN.description` | 每 {Combats} 场战斗，额外掉落 1 组稀有卡牌奖励。 | Every [blue]{Combats}[/blue] combats, gain [blue]1[/blue] additional [gold]Rare Card Reward[/gold]. | [blue]{Combats}[/blue]戦ごとに、[gold]レア[/gold]の[gold]カード報酬[/gold]を追加で[blue]1[/blue]回得る。 |
| `OLD_NEWSPAPER.title` | 神事旧篇 | Old Rites News | 神事旧聞 |
| `OLD_NEWSPAPER.description` | 拾起时，获得 {MaxHpGain} 点最大生命。每当受到未被格挡的伤害，失去 {MaxHpLoss} 点最大生命，最多 {MaxHpLossTotal} 点。 | Upon pickup, gain [blue]{MaxHpGain}[/blue] [gold]Max HP[/gold]. Whenever you take unblocked damage, lose [blue]{MaxHpLoss}[/blue] [gold]Max HP[/gold], up to [blue]{MaxHpLossTotal}[/blue] in total. | 入手時、[blue]{MaxHpGain}[/blue][gold]最大HP[/gold]を得る。ブロックされていないダメージを受けるたび、[gold]最大HP[/gold]を[blue]{MaxHpLoss}[/blue]失う（最大で[blue]{MaxHpLossTotal}[/blue]まで）。 |
| `OLD_NEWSPAPER.eventDescription` | 同上去掉「拾起时，」。 | Gain [blue]{MaxHpGain}[/blue] [gold]Max HP[/gold]. Whenever you take unblocked damage, lose [blue]{MaxHpLoss}[/blue] [gold]Max HP[/gold], up to [blue]{MaxHpLossTotal}[/blue] in total. | [blue]{MaxHpGain}[/blue][gold]最大HP[/gold]を得る。ブロックされていないダメージを受けるたび、[gold]最大HP[/gold]を[blue]{MaxHpLoss}[/blue]失う（最大で[blue]{MaxHpLossTotal}[/blue]まで）。 |

### 说明
- 用户指明「神事」即「御阿礼神事」，「神事旧篇」为记载该神事的旧报纸；标题定稿 `Old Rites News`（Old = 旧，News = 报纸）/ 「神事旧聞」，避开与本 mod「往昔之梦」(`BYGONE_DREAM`) 的 Bygone 撞词。
- 「稀有卡牌奖励」日语沿 `GIFT_FROM_MOUNTAIN` 句式作「[gold]レア[/gold]の[gold]カード報酬[/gold]」。
- 「最多失去 N 点」日文按 `HOTOKE_MISHI_ISHI_NO_HACHI` 的「最大HPを…失う」句式扩展为「（最大で…まで）」。
- 「授业儒冠」英文取 `Scholar's Crown`（不逐字译 授业），日文「授業の儒冠」保留儒冠一词。

---

## 更新翻译（2026-11-06，遗物「幻想万象录」补 CardList）

zhs 描述新增「这张牌会在进入下一幕后变化为 `{CardList}` 中的一张」，eng/jpn 同步；遗物脚本补 `StringListVar("CardList")` 并在候选牌变动时填充。

### 中文原文（现行）
```json
"TOUHOUANCIENTS-FANTASY_CHRONICLE.description": "拾起时，将[blue]1[/blue]张[gold]幻想万象录[/gold]加入你的[gold]牌组[/gold]。这张牌会在进入下一幕后变化为{CardList:list:{}|、}中的一张。",
"TOUHOUANCIENTS-FANTASY_CHRONICLE.eventDescription": "将[blue]1[/blue]张[gold]幻想万象录[/gold]加入你的[gold]牌组[/gold]。这张牌会在进入下一幕后变化为{CardList:list:{}|、}中的一张。"
```

### 翻译
| 字段 | 中文 | English | 日本語 |
|------|------|---------|--------|
| `.description` | 拾起时加入 1 张幻想万象录；进入下一阶段后可将它变化为候选之一。 | Upon pickup, add [blue]1[/blue] [gold]Fantasy Chronicle[/gold] to your [gold]Deck[/gold]. After entering the next act, you may [gold]Transform[/gold] this card into one of: {CardList:list:{}|, }. | 入手時、[gold]幻想万象録[/gold]を[blue]1[/blue]枚[gold]デッキ[/gold]に加える。[gold]次の幕[/gold]に進んだ後、このカードを{CardList:list:{}|、}のいずれかに[gold]変化[/gold]させることができる。 |
| `.eventDescription` | 同上去掉「拾起时，」。 | Add [blue]1[/blue] [gold]Fantasy Chronicle[/gold] to your [gold]Deck[/gold]. After entering the next act, you may [gold]Transform[/gold] this card into one of: {CardList:list:{}|, }. | [gold]幻想万象録[/gold]を[blue]1[/blue]枚[gold]デッキ[/gold]に加える。[gold]次の幕[/gold]に進んだ後、このカードを{CardList:list:{}|、}のいずれかに[gold]変化[/gold]させることができる。 |

### 说明
- 列表分隔符按语言习惯：zhs/jpn 用「、」，eng 用 `, `；与 `FANTASY_CHRONICLE_CARD` 的描述写法保持一致。
- 句式与任务牌 `FANTASY_CHRONICLE_CARD` 对齐（「你可以…变化为」→ `you may Transform ...` / 「…させることができる」），强调玩家主动选择。
- 候选牌名由脚本填充（尘封魔典对应先古牌、古老牙齿升华牌、幻想乡缘起、高塔英雄传、AKYUUMOD 卡），选项阶段即已掷定，故遗物面板也能显示完整列表。

---

## 新增翻译（2026-11-07，阿求遗物 flavor 15 条）

稗田阿求遗物原本在 eng/jpn 中 `.flavor` 全为空。本次补齐 15 条（`BLANK_ROSTER`、`FANTASY_CHRONICLE` 的 zhs flavor 本身为空，跳过；`MIARE_BRUSH/INK/PAPER/INKSTONE` 亦为空，跳过）。

多数文本改编自《东方求闻史纪》《东方求闻口授》原文，日文以 THBWiki 中日对照页原文为准，英文对齐 en.touhouwiki.net 措辞；用户对部分条目做了删减/改编，按用户定稿为准。

| 键 | 来源 | English | 日本語 |
|------|------|---------|--------|
| `YOUGAKUDAN_COLLECTION` | 求闻史纪/幺乐团传单 | The history of the songs the Yougakudan left behind has been recorded and preserved in the Gensokyo Chronicle. | この幺楽団に残された曲の歴史は記録され、幻想郷縁起に残されている。 |
| `READING_GLASSES` | 求闻口授/二岩猯藏（说话人为猯藏） | "Heh heh. Just a gift from an 'old friend.'" | 「ふふ、ただの『旧友』からの贈り物じゃよ。」 |
| `YOKAI_BESTIARY` | 求闻史纪/序（用户删去「幻想乡」「退治妖怪的人类」两段） | You might be thinking that if people knew more about the abilities and countermeasures of youkai, and could avoid dangerous places, then we wouldn't have to live in fear. | もっと妖怪の能力や対策が判っていれば、危険な場所を避けられれば、怯えて暮らさなくても済むのに、と思っている事だろう。 |
| `CALMING_TEA` | 求闻史纪/独白 末段 | Until then, I would like to continue enjoying the black tea I love so much as I listen to Yougakudan songs. | それまで、幺楽団の演奏でも聴きながら、私の好きな紅茶を愉しみ続けたい。 |
| `DETECTIVE_MANUSCRIPT` | 福尔摩斯名言 | "Eliminate all that is impossible; whatever remains, however improbable, must be the truth." — Sherlock Holmes | 「ありえないものをすべて排除した後に残ったものが、たとえどれほど信じがたくても、真実なのだ。」——シャーロック・ホームズ |
| `AGATHA_CHRIS_Q_COLLECTION` | 阿加莎·克里斯蒂名言 | "I like living. I have sometimes been wildly, despairingly, acutely miserable, racked with sorrow; but through it all I still know quite certainly that just to be alive is a grand thing." | 「私は生きることが好き。ときに激しく、絶望的に、やりきれないほど惨めで、悲しみに苛まれることもある。それでも、ただ生きていることこそが何よりも素晴らしいのだと、はっきり分かっている。」 |
| `SIGNED_SHIKISHI` | 原创（含书名） | The signing session for Agatha Chris Q's new book M Dies of M is in full swing! | アガサ・クリスQの新刊『ＭはＭで死ぬ』のサイン会が大盛況開催中！ |
| `CAMELLIA_HAIRPIN` | 原创 | By the time we meet again, we may no longer recognize each other. | 次に会う時には、お互いのことがもう分からなくなっているかもしれないね。 |
| `HARDCOVER_BINDING` | 原创 | Before a work goes on sale, it always needs some careful packaging and revision. | 作品の発売前には、やはり丁寧な装丁と推敲が欠かせない。 |
| `SAKURA_COMB` | 求闻史纪/稗田阿求 转生之术 | The ritual of reincarnation involves petitioning the Yama for permission during my lifetime; then, for over a hundred years during which my body for the next reincarnation is prepared, I work for the Yama in Hell. | さらに言うと転生の術は、生きている内から閻魔様に許しを乞い、転生後の肉体を用意して貰うまでの百年余りの時間は、地獄の閻魔様の下で働く事となる。 |
| `ANCIENT_SPECIMEN` | 求闻史纪 虫豸条目 | A specimen of an insect said to have gone extinct a thousand years ago. But now that the insect has reappeared, it has lost its worth as a rarity. | 千年前に絶滅したとされる昆虫の標本。しかしその昆虫が再び現れたことで、標本は絶版としての価値を失ってしまった。 |
| `BELL_BOOKMARK` | 求闻口授 正文 | "The distance between humans and yokai is much closer than you'd think!" | 「人間と妖怪との距離は、思っているよりずっと近いんですよ！」 |
| `MEDICINAL_CUISINE` | 原创 | Helps improve memory. | 記憶力の向上に役立つ。 |
| `SCHOLAR_CROWN` | 原创（惠音相关，用 sensei） | Please don't forget to do the homework your sensei assigned! | 先生に出された宿題を忘れないでくださいね！ |
| `OLD_NEWSPAPER` | 求闻史纪/文文新闻 笔记（用户改编：去第一人称，改「第九代御阿礼之子出生时」） | The newspaper article released at the birth of the Ninth Child of Miare. Kept as commemoration. | 九代目御阿礼の子が生まれた時の新聞。記念として取っておいたもの。 |

### 说明
- 术语：幻想乡缘起 = `Gensokyo Chronicle` / 幻想郷縁起；阎魔 = `the Yama` / 閻魔様；御阿礼之子 = `Child of Miare` / 御阿礼の子；幺乐团保留 `Yougakudan` / 幺楽団；老师用 `sensei` / 先生（与 `Keine-sensei` 一致）。
- 书名「《M因M而死》」定译 `M Dies of M` / 『ＭはＭで死ぬ』（用户指定）。
- `YOKAI_BESTIARY`、`OLD_NEWSPAPER` 按用户要求做了删减：前者去掉「幻想乡的危险之地」「擅长退治妖怪的人类」两项并列；后者去掉第一人称主语。
- zhs 本轮未改动（`SIGNED_SHIKISHI` 的书名为用户自行添加）。

---

## 新增翻译（2026-11-08，神事旧篇文案改版 + 「失效」措辞统一）

### 1. `OLD_NEWSPAPER`（神事旧篇）文案改版

zhs 改为：拾起时获得最大生命；受到未被格挡伤害时失去最大生命；**累计失去 30 点最大生命后此遗物失效**（机制改为监听 `CreatureCmd.SetMaxHp`，任何来源的上限扣减都计入）。`{MaxHpLossTotal}` 变量并入 `{MaxHpGain}`。

| 键 | 中文 | English | 日本語 |
|------|------|---------|--------|
| `.description` | 拾起时，获得{MaxHpGain}点最大生命。每当你受到未被格挡的伤害时，失去{MaxHpLoss}点最大生命。累计失去{MaxHpGain}点最大生命后，此遗物失效。 | Upon pickup, gain [blue]{MaxHpGain}[/blue] [gold]Max HP[/gold]. Whenever you take unblocked damage, lose [blue]{MaxHpLoss}[/blue] [gold]Max HP[/gold]. After you have lost a total of [blue]{MaxHpGain}[/blue] [gold]Max HP[/gold], this relic no longer works. | 入手時、[blue]{MaxHpGain}[/blue][gold]最大HP[/gold]を得る。ブロックされていないダメージを受けるたび、[gold]最大HP[/gold]を[blue]{MaxHpLoss}[/blue]失う。合計で[blue]{MaxHpGain}[/blue][gold]最大HP[/gold]を失うと、この遺物の効果は消滅する。 |
| `.eventDescription` | 同上去掉「拾起时，」。 | 同上去掉 `Upon pickup, `。 | 同上去掉「入手時、」。 |

### 2. 「此遗物失效」措辞统一（4 个遗物）

参照原版 `MAW_BANK`（巨口银行）：「效果消失」原版英译 `No longer works`、日译 `効果が消滅する`，全仓库统一采用，弃用 `expires` / `失効`。

| 键 | English | 日本語 |
|------|---------|--------|
| `KOMPEITO_POT.description` | ... This relic no longer works after [blue]3[/blue] picks. | ...この遺物は[blue]3[/blue]回選ぶと効果が消滅する。 |
| `ESTRANGED_HEART.description` | ... this relic no longer works at the end of this combat. | ...この遺物はこの戦闘終了時に効果が消滅する。 |
| `JYOON_FAN.description` | This relic no longer works after [blue]{Charges}[/blue] non-Elite combats. ... | この遺物はエリート以外の戦闘[blue]{Charges}[/blue]回後に効果が消滅する。... |
| `MELTING_WAX_DREAM.description` | ... this relic no longer works for the rest of the run. | ...この遺物の効果は永久に消滅する。 |

### 说明
- 「永久失效」英文取 `no longer works for the rest of the run`（原版 `No longer works` 无法表达「永久」，补时间范围）。
- 日文统一用「遺物」而非「レリック」（`jpn/relics.json` 中原有 2 处误用「レリック」，已一并修正）。
- zhs 本轮除 `OLD_NEWSPAPER` 外未改动。

---

## 增量更新（2026-11-13，百鬼夜行绘卷加入愚者）

0.113 新增可用角色 **Fool（愚者）**，`HyakkiYagyoScroll.PickupPools` 的固定收录角色由 5 个增至 6 个，`description` 同步追加。

| 字段 | 中文 | English | 日本語 |
|------|------|---------|--------|
| `.description` | 拾起时，将1张[gold]百鬼夜行[/gold]加入你的[gold]牌组[/gold]，然后[aqua]收录[/aqua]来自[gold]铁甲战士、静默猎手、储君、亡灵契约师、故障机器人、愚者[/gold]的卡牌各一次。每当你[gold]斩杀[/gold]时，战斗奖励增加一次随机其他角色的[aqua]收录[/aqua]。 | Upon pickup, add 1 [gold]Hyakki Yagyo[/gold] to your [gold]Deck[/gold], then [aqua]Transcribe[/aqua] a card from each of The Ironclad, The Silent, The Regent, The Necrobinder, The Defect, and The Fool. Whenever [gold]Fatal[/gold], combat rewards gain an additional [aqua]Transcribe[/aqua] of a random other character. | 入手時、[gold]百鬼夜行[/gold]を1枚[gold]デッキ[/gold]に加え、[aqua]アイアンクラッド、サイレント、リージェント、ネクロバインダー、ディフェクト、フール[/aqua]からそれぞれ1回カードを[aqua]収録[/aqua]する。[gold]とどめを刺した[/gold]時、戦闘報酬にランダムな他キャラクターの[aqua]収録[/aqua]が追加される。 |

### 说明
- 角色名一律取原版 `characters.json` 的 `FOOL.title`：zhs `愚者`、eng `The Fool`、jpn `フール`，不自创译名。
- 英文列举在 `The Defect` 与 `The Fool` 之间补 `and`，其余分隔符不变。
- 日文列举沿用原版的片假名写法，用「、」连接。

---

## 新增翻译（2026-11-14，孤鹭之梦）

**键名**: `TOUHOUANCIENTS-LONE_EGRET_DREAM`（哆来咪·苏伊特第三行；原「片翼之梦」`ONE_WINGED_DREAM` → 「无暇之梦」`FLAWLESS_DREAM` → 现名）

### 中文原文
```json
"TOUHOUANCIENTS-LONE_EGRET_DREAM.title": "孤鹭之梦",
"TOUHOUANCIENTS-LONE_EGRET_DREAM.description": "拾起时，从[blue]{Cards}[/blue]张带有[gold]附魔[/gold]：[purple]缄口[/purple]的[gold]无色牌[/gold]中选择一张加入你的[gold]牌组[/gold]。",
"TOUHOUANCIENTS-LONE_EGRET_DREAM.eventDescription": "从[blue]{Cards}[/blue]张带有[gold]附魔[/gold]：[purple]缄口[/purple]的[gold]无色牌[/gold]中选择一张加入你的[gold]牌组[/gold]。",
"TOUHOUANCIENTS-LONE_EGRET_DREAM.flavor": "“……就由我来宣言吧，你已经不可能逃离这份命运了。”"
```

### 英文翻译
| 字段 | 翻译 |
|------|------|
| `.title` | `Lone Egret Dream` |
| `.description` | `Upon pickup, choose 1 of [blue]{Cards}[/blue] [gold]Colorless[/gold] cards [gold]Enchanted[/gold] with [purple]Taciturn[/purple] to add to your [gold]Deck[/gold].` |
| `.eventDescription` | `Choose 1 of [blue]{Cards}[/blue] [gold]Colorless[/gold] cards [gold]Enchanted[/gold] with [purple]Taciturn[/purple] to add to your [gold]Deck[/gold].` |
| `.flavor` | `"...I shall be the one to say it. You can no longer escape this fate."` |

### 日文翻译
| 字段 | 翻译 |
|------|------|
| `.title` | `孤鷺の夢` |
| `.description` | `入手時、[purple]無口[/purple]で[gold]エンチャント[/gold]された[gold]無色[/gold]カード[blue]{Cards}[/blue]枚から[blue]1[/blue]枚選んで[gold]デッキ[/gold]に加える。` |
| `.eventDescription` | `[purple]無口[/purple]で[gold]エンチャント[/gold]された[gold]無色[/gold]カード[blue]{Cards}[/blue]枚から[blue]1[/blue]枚選んで[gold]デッキ[/gold]に加える。` |
| `.flavor` | `「……私が口にするわ、もう貴方は運命から逃れられないわよ」` |

### 说明
- 「无色牌」取原版 `card_types` / 卡框术语：eng `Colorless`、jpn `無色`。
- 遗物名定译：zhs 依用户原文「孤鹭之梦」，eng `Lone Egret Dream`、jpn `孤鷺の夢`。
- `.flavor` 为稀神探女台词（用户提供中文与日文原句）：zhs「……就由我来宣言吧，你已经不可能逃离这份命运了。」、jpn「……私が口にするわ、もう貴方は運命から逃れられないわよ」、eng `"...I shall be the one to say it. You can no longer escape this fate."`。
- 效果实现：`LoneEgretDream.cs` —— 从无色池抽 3 张可被「缄口」附魔的牌并 `CardCmd.Enchant<Taciturn>`（缄口：耗能 -1，打出后本回合只能再打出 1 张牌），`CardSelectCmd.FromChooseACardScreen(..., canSkip: true)` 选 1 张入牌组。
- 曾有的「失去 8 点最大生命」与 `{MaxHpLoss}` 变量已按用户要求移除。
## 深秘之梦（新增，2026-11-14）

**键名**: `TOUHOUANCIENTS-MYSTERIOUS_DREAM`（类 `scripts/relics/DoremySweet/MysteriousDream.cs`）

### 中文原文
```json
"TOUHOUANCIENTS-MYSTERIOUS_DREAM.title": "深秘之梦",
"TOUHOUANCIENTS-MYSTERIOUS_DREAM.description": "在每场战斗的第[blue]{Turns}[/blue]回合开始时，从[blue]3[/blue]张随机[gold]塔罗牌[/gold]中选择1张放入你的[gold]手牌[/gold]。",
"TOUHOUANCIENTS-MYSTERIOUS_DREAM.flavor": "“这次的梦境旅行可是到了不得了的地方呢！”"
```

### 翻译
| 字段 | English | 日本語 |
|------|---------|--------|
| `.title` | `Deep Secret Dream` | `深秘の夢` |
| `.description` | `At the start of turn [blue]{Turns}[/blue] each combat, choose [blue]1[/blue] of [blue]3[/blue] random [gold]Tarot[/gold] cards to add into your [gold]Hand[/gold].` | `各戦闘の第[blue]{Turns}[/blue]ターン開始時、ランダムな[gold]タロット[/gold]カード[blue]3[/blue]枚から[blue]1[/blue]枚を選び、[gold]手札[/gold]に加える。` |
| `.flavor` | `"This dream trip has really taken us somewhere incredible, hasn't it!"` | `「今回の夢旅行、とんでもない場所に来ちゃったね！」` |

### 说明
- 2026-11-25 效果改为「从 3 张随机塔罗牌中选 1 张放入手牌」（可跳过）；三语句式按 0.113 原版同类牌统一：zhs「…中选择1张放入你的[gold]手牌[/gold]」、eng `choose 1 of 3 ... to add into your [gold]Hand[/gold]`（`DISCOVERY` / `ABUNDANCE` / `QUASAR` / `SEEKER_STRIKE`）、jpn「…枚から1枚を選び、[gold]手札[/gold]に加える」。
- 标题取自《东方深秘录》（`Urban Legend in Limbo`）：zhs `深秘之梦`、eng `Deep Secret Dream`、jpn `深秘の夢`；日文沿用原版汉字的「深秘」写法。类名与本地化键仍为 `MysteriousDream` / `MYSTERIOUS_DREAM`，不跟随标题改名。
- 塔罗牌术语一律取原版：zhs `塔罗牌`、eng `Tarot`、jpn `タロット`（`static_hover_tips.json` 的 `TAROT.title`，0.113 新增）。
- 触发回合数为动态变量 `DynamicVar("Turns")`，故 zhs/eng/jpn 三语都用 `{Turns}`，不写死 4。
- 英文「第 N 回合」无法用序数后缀（原版 `HEAVENLY_REVELATION` 写死 `3rd`），改为 `turn [blue]{Turns}[/blue]`。
- `.flavor` 说话人为**宇佐见堇子**（外界女高中生），三语都保留轻松、兴奋的少女口吻；与本池其他梦境遗物一致，台词不署名。

---

## 记者相机（`REPORTER_CAMERA`，relics.json）

**键名**: `TOUHOUANCIENTS-REPORTER_CAMERA`

### 中文原文
```json
"TOUHOUANCIENTS-REPORTER_CAMERA.description": "将一张[gold]决定性瞬间[/gold]加入你的[gold]牌组[/gold]。你可以在休息处[gold]登报[/gold]。",
"TOUHOUANCIENTS-REPORTER_CAMERA.flavor": "射命丸文遗物测试。"
```

### 英文翻译
| 字段 | 翻译 |
|------|------|
| `.title` | `Reporter's Camera` |
| `.description` | `Add a [gold]Decisive Moment[/gold] to your [gold]Deck[/gold]. You may [gold]Publish[/gold] at a Rest Site.` |
| `.flavor` | `Aya Shameimaru relic test.` |

### 日文翻译
| 字段 | 翻译 |
|------|------|
| `.title` | `記者のカメラ` |
| `.description` | `[gold]決定的瞬間[/gold]を[gold]デッキ[/gold]に加える。休憩所で[gold]新聞掲載[/gold]ができる。` |
| `.flavor` | `射命丸文の遺物テスト。` |

### 说明
- 「记者相机」采用所有格 `Reporter's Camera`（用户确认），比 `Reporter Camera` 更像遗物名。
- 「登报」统一定为 eng `Publish` / jpn「新聞掲載」，与 `OPTION_PUBLISH_PHOTO.name` 完全一致；正文里的 `[gold]登报[/gold]` 也照此加标记。
- **`.flavor` 是开发占位**（`射命丸文遗物测试。`），按用户要求照字面直译，两侧均保留「遗物测试」字样，正式文案定稿后需重译。
- 「休息处」eng `Rest Site`、jpn「休憩所」，与既有全部遗物一致。

---

## 山海之梦 / 神诏之梦（新增，2026-11-30）

**键名**: `TOUHOUANCIENTS-MOUNTAIN_SEA_DREAM`（类 `scripts/relics/DoremySweet/MountainSeaDream.cs`）、`TOUHOUANCIENTS-DIVINE_EDICT_DREAM`（类 `scripts/relics/DoremySweet/DivineEdictDream.cs`）

### 中文原文
```json
"TOUHOUANCIENTS-MOUNTAIN_SEA_DREAM.title": "山海之梦",
"TOUHOUANCIENTS-MOUNTAIN_SEA_DREAM.description": "拾起时，连接第一幕所有上下相邻的节点。",
"TOUHOUANCIENTS-MOUNTAIN_SEA_DREAM.eventDescription": "连接第一幕所有上下相邻的节点。",
"TOUHOUANCIENTS-MOUNTAIN_SEA_DREAM.flavor": "“哎呀，连接山海居然还能连通到这种地方的啊。”",
"TOUHOUANCIENTS-DIVINE_EDICT_DREAM.title": "神诏之梦",
"TOUHOUANCIENTS-DIVINE_EDICT_DREAM.description": "拾起时，失去[blue]{HpLoss}[/blue]点[gold]最大生命[/gold]，将一张随机[gold]形态牌[/gold]加入你的[gold]牌组[/gold]。",
"TOUHOUANCIENTS-DIVINE_EDICT_DREAM.eventDescription": "失去[blue]{HpLoss}[/blue]点[gold]最大生命[/gold]，将一张随机[gold]形态牌[/gold]加入你的[gold]牌组[/gold]。",
"TOUHOUANCIENTS-DIVINE_EDICT_DREAM.flavor": "“姐姐，别摸鱼了！快跟我回去！那些月之使者都吵着要来找你了！”"
```

### 翻译
| 键 | 字段 | English | 日本語 |
|----|------|---------|--------|
| `MOUNTAIN_SEA_DREAM` | `.title` | `Mountains and Seas Dream` | `山海の夢` |
| | `.description` | `Upon pickup, connect all vertically adjacent nodes in Act 1.` | `入手時、第1幕の上下に隣接する全ノードを接続する。` |
| | `.eventDescription` | `Connect all vertically adjacent nodes in Act 1.` | `第1幕の上下に隣接する全ノードを接続する。` |
| | `.flavor` | `"My, connecting the mountains and seas reaches even a place like this."` | `「あら、山海を繋げるとこんな所まで繋がるのね。」` |
| `DIVINE_EDICT_DREAM` | `.title` | `Divine Edict Dream` | `神詔の夢` |
| | `.description` | `Upon pickup, lose [blue]{HpLoss}[/blue] [gold]Max HP[/gold]. Add a random [gold]Form[/gold] card to your [gold]Deck[/gold].` | `入手時、[blue]{HpLoss}[/blue][gold]最大HP[/gold]を失い、ランダムな[gold]～化[/gold]カードを[gold]デッキ[/gold]に加える。` |
| | `.eventDescription` | `Lose [blue]{HpLoss}[/blue] [gold]Max HP[/gold]. Add a random [gold]Form[/gold] card to your [gold]Deck[/gold].` | `[blue]{HpLoss}[/blue][gold]最大HP[/gold]を失い、ランダムな[gold]～化[/gold]カードを[gold]デッキ[/gold]に加える。` |
| | `.flavor` | `"Sister, stop slacking off! Hurry back with me! Those lunar envoys are all making a fuss about coming to find you!"` | `「お姉ちゃん、サボってないで！早く一緒に帰るのよ！月の使者たちが、あなたを迎えに来るって騒いでるんだから！」` |

### 说明
- 标题沿用梦境系列「X Dream / X の夢」命名（`Boundary Dream`、`Supreme Dream`、`Deep Secret Dream` 等）；`山海` 保留汉字，日文即「山海」。
- 台词人物：`山海之梦` 为**绵月丰姬**（优雅、慢悠悠的口气），`神诏之梦` 为**绵月依姬**（对姐姐强硬、督促的语气）。
- 「形态牌」日文写法经查证：STS2 官方日文卡名为「悪魔化 / 反響化 / 死神化 / 大蛇化 / 虚無化 / 死霊化」，STS1 官方自定义选项「我が真なる姿を見よ」效果文本直接列举「悪魔化、死霊化、反響化、神人化」，**日文侧不存在「形態」这一统称**。经用户指定，日文类别词取「～化」（`～化カード`，U+FF5E，与本模组 flavor 的「～」用法一致），英文仍用「Form」（`Form card`），与本模组已有卡名 `Opulence Form` / `豪奢化` 一致。
- 「第一幕」日文用「第1幕」（与 `settings_ui.json` 的 `ACT1_ANCIENT_BAN_WARNING` 一致）、英文用 `Act 1`。
- 「拾起时」eng `Upon pickup` / jpn「入手時」，`最大生命`→`Max HP` / 「最大HP」，「牌组」→`Deck` / 「デッキ」，均沿用既有遗物写法。
- `{HpLoss}` 为 `HpLossVar` 动态变量，三语原样保留。




---

## 旧条目刷新：往昔之梦新增金币（2026-12-02）

**键名**: `TOUHOUANCIENTS-BYGONE_DREAM`（类 `scripts/relics/DoremySweet/BygoneDream.cs`）

效果改为「额外获得 75 金币」，实现上用 `GoldVar(75)`，奖励面板追加 `GoldReward`。

### 中文原文
```json
"TOUHOUANCIENTS-BYGONE_DREAM.description": "拾起时，获得一件被遗忘的旧日[gold]遗物[/gold]，获得一张被遗忘的旧日卡牌，获得[blue]{Gold}[/blue][gold]金币[/gold]。",
"TOUHOUANCIENTS-BYGONE_DREAM.eventDescription": "获得一件被遗忘的旧日[gold]遗物[/gold]，获得一张被遗忘的旧日卡牌，获得[blue]{Gold}[/blue][gold]金币[/gold]。"
```

### 翻译（仅刷新字段）
| 字段 | English | 日本語 |
|------|---------|--------|
| `.description` | `Upon pickup, obtain a forgotten relic from the past, obtain a forgotten card from the past, and obtain [blue]{Gold}[/blue] [gold]Gold[/gold].` | `入手時、忘れ去られた過去の[gold]遺物[/gold]を1つ得る。忘れ去られた過去のカードを1枚得る。[blue]{Gold}[/blue][gold]ゴールド[/gold]を得る。` |
| `.eventDescription` | `Obtain a forgotten relic from the past, obtain a forgotten card from the past, and obtain [blue]{Gold}[/blue] [gold]Gold[/gold].` | `忘れ去られた過去の[gold]遺物[/gold]を1つ得る。忘れ去られた過去のカードを1枚得る。[blue]{Gold}[/blue][gold]ゴールド[/gold]を得る。` |

### 说明
- 金币数量由 `GoldVar(75)` 提供，三语均用 `{Gold}` 动态变量，不硬编码数值。
- `金币`→`Gold` / 「ゴールド」沿用既有遗物写法（`YISHIXINGQILE`、`GIFT_FROM_MOUNTAIN`）。
- `.title` / `.flavor` 未改动。

---

## 回音喇叭 `ECHO_MICROPHONE` flavor 补译（2026-12-10）

zhs 补上 flavor，eng / jpn 随之补译（旧 eng 为空串、旧 jpn `反響化した。反響化だ。` 作废）。

| 字段 | English | 日本語 |
|------|---------|--------|
| `.flavor` | `Get up early and shout along with the yamabiko: "Yahoo!!!~~~~"` | `「朝早くから山彦と一緒に叫んでみよう。『ヤッホー！！！~~~~』」` |

> 「山彦」保留 `yamabiko`，与附魔 `ECHO` 的 `YaHoo!!` / 「YeHaa!!」同梗，不意译成 `mountain echo`。
> 与「回音话筒 → 回音喇叭」的标题校准同属 `ECHO_MICROPHONE` 的后续修正。

---

## 燎烛之梦 `BLAZING_FLAME_DREAM` 追加虚无（2026-12-24）

至亮之焰由「消耗」改为「消耗、虚无」（`BlazingFlameDream.cs` 追加 `CardKeyword.Ethereal`），zhs 同步后刷新 eng / jpn。

### 中文原文
```json
"TOUHOUANCIENTS-BLAZING_FLAME_DREAM.description": "在每场战斗开始时，将[blue]{Cards}[/blue]张[gold]至亮之焰[/gold]放入你的[gold]手牌[/gold]，其拥有[gold]消耗[/gold]、[gold]虚无[/gold]。"
```

### 翻译（仅刷新字段）
| 字段 | English | 日本語 |
|------|---------|--------|
| `.description` | `At the start of each combat, put [blue]{Cards}[/blue] [gold]Brightest Flame[/gold] into your [gold]Hand[/gold]. {Cards:plural:It has\|They have} [gold]Exhaust[/gold] and [gold]Ethereal[/gold].` | `各戦闘開始時、[gold]極光の炎[/gold]を[blue]{Cards}[/blue]枚[gold]手札[/gold]に加える。それらは[gold]廃棄[/gold]と[gold]エセリアル[/gold]を持つ。` |

### 说明
- `虚无` → `Ethereal` / 「エセリアル」，沿用本模组 `HEAVY_DICE` 同句式（`with [gold]Exhaust[/gold] and [gold]Ethereal[/gold]` / 「[gold]廃棄[/gold]と[gold]エセリアル[/gold]を持つ」）。
- `.title` / `.flavor` 未改动。
