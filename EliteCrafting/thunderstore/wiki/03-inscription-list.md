# Inscription List

The 174 inscriptions that roll, with their default values. A server can change any of them: `ecraft list inscriptions` prints the ones in force, `ecraft list inscriptions <class>` (for example `legs` or `sword_1h`) those that roll on one item class, and `ecraft inscription <id>` one inscription with every tier.

- **Effect**: the tooltip line; X is the rolled value.
- **P/S**: prefix or suffix. A Magic item holds 1 of each, a Rare item at most 2 of each.
- **Essence**: the essence that can guarantee it at the [Rune Table](wiki:Rune Table).
- **Best on**: item classes that roll all its tiers. **Also on**: classes where its top third of tiers stays closed. "weapons" means every melee class plus bows and crossbows, "melee" the eleven melee classes, "one-handed" swords, axes, maces, knives and spears, "staffs" both staffs, "shields" bucklers, round and tower shields, "armour" helmets, chests, legs and capes; "other" means the rest of that group. The classes are listed on [Runes and Magic Gear](wiki:Runes and Magic Gear).
- **Tiers**: how many, then the weakest tier's range → T1's range. "on" has no number and one tier. ×scale: flat added damage, multiplied by the weapon's damage scale when it rolls.
- **From**: the biome whose gear first rolls it (its item level). The strongest tier of a longer ladder needs Deep North gear.
- **Cap**: the most the total from everything you wear can reach; blank means no cap.
- Some inscriptions roll less often than others; `ecraft inscription <id>` shows the weight.

## Groups

One item never holds the same inscription twice, nor two of one group:

- Fleetfoot, Stride; Raven's Glide, Soft Landing; the four bulwarks
- Seidr Thrift, Balanced Grip, Blood Price; Reaper, Soul Reaper
- pairs: Vigor / Stout Heart, Seidr Flow / Restless Mind, Well-Forged / Everlasting, Lightened / Gossamer
- the eighteen skill masteries

## Weapon damage

| Inscription | Effect | P/S | Essence | Best on | Also on | Tiers | From | Cap |
|---|---|---|---|---|---|---|---|---|
| Honed Might `honed_might` | +X% blunt, slash and pierce damage | P | Might | weapons | - | 8: 2-3 → 18-20 | Meadows |  |
| Primal Fury `primal_fury` | +X% fire, frost, lightning and poison damage | P | Elements | staffs | - | 8: 2-4 → 22-25 | Meadows |  |
| Bonebreaker `bonebreaker` | +X blunt damage | P | Might | Maces, Sledges | Fists | 8: 1-3 → 20-22 ×scale | Meadows |  |
| Keen Edge `keen_edge` | +X slash damage | P | Might | Swords, Axes, Greatswords, Battleaxes, Dual axes | Knives | 8: 1-3 → 20-22 ×scale | Meadows |  |
| Needlepoint `needlepoint` | +X pierce damage | P | Might | Spears, Atgeirs, Bows, Crossbows | Knives | 8: 1-3 → 20-22 ×scale | Meadows |  |
| Fafnir's Greed `fafnirs_greed` | +X% damage per full 999 coins carried | P | Fortune | Trinkets | - | 8: 4-5 → 12 | Plains |  |
| Berserkergang `berserkergang` | +X% damage | S | Might | - | Swords, Axes, Battleaxes, Dual axes, Fists, staffs | 8: 0.5-0.9 → 5.3-6 | Meadows |  |
| Deathblow `deathblow` | +X% damage on your first hit on an enemy below 20% health | P | Might | Greatswords, Battleaxes, Sledges | Axes, Spears, Dual axes, Atgeirs, Crossbows | 8: 50-65 → 220-250 | Plains |  |
| Godslayer `godslayer` | +X% damage against bosses | P | Might | - | weapons, staffs | 8: 2-3 → 14-15 | Meadows |  |
| Undead Slayer `slayer_undead` | +X% damage against the undead | P | Might | Maces, Sledges | - | 8: 3-5 → 23-25 | Meadows |  |
| Sundering `sundering` | Hits ignore X% of the target's resistance | P | Might | Knives, Spears, Crossbows | Swords, Maces, Atgeirs, Bows, staffs | 8: 2-3 → 14-15 | Swamp | 50 |
| Keen Eye `keen_eye` | +X% critical hit chance | S | Might | Knives, Bows, Crossbows | other weapons, staffs | 8: 1-2 → 10 | Meadows | 25 |
| Brutal Strikes `brutal_strikes` | +X% critical hit damage | S | Might | Greatswords, Battleaxes, Sledges, Crossbows | other weapons, staffs | 8: 10-14 → 53-60 | Meadows | 100 |
| Glass Cannon `glass_cannon` | +X% damage, but armour is X% lower | P | Might | Greatswords, Battleaxes, Dual axes, Fists | Axes, Knives, Bows, Elemental staffs | 8: 3-4 → 18-20 | Swamp | 25 |

