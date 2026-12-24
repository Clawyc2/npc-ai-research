# Catálogo COMPLETO de decisiones — WorldBox 0.51.2 (C# ILSpy)

Fuente: `csharp-0.51.2/DecisionsLibrary.cs` (127 decisiones, leído completo). Generado por `scripts/build_decisions_catalog.py` → `scripts/decisions_catalog.json` (machine-readable).

**Columnas**: `p` = capa NeuroLayer (0 Minimal … 4 Critical). `w` = weight fijo del softmax (`custom` = lambda `weight_calculate_custom`). `cd` = cooldown en segundos de mundo. `chk` = tiene lambda `action_check_launch`. `task` = task_id objetivo (o el propio id si no define). Flags abreviados: `uniq` unique · `ad` only_adult · `hun` only_hungry · `saf` only_safe · `sap` only_sapient · `mob` only_mob · `herd` only_herd · `civ_saf` city_must_be_safe · `cf` cooldown_on_launch_failure · `Lc/Lb/La` list_civ/baby/animal.

## Layer_0_Minimal

| id | p | w | cd | chk | task | flags | fuente |
|---|---|---|---|---|---|---|---|
| `random_move_near_house` | 0 | 0.3 | 30 | ✓ | `random_move_near_house` |  | DecisionsLibrary.cs:1258 |
| `random_move` | 0 | 0.2 | 1 |  | `random_move` |  | DecisionsLibrary.cs:1779 |
| `wait5` | 0 | 0.1 | 10 |  | `wait5` |  | DecisionsLibrary.cs:1796 |
| `bored_sleep` | 0 | 0.05 | 90 |  | `decide_where_to_sleep` | saf civ_saf | DecisionsLibrary.cs:510 |

## Layer_1_Low

| id | p | w | cd | chk | task | flags | fuente |
|---|---|---|---|---|---|---|---|
| `random_swim` | 1 | 2.0 | 10 |  | `random_swim` | uniq | DecisionsLibrary.cs:2017 |
| `warrior_random_move` | 1 | 1.6 | 4 | ✓ | `warrior_random_move` | uniq | DecisionsLibrary.cs:205 |
| `boat_fishing` | 1 | 1.3 | 1 |  | `boat_fishing` | uniq | DecisionsLibrary.cs:1679 |
| `boat_trading` | 1 | 1.3 | 1 |  | `boat_trading` | uniq | DecisionsLibrary.cs:1688 |
| `pollinate` | 1 | 1.3 | 10 | ✓ | `pollinate` | uniq | DecisionsLibrary.cs:1710 |
| `boat_danger_check` | 1 | 1.25 | 5 |  | `boat_danger_check` | uniq | DecisionsLibrary.cs:1652 |
| `boat_check_existence` | 1 | 1.0 | 5 |  | `boat_check_existence` | uniq | DecisionsLibrary.cs:1643 |
| `boat_check_limits` | 1 | 1.0 | 15 |  | `boat_check_limits` | uniq | DecisionsLibrary.cs:1670 |
| `teleport_back_home` | 1 | 1.0 | 60 | ✓ | `teleport_back_home` | uniq | DecisionsLibrary.cs:1962 |
| `polyphasic_sleep` | 1 | 0.8 | 90 |  | `decide_where_to_sleep` | uniq saf civ_saf | DecisionsLibrary.cs:521 |
| `boat_idle` | 1 | 0.75 | 5 |  | `boat_idle` | uniq | DecisionsLibrary.cs:1661 |
| `monophasic_sleep` | 1 | 0.75 | 200 |  | `decide_where_to_sleep` | uniq saf civ_saf | DecisionsLibrary.cs:533 |
| `city_idle_walking` | 1 | 0.5 | 5 | ✓ | `city_idle_walking` | uniq | DecisionsLibrary.cs:1339 |
| `family_group_leave` | 1 | 0.5 | 20 | ✓ | `family_group_leave` | uniq herd ad saf | DecisionsLibrary.cs:465 |
| `random_move_towards_civ_building` | 1 | 0.5 | 10 |  | `random_move_towards_civ_building` | uniq | DecisionsLibrary.cs:2008 |
| `random_teleport` | 1 | 0.5 | 20 |  | `random_teleport` | uniq | DecisionsLibrary.cs:1953 |
| `stay_in_own_home` | 1 | 0.5 | 15 | ✓ | `stay_in_own_home` | Lc | DecisionsLibrary.cs:1370 |
| `random_fun_move` | 1 | 0.2 | 10 |  | `random_fun_move` | La | DecisionsLibrary.cs:1787 |
| `child_play_at_one_spot` | 1 | 0.1 | 5 |  | `child_play_at_one_spot` | Lb | DecisionsLibrary.cs:2053 |
| `child_random_flips` | 1 | 0.1 | 5 |  | `child_random_flips` | Lb | DecisionsLibrary.cs:2044 |
| `child_random_jump` | 1 | 0.1 | 5 |  | `child_random_jump` | Lb | DecisionsLibrary.cs:2062 |

## Layer_2_Moderate

| id | p | w | cd | chk | task | flags | fuente |
|---|---|---|---|---|---|---|---|
| `claim_land` | 2 | custom | 60 | ✓ | `claim_land` | uniq cf | DecisionsLibrary.cs:1460 |
| `king_check_new_city_foundation` | 2 | 3.0 | 60 | ✓ | `king_check_new_city_foundation` | uniq ad | DecisionsLibrary.cs:1096 |
| `try_to_return_to_home_city` | 2 | 3.0 | 15 | ✓ | `try_to_return_to_home_city` | uniq ad | DecisionsLibrary.cs:1236 |
| `reflection` | 2 | 2.5 | 100 | ✓ | `reflection` | uniq | DecisionsLibrary.cs:1844 |
| `check_warrior_transport` | 2 | 2.0 | 6 |  | `check_warrior_transport` | uniq | DecisionsLibrary.cs:231 |
| `bee_create_hive` | 2 | 1.5 | 200 | ✓ | `bee_create_hive` | uniq mob cf | DecisionsLibrary.cs:1738 |
| `bee_find_hive` | 2 | 1.5 | 20 | ✓ | `bee_find_hive` | mob uniq | DecisionsLibrary.cs:1720 |
| `generate_loot` | 2 | 1.5 | 60 | ✓ | `generate_loot` | Lc | DecisionsLibrary.cs:1391 |
| `try_affect_dreams` | 2 | 1.5 | 120 |  | `try_affect_dreams` | ad uniq | DecisionsLibrary.cs:1289 |
| `try_new_plot` | 2 | 1.5 | 40 | ✓ | `try_new_plot` | Lc ad saf | DecisionsLibrary.cs:1062 |
| `try_to_launch_fireworks` | 2 | 1.5 | 60 | ✓ | `try_to_launch_fireworks` | uniq | DecisionsLibrary.cs:1834 |
| `try_to_poop` | 2 | 1.5 | 60 | ✓ | `try_to_poop` | uniq | DecisionsLibrary.cs:1817 |
| `try_to_take_city_item` | 2 | 1.5 | 180 | ✓ | `try_to_take_city_item` | uniq ad | DecisionsLibrary.cs:1299 |
| `warrior_army_captain_waiting` | 2 | 1.5 | 20 | ✓ | `warrior_army_captain_waiting` | uniq | DecisionsLibrary.cs:116 |
| `warrior_army_leader_move_random` | 2 | 1.5 | 1 | ✓ | `warrior_army_leader_move_random` | uniq | DecisionsLibrary.cs:137 |
| `boat_transport_check` | 2 | 1.3 | 1 |  | `boat_transport_check` | uniq | DecisionsLibrary.cs:1697 |
| `warrior_army_captain_idle_walking_city` | 2 | 1.3 | 20 | ✓ | `warrior_army_captain_idle_walking_city` | uniq | DecisionsLibrary.cs:95 |
| `warrior_train_with_dummy` | 2 | 1.1 | 100 | ✓ | `warrior_train_with_dummy` | uniq civ_saf | DecisionsLibrary.cs:240 |
| `build_civ_city_here` | 2 | 1.0 | 60 | ✓ | `build_civ_city_here` | ad uniq | DecisionsLibrary.cs:393 |
| `check_join_city` | 2 | 1.0 | 10 | ✓ | `check_join_city` | uniq | DecisionsLibrary.cs:355 |
| `check_join_empty_nearby_city` | 2 | 1.0 | 10 | ✓ | `check_join_empty_nearby_city` | uniq | DecisionsLibrary.cs:376 |
| `king_change_kingdom_culture` | 2 | 1.0 | 10 | ✓ | `king_change_kingdom_culture` | uniq | DecisionsLibrary.cs:1131 |
| `king_change_kingdom_language` | 2 | 1.0 | 10 | ✓ | `king_change_kingdom_language` | uniq | DecisionsLibrary.cs:1114 |
| `king_change_kingdom_religion` | 2 | 1.0 | 10 | ✓ | `king_change_kingdom_religion` | uniq | DecisionsLibrary.cs:1148 |
| `leader_change_city_culture` | 2 | 1.0 | 10 | ✓ | `leader_change_city_culture` | uniq | DecisionsLibrary.cs:1190 |
| `leader_change_city_language` | 2 | 1.0 | 10 | ✓ | `leader_change_city_language` | uniq | DecisionsLibrary.cs:1169 |
| `leader_change_city_religion` | 2 | 1.0 | 10 | ✓ | `leader_change_city_religion` | uniq | DecisionsLibrary.cs:1211 |
| `sleep_at_dark_age` | 2 | 1.0 | 30 | ✓ | `decide_where_to_sleep` | uniq saf civ_saf | DecisionsLibrary.cs:558 |
| `sleep_at_light_age` | 2 | 1.0 | 30 | ✓ | `decide_where_to_sleep` | uniq saf civ_saf | DecisionsLibrary.cs:584 |
| `sleep_at_winter_age` | 2 | 1.0 | 30 | ✓ | `decide_where_to_sleep` | uniq saf civ_saf | DecisionsLibrary.cs:545 |
| `sleep_when_not_chaos_age` | 2 | 1.0 | 30 | ✓ | `decide_where_to_sleep` | uniq saf civ_saf | DecisionsLibrary.cs:571 |
| `try_to_read` | 2 | 1.0 | 120 | ✓ | `try_to_read` | ad uniq | DecisionsLibrary.cs:1267 |
| `try_to_steal_money` | 2 | 1.0 | 60 | ✓ | `try_to_steal_money` | uniq | DecisionsLibrary.cs:1871 |
| `family_alpha_move` | 2 | 0.8 | 200 | ✓ | `family_alpha_move` | uniq herd | DecisionsLibrary.cs:429 |
| `check_warrior_limit` | 2 | 0.7 | 60 | ✓ | `check_warrior_limit` | uniq | DecisionsLibrary.cs:57 |
| `family_group_follow` | 2 | 0.7 | 5 | ✓ | `family_group_follow` | uniq herd | DecisionsLibrary.cs:447 |
| `check_city_destroyed` | 2 | 0.5 | 10 | ✓ | `check_city_destroyed` | Lc | DecisionsLibrary.cs:1518 |
| `check_cure` | 2 | 0.5 | 15 | ✓ | `check_cure` | uniq | DecisionsLibrary.cs:1988 |
| `check_heal` | 2 | 0.5 | 5 |  | `check_heal` | uniq | DecisionsLibrary.cs:1926 |
| `find_house` | 2 | 0.5 | 10 | ✓ | `find_house` | uniq | DecisionsLibrary.cs:1595 |
| `make_skeleton` | 2 | 0.5 | 10 |  | `make_skeleton` | uniq | DecisionsLibrary.cs:1935 |
| `socialize_initial_check` | 2 | 0.5 | 30 | ✓ | `socialize_initial_check` | uniq cf | DecisionsLibrary.cs:845 |
| `spawn_fertilizer` | 2 | 0.5 | 10 |  | `spawn_fertilizer` | uniq | DecisionsLibrary.cs:1944 |
| `make_items` | 2 | 0.4 | 90 | ✓ | `make_items` | uniq ad | DecisionsLibrary.cs:1317 |
| `repair_equipment` | 2 | 0.3 | 300 | ✓ | `repair_equipment` | uniq | DecisionsLibrary.cs:1622 |
| `replenish_energy` | 2 | 0.3 | 30 | ✓ | `replenish_energy` | uniq | DecisionsLibrary.cs:1605 |
| `child_follow_parent` | 2 | 0.2 | 10 | ✓ | `child_follow_parent` | uniq | DecisionsLibrary.cs:2071 |