## Elemental damage

| Inscription | Effect | P/S | Essence | Best on | Also on | Tiers | From | Cap |
|---|---|---|---|---|---|---|---|---|
| Emberbrand `emberbrand` | +X fire damage | P | Elements | weapons | Lights | 8: 1-3 → 20-22 ×scale | Meadows |  |
| Rimebrand `rimebrand` | +X frost damage | P | Elements | weapons | - | 8: 1-3 → 20-22 ×scale | Meadows |  |
| Stormbrand `stormbrand` | +X lightning damage | P | Elements | weapons | - | 8: 1-3 → 20-22 ×scale | Meadows |  |
| Venombrand `venombrand` | +X poison damage | P | Elements | weapons | - | 8: 1-3 → 20-22 ×scale | Meadows |  |
| Spiritbrand `spiritbrand` | +X spirit damage | P | Elements | weapons | - | 8: 1-3 → 20-22 ×scale | Meadows |  |
| Lingering Wounds `lingering_wounds` | Burning, poison and frost you inflict last X% longer | S | Elements | Elemental staffs | weapons, Blood staffs | 8: 5-8 → 36-40 | Meadows | 100 |

## On hit

| Inscription | Effect | P/S | Essence | Best on | Also on | Tiers | From | Cap |
|---|---|---|---|---|---|---|---|---|
| Thor's Chain `thors_chain` | Hits may call chain lightning for X% of the damage | P | Elements | Elemental staffs | weapons | 8: 5-9 → 57-65 | Meadows | 100 |
| Ambusher `ambusher` | +X% sneak attack multiplier | S | Might | Knives | Bows, Crossbows | 8: 1-2 → 15-16 | Meadows |  |
| Numbing Blow `numbing_blow` | Hits paralyse for X s (not bosses) | S | Elements | Maces, Sledges | Crossbows | 8: 0.5-0.9 → 5.3-6 | Swamp | 3 |
| Staggering Blows `staggering_blows` | +X% stagger on the target | S | Might | Maces, Sledges | Swords, Atgeirs | 8: 1-2 → 11-12 | Meadows |  |
| Press the Advantage `press_the_advantage` | +X% damage against staggered enemies | S | Might | Maces, Sledges, Fists | Swords, Greatswords, Atgeirs | 8: 2-3 → 19-21 | Meadows |  |
| Hamstring `hamstring` | Hit enemies move and attack X% slower for 2 s | S | Elements | Spears, Atgeirs | Axes, Knives, Battleaxes, Bows | 8: 4-5 → 22-24 | Meadows |  |
| Heavy Hand `heavy_hand` | +X% stagger with this weapon, but it swings a third as much slower | S | Might | Maces, Sledges | Greatswords, Battleaxes | 8: 10-13 → 41-45 | Black Forest | 60 |

## Attack speed and cost

| Inscription | Effect | P/S | Essence | Best on | Also on | Tiers | From | Cap |
|---|---|---|---|---|---|---|---|---|
| Seidr Thrift `seidr_thrift` | Attacks with this staff cost X% less eitr | S | Swiftness | staffs | - | 8: 1-2 → 16-18 | Meadows | 30 |
| Blood Thrift `blood_thrift` | Attacks with this staff cost X% less health | S | Swiftness | Blood staffs | - | 8: 1-2 → 16-18 | Meadows | 30 |
| Balanced Grip `balanced_grip` | Attacks with this weapon cost X% less stamina | S | Swiftness | melee | Pickaxes | 8: 2-4 → 22-24 | Meadows | 30 |
| Blood Price `blood_price` | Attacks cost health instead of stamina | S | Swiftness | - | Axes, Battleaxes, Dual axes | on | Meadows |  |
| Quickened `quickened` | +X% attack speed with this weapon | S | Swiftness | melee | Pickaxes | 8: 1-2 → 11-12 | Meadows | 15 |
| Long Reach `long_reach` | +X% melee range | S | Swiftness | Spears, Atgeirs | other melee | 8: 2-3 → 10 | Meadows |  |
| Sweeping Arc `sweeping_arc` | Swing arc X° wider | S | Swiftness | Greatswords, Battleaxes, Sledges, Atgeirs | Swords, Axes, Maces | 8: 2-3 → 15-16 | Meadows |  |

## Leech

| Inscription | Effect | P/S | Essence | Best on | Also on | Tiers | From | Cap |
|---|---|---|---|---|---|---|---|---|
| Blood Drinker `blood_drinker` | Heal X% of the damage your hits deal | P | Guard | melee | - | 8: 0.5-0.8 → 3.6-4 | Swamp | 5 |
| Wind Siphon `wind_siphon` | Hits restore X% of their damage as stamina | P | Swiftness | melee | - | 8: 0.5-0.8 → 3.6-4 | Meadows | 5 |
| Reaper `reaper` | Killing an enemy restores X stamina | S | Swiftness | - | weapons | 8: 3 → 18 | Meadows |  |
| Soul Reaper `soul_reaper` | Killing an enemy restores X eitr | S | Swiftness | staffs | - | 8: 11 → 18 | Meadows |  |

## Ranged and magic

| Inscription | Effect | P/S | Essence | Best on | Also on | Tiers | From | Cap |
|---|---|---|---|---|---|---|---|---|
| Thrifty Quiver `thrifty_quiver` | X% chance that a shot uses no ammunition | S | Swiftness | Bows, Crossbows | - | 8: 5-8 → 44-50 | Meadows | 50 |
| Quick Windlass `quick_windlass` | This crossbow reloads X% faster | S | Swiftness | Crossbows | - | 8: 1-2 → 17-19 | Meadows | 50 |
| Swift Casting `swift_casting` | +X% casting speed with this staff | S | Swiftness | Elemental staffs | Blood staffs | 8: 1-3 → 27-30 | Meadows | 25 |
| True Flight `true_flight` | Projectiles fly X% faster (only items that shoot) | S | Swiftness | Bows, Crossbows | Elemental staffs | 8: 5-8 → 36-40 | Meadows |  |
| Easy Draw `easy_draw` | Drawing this bow drains X% less stamina | S | Swiftness | Bows | - | 8: 2-3 → 17-18 | Meadows | 30 |
| Bursting Shot `bursting_shot` | Shots burst for X% of their damage around the impact | P | Elements | Bows, Crossbows | - | 8: 2-3 → 17-18 | Meadows | 100 |
| Swift String `swift_string` | This bow draws X% faster | S | Swiftness | Bows | - | 8: 2-4 → 22-24 | Meadows | 50 |
| Grave Vigor `grave_vigor` | Creatures summoned with this staff have +X% health | P | Might | Blood staffs | - | 8: 1-3 → 27-30 | Meadows |  |
| Grave-Lord's Command `grave_command` | Creatures summoned with this staff deal +X% damage | P | Might | Blood staffs | - | 8: 1-3 → 27-30 | Meadows |  |
| Twincast `twincast` | Casts every projectile twice, for twice the eitr | S | Elements | Elemental staffs | - | on | Plains |  |
| Volley `volley` | Looses three arrows in a spread, using three | S | Might | Bows | - | on | Plains |  |
| Skirmisher `skirmisher` | Attacking with this weapon slows you X% less | S | Swiftness | Bows | - | 8: 5-8 → 44-50 | Meadows |  |

## Throwing

| Inscription | Effect | P/S | Essence | Best on | Also on | Tiers | From | Cap |
|---|---|---|---|---|---|---|---|---|
| Throwing Grip `throwing_grip` | Secondary attack throws this weapon | S | Swiftness | Axes, Knives | - | on | Meadows |  |
| Returning `returning` | Thrown, this weapon flies back to you | S | Swiftness | Spears | - | on | Swamp |  |
| Bifrost Step `bifrost_step` | A thrown hit carries you to your weapon | S | Swiftness | Spears | - | on | Swamp |  |

## Blocking and parry