## Layer_3_High

| id | p | w | cd | chk | task | flags | fuente |
|---|---|---|---|---|---|---|---|
| `asexual_reproduction_budding` | 3 | custom | 50 | ✓ | `asexual_reproduction_budding` | uniq cf ad | DecisionsLibrary.cs:962 |
| `asexual_reproduction_divine` | 3 | custom | 60 | ✓ | `asexual_reproduction_divine` | uniq cf ad | DecisionsLibrary.cs:890 |
| `asexual_reproduction_fission` | 3 | custom | 20 | ✓ | `asexual_reproduction_fission` | uniq cf ad | DecisionsLibrary.cs:938 |
| `asexual_reproduction_parthenogenesis` | 3 | custom | 40 | ✓ | `asexual_reproduction_parthenogenesis` | uniq cf ad | DecisionsLibrary.cs:986 |
| `asexual_reproduction_spores` | 3 | custom | 60 | ✓ | `asexual_reproduction_spores` | uniq cf ad | DecisionsLibrary.cs:1010 |
| `find_city_job` | 3 | custom | 50 | ✓ | `find_city_job` | uniq | DecisionsLibrary.cs:1419 |
| `sexual_reproduction_try` | 3 | custom | 20 | ✓ | `sexual_reproduction_try` | uniq cf ad saf civ_saf | DecisionsLibrary.cs:860 |
| `status_soul_harvested` | 3 | custom | 40 | ✓ | `status_soul_harvested` | uniq cf saf | DecisionsLibrary.cs:922 |
| `check_plot` | 3 | 5.0 | 3 | ✓ | `check_plot` | saf uniq | DecisionsLibrary.cs:1081 |
| `run_away_being_sus` | 3 | 5.0 | 10 | ✓ | `run_away` | uniq | DecisionsLibrary.cs:830 |
| `warrior_army_follow_leader` | 3 | 5.0 | 1 | ✓ | `warrior_army_follow_leader` | uniq | DecisionsLibrary.cs:175 |
| `follow_desire_target` | 3 | 4.0 | 5 |  | `follow_desire_target` | uniq | DecisionsLibrary.cs:1808 |
| `put_out_fire` | 3 | 4.0 | 1 | ✓ | `put_out_fire` | cf uniq | DecisionsLibrary.cs:1478 |
| `run_away` | 3 | 3.1 | 10 | ✓ | `run_away` | uniq | DecisionsLibrary.cs:813 |
| `store_resources` | 3 | 3.1 | 5 | ✓ | `store_resources` | uniq | DecisionsLibrary.cs:1349 |
| `banish_unruly_clan_members` | 3 | 3.0 | 200 | ✓ | `banish_unruly_clan_members` | uniq | DecisionsLibrary.cs:1905 |
| `check_if_stuck_on_small_land` | 3 | 3.0 | 90 | ✓ | `check_if_stuck_on_small_land` |  | DecisionsLibrary.cs:804 |
| `kill_unruly_clan_members` | 3 | 3.0 | 200 | ✓ | `kill_unruly_clan_members` | uniq | DecisionsLibrary.cs:1888 |
| `warrior_try_join_army_group` | 3 | 3.0 | 5 | ✓ | `warrior_try_join_army_group` | uniq | DecisionsLibrary.cs:40 |
| `city_walking_to_danger_zone` | 3 | 2.7 | 5 | ✓ | `city_walking_to_danger_zone` | uniq | DecisionsLibrary.cs:74 |
| `try_to_eat_city_food` | 3 | 2.6 | 10 | ✓ | `try_to_eat_city_food` | uniq hun | DecisionsLibrary.cs:1401 |
| `give_tax` | 3 | 2.55 | 90 | ✓ | `give_tax` | cf uniq | DecisionsLibrary.cs:1500 |
| `asexual_reproduction_vegetative` | 3 | 2.5 | 30 | ✓ | `asexual_reproduction_vegetative` | uniq cf ad | DecisionsLibrary.cs:1034 |
| `madness_random_emotion` | 3 | 2.5 | 60 | ✓ | `madness_random_emotion` | uniq | DecisionsLibrary.cs:1854 |
| `family_check_existence` | 3 | 2.0 | 60 | ✓ | `family_check_existence` | uniq | DecisionsLibrary.cs:419 |
| `run_away_from_carnivore` | 3 | 2.0 | 10 | ✓ | `run_away_from_carnivore` | uniq | DecisionsLibrary.cs:782 |
| `warrior_army_leader_move_to_attack_target` | 3 | 2.0 | 1 | ✓ | `warrior_army_leader_move_to_attack_target` | uniq | DecisionsLibrary.cs:154 |
| `check_lover_city` | 3 | 1.5 | 30 | ✓ | `check_lover_city` | ad uniq | DecisionsLibrary.cs:1539 |
| `find_lover` | 3 | 1.5 | 50 | ✓ | `find_lover` | ad uniq | DecisionsLibrary.cs:1577 |
| `attack_golden_brain` | 3 | 1.0 | 60 |  | `attack_golden_brain` | mob uniq | DecisionsLibrary.cs:2030 |
| `diet_algae` | 3 | 1.0 | 10 |  | `diet_algae` | uniq saf hun | DecisionsLibrary.cs:634 |
| `diet_crops` | 3 | 1.0 | 10 |  | `diet_crops` | uniq saf hun | DecisionsLibrary.cs:689 |
| `diet_fish` | 3 | 1.0 | 10 |  | `diet_fish` | uniq saf hun | DecisionsLibrary.cs:645 |
| `diet_flowers` | 3 | 1.0 | 10 |  | `diet_flowers` | uniq saf hun | DecisionsLibrary.cs:667 |
| `diet_fruits` | 3 | 1.0 | 10 |  | `diet_fruits` | uniq saf hun | DecisionsLibrary.cs:656 |
| `diet_grass` | 3 | 1.0 | 20 |  | `diet_grass` | uniq saf hun | DecisionsLibrary.cs:711 |
| `diet_minerals` | 3 | 1.0 | 10 |  | `diet_minerals` | uniq saf hun | DecisionsLibrary.cs:623 |
| `diet_nectar` | 3 | 1.0 | 10 |  | `diet_nectar` | uniq saf hun | DecisionsLibrary.cs:678 |
| `diet_tiles` | 3 | 1.0 | 10 |  | `diet_tiles` | uniq saf hun | DecisionsLibrary.cs:612 |
| `diet_vegetation` | 3 | 1.0 | 10 |  | `diet_vegetation` | uniq saf hun | DecisionsLibrary.cs:700 |
| `diet_wood` | 3 | 1.0 | 30 |  | `diet_wood` | uniq saf hun | DecisionsLibrary.cs:601 |
| `try_to_start_new_civilization` | 3 | 1.0 | 30 | ✓ | `try_to_start_new_civilization` | cf uniq sap saf ad | DecisionsLibrary.cs:319 |
| `diet_blood` | 3 | 0.96 | 55 |  | `diet_blood` | uniq saf hun cf | DecisionsLibrary.cs:734 |
| `diet_meat` | 3 | 0.96 | 55 |  | `diet_meat` | uniq saf hun cf | DecisionsLibrary.cs:722 |
| `diet_meat_insect` | 3 | 0.96 | 55 |  | `diet_meat_insect` | uniq saf hun cf | DecisionsLibrary.cs:746 |
| `burn_tumors` | 3 | 0.5 | 10 | ✓ | `burn_tumors` | uniq | DecisionsLibrary.cs:1998 |
| `diet_same_species` | 3 | 0.3 | 60 | ✓ | `diet_same_species` | uniq saf hun cf | DecisionsLibrary.cs:758 |
| `family_group_join_or_new_herd` | 3 | 0.3 | 60 | ✓ | `family_group_join_or_new_herd` | herd | DecisionsLibrary.cs:489 |
| `check_swearing` | 3 | 0.1 | 60 | ✓ | `swearing` | cf uniq | DecisionsLibrary.cs:266 |

## Layer_4_Critical

| id | p | w | cd | chk | task | flags | fuente |
|---|---|---|---|---|---|---|---|
| `run_to_water_when_on_fire` | 4 | 5.0 | 1 | ✓ | `run_to_water_when_on_fire` | uniq | DecisionsLibrary.cs:305 |
| `move_to_water` | 4 | 4.0 | 1 | ✓ | `move_to_water` |  | DecisionsLibrary.cs:1770 |
| `swim_to_island` | 4 | 4.0 | 1 | ✓ | `swim_to_island` |  | DecisionsLibrary.cs:1761 |
| `status_confused` | 4 | 3.5 | 1 |  | `status_confused` | uniq | DecisionsLibrary.cs:296 |
| `do_tantrum` | 4 | 3.0 | 1 |  | `do_tantrum` | uniq | DecisionsLibrary.cs:278 |
| `possessed_following` | 4 | 3.0 | 1 |  | `possessed_following` | uniq | DecisionsLibrary.cs:287 |