| Inscription | Effect | P/S | Essence | Best on | Also on | Tiers | From | Cap |
|---|---|---|---|---|---|---|---|---|
| Stalwart `stalwart` | +X% block armor | P | Guard | shields | melee | 8: 2-4 → 22-24 | Meadows |  |
| Repelling Guard `repelling_guard` | +X% block knockback | S | Guard | Round shields, Tower shields | - | 8: 5-6 → 22-24 | Meadows |  |
| Perfect Guard `perfect_guard` | +X% perfect block bonus (only items that can parry) | P | Guard | Bucklers, Round shields | melee | 8: 2-4 → 22-24 | Meadows |  |
| Tireless Guard `tireless_guard` | Blocking costs X% less stamina | S | Guard | shields | melee | 8: 2-3 → 19-21 | Meadows | 30 |
| Bramblehide `bramblehide` | Melee attackers take X% of the damage they deal to you | P | Guard | Round shields, Tower shields, Chests | - | 8: 2-3 → 13-14 | Meadows |  |
| Mist Veil `mist_veil` | X% chance to avoid a hit | S | Guard | Bucklers, Chests | Capes | 8: 2-3 → 13-14 | Meadows | 15 |
| Lone Blade `lone_blade` | Off-hand empty: blocks with +X% of its attack power | P | Guard | Swords | Axes, Maces, Knives, Spears | 8: 4-6 → 25-28 | Meadows |  |
| Anchored Guard `anchored_guard` | Blocking with this shield: no knockback or stagger | S | Guard | Tower shields | Round shields | on | Meadows |  |
| Keen Guard `keen_guard` | Perfect-block window X ms longer (only items that can parry) | S | Guard | Bucklers | one-handed, Round shields | 8: 40-44 → 92-100 | Meadows | 150 |
| Seidr Riposte `seidr_riposte` | A perfect block restores X eitr (only items that can parry) | S | Swiftness | Bucklers | Round shields | 8: 15-20 → 71-80 | Swamp |  |
| Shield Mend `shield_mend` | Blocking or parrying a hit heals X | S | Guard | Bucklers, Round shields | Tower shields | 8: 1 → 12 | Meadows |  |

## Health and regeneration

| Inscription | Effect | P/S | Essence | Best on | Also on | Tiers | From | Cap |
|---|---|---|---|---|---|---|---|---|
| Vigor `vigor` | +X maximum health | P | Guard | Chests | shields, Helmets, Legs, Capes, Trinkets | 8: 3-6 → 35-40 | Meadows |  |
| Troll Blood `troll_blood` | Health regenerates X% faster | S | Guard | Helmets | Legs, Capes, Trinkets | 8: 2-4 → 22-24 | Meadows | 150 |
| Mending `mending` | Heal X every 10 seconds | S | Guard | Chests | Helmets | 8: 0.2-1.2 → 12-14 | Meadows |  |
| Stout Heart `stout_heart` | +X maximum health, but health regenerates X% slower | P | Guard | Chests | Legs | 8: 4-8 → 51-58 | Swamp |  |
| Purity `purity` | Burning, poison and frost wear off X% faster | S | Elements | Helmets, Trinkets | - | 8: 5-8 → 44-50 | Meadows | 75 |

## Stamina and eitr

| Inscription | Effect | P/S | Essence | Best on | Also on | Tiers | From | Cap |
|---|---|---|---|---|---|---|---|---|
| Endurance `endurance` | +X maximum stamina | P | Swiftness | Legs | Chests, Capes, Trinkets | 8: 3-6 → 35-40 | Meadows |  |
| Wellspring `wellspring` | +X maximum eitr | P | Swiftness | Helmets | staffs, Chests, Capes, Trinkets | 8: 4-8 → 52-60 | Meadows |  |
| Second Wind `second_wind` | Stamina regenerates X% faster | S | Swiftness | Legs | Chests, Capes, Trinkets | 8: 2-4 → 22-24 | Meadows | 100 |
| Seidr Flow `seidr_flow` | Eitr regenerates X% faster | S | Swiftness | staffs, Helmets | Chests, Legs, Capes, Trinkets | 8: 3-5 → 32-36 | Meadows | 100 |
| Restless Mind `restless_mind` | Eitr regenerates X% faster, but maximum eitr is lower by half as much | S | Swiftness | Helmets | Trinkets | 8: 10-17 → 87-100 | Swamp |  |

## Armour and resistances

| Inscription | Effect | P/S | Essence | Best on | Also on | Tiers | From | Cap |
|---|---|---|---|---|---|---|---|---|
| Hardened `hardened` | +X% armor | P | Guard | Helmets, Chests, Legs | Capes | 8: 2-3 → 17-18 | Meadows |  |
| Flameward `flameward` | X% less fire damage taken | S | Elements | Chests, Capes | shields, Helmets, Legs, Trinkets | 8: 1-2 → 16-18 | Meadows | 50 |
| Frostward `frostward` | X% less frost damage taken | S | Elements | Chests, Capes | shields, Helmets, Legs, Trinkets | 8: 1-2 → 16-18 | Meadows | 50 |
| Stormward `stormward` | X% less lightning damage taken | S | Elements | Chests, Capes | shields, Helmets, Legs, Trinkets | 8: 1-2 → 16-18 | Meadows | 50 |
| Venomward `venomward` | X% less poison damage taken | S | Elements | Chests, Capes | shields, Helmets, Legs, Trinkets | 8: 1-2 → 16-18 | Meadows | 50 |
| Elemental Ward `elemental_ward` | X% less fire, frost, lightning and poison damage taken | S | Elements | Capes | Chests | 4: 2-4 → 11-14 | Plains | 50 |
| Padded `padded` | X% less blunt damage taken | S | Guard | Chests | Legs | 8: 1-2 → 16-18 | Meadows | 50 |
| Mailed `mailed` | X% less slash damage taken | S | Guard | Chests | Legs | 8: 1-2 → 16-18 | Meadows | 50 |
| Riveted `riveted` | X% less pierce damage taken | S | Guard | Chests | Legs | 8: 1-2 → 16-18 | Meadows | 50 |
| Ironclad `ironclad` | X% less blunt, slash and pierce damage taken | S | Guard | Chests | Tower shields | 4: 2-4 → 11-14 | Plains | 50 |
| Forsaken Ward `forsaken_ward` | -X% damage taken from bosses | S | Guard | Tower shields, Chests | Helmets, Legs, Capes | 8: 2-3 → 11-12 | Meadows | 40 |
| Ember Skin `ember_skin` | -X% burning and lava damage taken | S | Elements | Legs, Capes | Chests | 8: 3-5 → 23-25 | Meadows | 75 |
| Arrowward `arrowward` | X% less damage from projectiles | S | Guard | Round shields, Tower shields | Helmets, Capes | 8: 2-3 → 15-16 | Meadows | 60 |
| Runic Ward `runic_ward` | After 10 s without damage, a ward absorbs the next X damage | P | Guard | Chests | Round shields | 8: 5-8 → 40-45 | Black Forest |  |
| Resolute `resolute` | You build up X% less stagger | S | Guard | Legs | - | 8: 5-8 → 44-50 | Meadows | 75 |
| Coldblood `coldblood` | Frost slows you X% less | S | Elements | Legs | - | 8: 10-17 → 87-100 | Meadows | 100 |
| Fire Bulwark `bulwark_fire` | Resistant to fire | S | Elements | Capes | - | on | Mistlands |  |
| Frost Bulwark `bulwark_frost` | Resistant to frost | S | Elements | Capes | - | on | Mistlands |  |
| Lightning Bulwark `bulwark_lightning` | Resistant to lightning | S | Elements | Capes | - | on | Mistlands |  |
| Poison Bulwark `bulwark_poison` | Resistant to poison | S | Elements | Capes | - | on | Mistlands |  |

## Movement

| Inscription | Effect | P/S | Essence | Best on | Also on | Tiers | From | Cap |
|---|---|---|---|---|---|---|---|---|
| Evader's Fury `evaders_fury` | Dodging through a melee attack grants +X% damage for 10 s | S | Swiftness | Legs | - | 8: 5-7 → 31-35 | Meadows |  |
| Supple Fit `supple_fit` | No longer slows your movement (only items that slow you) | S | Swiftness | Tower shields, Chests, Legs | Greatswords, Battleaxes, Sledges, Atgeirs, Round shields | on | Meadows |  |
| Fleetfoot `fleetfoot` | You move X% faster | S | Swiftness | Legs | Capes, Trinkets | 8: 1-2 → 11-12 | Meadows | 15 |
| Long Wind `long_wind` | Sprinting costs X% less stamina | S | Swiftness | Legs | - | 8: 4-5 → 22-24 | Meadows | 30 |
| Nimble `nimble` | Dodge rolls cost X% less stamina | S | Swiftness | Legs | Trinkets | 8: 1-2 → 18-20 | Meadows | 30 |
| Windstep `windstep` | Jump once more in the air | S | Swiftness | Legs | - | on | Plains |  |
| Raven's Glide `ravens_glide` | You fall slowly and take no fall damage | S | Swiftness | Capes | - | on | Plains |  |
| Sea Ward `sea_ward` | The ship you steer takes X% less damage | S | Fortune | Capes | - | 8: 5-7 → 31-35 | Meadows | 75 |
| Spring-Heeled `spring_heeled` | You jump X% higher | S | Swiftness | Legs | - | 8: 5-8 → 44-50 | Meadows | 50 |
| Soft Landing `soft_landing` | You take X% less fall damage | S | Swiftness | Capes | - | 8: 5-8 → 36-40 | Meadows | 80 |
| Stride `stride` | You sprint X% faster | S | Swiftness | Legs | - | 8: 3-4 → 17-18 | Meadows | 30 |
| Pack Mule `pack_mule` | You move X% faster while encumbered | S | Fortune | Legs, Utility | - | 8: 6-8 → 32-36 | Meadows | 50 |
| Strong Swimmer `strong_swimmer` | You swim X% faster for X% less stamina | S | Swiftness | Capes | - | 8: 5-8 → 44-50 | Meadows | 50 |
| Shadowmeld `shadowmeld` | While sneaking you are X% harder to see | S | Swiftness | Helmets, Capes | - | 8: 5-8 → 44-50 | Meadows | 75 |
| Fair Winds `fair_winds` | A ship you steer sails X% faster | S | Fortune | Capes | - | 8: 5-8 → 44-50 | Meadows | 50 |

## Weather and comfort

| Inscription | Effect | P/S | Essence | Best on | Also on | Tiers | From | Cap |
|---|---|---|---|---|---|---|---|---|
| Ashen Skin `ashen_skin` | Heat builds up X% slower | S | Elements | Capes | Chests | 8: 15-16 → 33-35 | Plains |  |
| Oilskin `oilskin` | Rain never makes you Wet | S | Fortune | Capes | - | on | Plains |  |
| Emberheart `emberheart` | You never become Cold | S | Fortune | Capes | - | on | Plains |  |
| Hearthbound `hearthbound` | +X comfort | S | Fortune | Capes | - | 2: 1 → 2 | Plains | 3 |
| Hearthlight `hearthlight` | You give off a soft light | S | Fortune | Helmets | - | on | Meadows |  |
| Winterborn `winterborn` | You never become Freezing | S | Elements | Capes | Chests | on | Mountain |  |

## Meads and food

| Inscription | Effect | P/S | Essence | Best on | Also on | Tiers | From | Cap |
|---|---|---|---|---|---|---|---|---|
| Long Brew `long_brew` | Mead effects last X% longer | S | Fortune | Trinkets | - | 8: 5-8 → 36-40 | Meadows | 100 |
| Potent Brew `potent_brew` | Restoring meads restore X% more | S | Fortune | Trinkets | - | 8: 5-7 → 27-30 | Meadows | 50 |
| Bottomless Flask `bottomless_flask` | X% chance a mead is not used up | S | Fortune | Utility | - | 8: 3-4 → 18-20 | Swamp | 50 |
| Hearty Appetite `hearty_appetite` | Food gives X% more health, stamina and eitr | S | Fortune | Chests | - | 8: 2-3 → 14-15 | Meadows | 30 |
| Well Fed `well_fed` | +X% food health regeneration | S | Fortune | Chests | - | 8: 5-7 → 27-30 | Meadows | 50 |
| Deep Rest `deep_rest` | Rested lasts X% longer | S | Fortune | Capes | - | 8: 5-8 → 44-50 | Meadows | 100 |
| Gourmand `gourmand` | Food lasts X% longer | S | Fortune | Chests, Trinkets | - | 8: 5-8 → 44-50 | Meadows | 100 |

## Adrenaline

| Inscription | Effect | P/S | Essence | Best on | Also on | Tiers | From | Cap |
|---|---|---|---|---|---|---|---|---|
| Battle Rush `battle_rush` | Trinket effects last X% longer | P | Guard | Trinkets | - | 8: 5-8 → 36-40 | Meadows | 100 |
| Blood Up `blood_up` | Blocks and parries give X% more adrenaline | S | Guard | shields | Trinkets | 8: 5-8 → 36-40 | Meadows | 100 |

## Charms and fortune

| Inscription | Effect | P/S | Essence | Best on | Also on | Tiers | From | Cap |
|---|---|---|---|---|---|---|---|---|
| Forsaken Favour `forsaken_favour` | Your forsaken power recharges X% faster | S | Fortune | Trinkets | - | 8: 2-4 → 22-24 | Meadows | 30 |
| Brewer's Haste `brewers_haste` | Mead cooldowns are X% shorter | S | Fortune | Trinkets | - | 8: 5-7 → 27-30 | Meadows | 30 |
| Swift Draught `swift_draught` | Healing meads heal at once | S | Fortune | Trinkets | - | on | Swamp |  |
| Magpie `magpie` | Picks up items from X% farther away | S | Fortune | Utility | - | 8: 10-17 → 87-100 | Meadows | 100 |
| Broad Back `broad_back` | +X carrying capacity | P | Fortune | Utility | Capes | 8: 10-20 → 129-150 | Meadows |  |
| Hoardfinder `hoardfinder` | Enemies you kill drop coins and treasure X% more often | S | Fortune | Trinkets, Utility | - | 8: 1-2 → 11-12 | Meadows | 200 |
| Silver Tongue `silver_tongue` | Traders charge you X% less | S | Fortune | Utility | - | 8: 2-3 → 14-15 | Meadows | 30 |
| Fateweaver `fateweaver` | Enemies you kill are X% more likely to drop an extra rune | S | Fortune | Trinkets | Helmets | 8: 5-7 → 31-35 | Meadows | 200 |
| Beast Whisperer `beast_whisperer` | Creatures you tame tame X% faster | S | Fortune | Utility | - | 8: 10-17 → 87-100 | Meadows | 100 |

## Perception and learning

| Inscription | Effect | P/S | Essence | Best on | Also on | Tiers | From | Cap |
|---|---|---|---|---|---|---|---|---|
| Mimir's Insight `mimirs_insight` | All skills level up X% faster | S | Fortune | Helmets | - | 8: 1-2 → 18-20 | Meadows | 100 |
| Huginn's Eye `huginns_eye` | The map reveals X% farther around you | S | Fortune | Helmets | Lights | 8: 1-3 → 27-30 | Meadows | 100 |
| Trophy Taker `trophy_taker` | Enemies you kill drop their trophy X% more often | S | Fortune | Helmets | - | 8: 1-2 → 16-18 | Meadows | 200 |
| Soulbound `soulbound` | Skills lose X% less on death | S | Fortune | Helmets | - | 8: 10-17 → 87-100 | Meadows | 75 |

## Gathering and building

| Inscription | Effect | P/S | Essence | Best on | Also on | Tiers | From | Cap |
|---|---|---|---|---|---|---|---|---|
| Deep Vein `deep_vein` | Rock and ore you break drop X extra | P | Fortune | Pickaxes | - | 2: 1 → 2 | Plains |  |
| Heartwood `heartwood` | Trees and logs you fell drop X extra wood | S | Fortune | Axes, Battleaxes | Dual axes | 4: 1 → 4 | Meadows |  |
| Builder's Reach `builders_reach` | Build and repair X% farther away (only building tools) | P | Fortune | Tools | - | 8: 5-10 → 61-70 | Meadows | 100 |
| Mistbane `mistbane` | Your mist-clearing light clears X% farther | S | Fortune | Utility | - | 4: 25-65 → 183-250 | Meadows | 100 |
| Masterbuilder `masterbuilder` | Build without a crafting station nearby | S | Fortune | Tools | - | on | Deep North |  |
| Timber Bite `timber_bite` | +X% damage to trees and logs | S | Fortune | Axes, Battleaxes | Dual axes | 8: 5-8 → 36-40 | Meadows | 100 |
| Stone Bite `stone_bite` | +X% damage to rock and ore | P | Fortune | Pickaxes | - | 8: 5-8 → 36-40 | Meadows | 100 |
| Butcher's Cut `butchers_cut` | Animals you kill drop X more meat and hide | S | Fortune | Knives | Bows, Tools | 3: 1 → 3 | Meadows |  |
| Patient Line `patient_line` | X% chance a cast keeps its bait | S | Fortune | Fishing rod | - | 8: 5-8 → 36-40 | Meadows | 75 |
| Big Catch `big_catch` | X% better odds of a bigger fish | P | Fortune | Fishing rod | - | 8: 5-8 → 36-40 | Meadows | 100 |
| Steady Reel `steady_reel` | -X% reeling stamina | S | Fortune | Fishing rod | - | 8: 5-7 → 31-35 | Meadows | 60 |
| Thrifty Hands `thrifty_hands` | X% chance crafting uses no materials | P | Fortune | Tools | - | 8: 2-3 → 14-15 | Meadows | 30 |
| Bountiful Forge `bountiful_forge` | X% chance to craft one more | S | Fortune | Tools | - | 8: 2-3 → 11-12 | Swamp | 30 |
| Tireless Hands `tireless_hands` | Building, repairing, tilling and planting cost X% less stamina (only building tools) | S | Fortune | Tools | - | 8: 3-5 → 23-25 | Meadows | 30 |
| Harvester `harvester` | X% chance for picked plants to yield double | S | Fortune | Utility | - | 8: 5-8 → 44-50 | Meadows | 100 |

## Skills

Each adds X levels to its skill: 8 tiers, +1-2 → +16-18 from Meadows gear (Woodcutter's Mastery and Green Thumb +2 → +15). All are suffixes of the Fortune essence, with no cap, and one item holds only one of them.

| Inscription | Gives | Best on | Also on |
|---|---|---|---|
| Blade Mastery `blade_mastery` | +X Swords skill | Swords, Greatswords | - |
| Knife Mastery `knife_mastery` | +X Knives skill | Knives | - |
| Club Mastery `club_mastery` | +X Clubs skill | Maces, Sledges | - |
| Polearm Mastery `polearm_mastery` | +X Polearms skill | Atgeirs | - |
| Spear Mastery `spear_mastery` | +X Spears skill | Spears | - |
| Shield Mastery `shield_mastery` | +X Blocking skill | shields | - |
| Axe Mastery `axe_mastery` | +X Axes skill | Axes, Battleaxes, Dual axes | - |
| Bow Mastery `bow_mastery` | +X Bows skill | Bows | - |
| Crossbow Mastery `crossbow_mastery` | +X Crossbows skill | Crossbows | - |
| Blood Mastery `blood_mastery` | +X Blood Magic skill | Blood staffs | - |
| Artisan's Mastery `artisan_mastery` | +X Crafting and Cooking skills | Tools | - |
| Elemental Mastery `elemental_mastery` | +X Elemental Magic skill | Elemental staffs | - |
| Fist Mastery `fist_mastery` | +X Unarmed skill | Fists | - |
| Miner's Mastery `pick_mastery` | +X Pickaxes skill | Pickaxes | - |
| Angler's Mastery `fishing_mastery` | +X Fishing skill | Fishing rod | - |
| Wanderer's Mastery `wanderer_mastery` | +X Run, Jump, Swim and Sneak skills | Legs | - |
| Woodcutter's Mastery `woodcutting_mastery` | +X Woodcutting skill | Axes, Battleaxes, Dual axes | - |
| Green Thumb `farming_mastery` | +X Farming skill (only farming tools) | Tools | - |

## Item properties

| Inscription | Effect | P/S | Essence | Best on | Also on | Tiers | From | Cap |
|---|---|---|---|---|---|---|---|---|
| Well-Forged `well_forged` | +X% maximum durability (only items with durability) | S | Fortune | - | weapons, staffs, shields, armour, Lights, Pickaxes, Tools | 8: 10-24 → 172-200 | Meadows |  |
| Lightened `lightened` | Weighs X% less | S | Fortune | - | weapons, staffs, shields, Lights, Chests, Legs, Pickaxes, Tools, Fishing rod | 4: 10-17 → 39-50 | Meadows |  |
| Everlasting `everlasting` | Never loses durability (only items with durability) | S | Fortune | - | weapons, staffs, shields, armour, Lights, Pickaxes, Tools | on | Ashlands |  |
| Gossamer `gossamer` | Weighs nothing | S | Fortune | - | weapons, staffs, shields, Lights, Chests, Legs, Pickaxes, Tools, Fishing rod | on | Plains |  |

## No longer roll

Since 0.12.0 these never roll on an item. Items that already have one keep it, and it still works: Beast Slayer, Cruel Opening, Dazing Blows, Ghostwalk, Ironroot, Light Leap, Marshstrider, Mighty Blows, Momentum, Mountain Goat, Nightstalker, Norns' Favour, Pathfinder, Quench, Quick Recovery, Rune-Edged, Sea Slayer, Sealegs, Seidr Siphon, Soft Tread, Spiritward, Steel Rhythm, Wrath. A server can bring one back with a `weight` in its YAML.
