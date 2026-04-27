# PF Chang's — Appetizers Menu Page Recon Notes

Captured: 2026-04-27
URL: https://www.pfchangs.com/menu/appetizers
Screenshots: not captured — Playwright MCP server was not running during this session.
Content captured via WebFetch against the live site.

---

## 1. Page Metadata

| Field | Value |
|---|---|
| Page title (h1) | `Appetizers` |
| Category description | `The perfect start to every meal at P.F. Chang's. Try our famous Chang's Chicken Lettuce Wraps or add a little spice to your meal with the Dynamite Shrimp.` |

---

## 2. Menu Items (Content Inventory)

13 items total on this category page.

| # | Title | Dietary Flags | Slug | Image URL | Order URL |
|---|---|---|---|---|---|
| 1 | Miso Lobster Dumplings | New | `miso-lobster-dumplings` | `/images/default-source/menu/new-holiday-menu/miso-lobster-dumpling-new.jpg` | `https://pfchangsmenu.olo.com/` |
| 2 | Butternut Squash Dumplings | New | `butternut-squash-dumplings` | `/images/default-source/menu/new-holiday-menu/butternut-squash-dumpling.jpg` | `https://pfchangsmenu.olo.com/` |
| 3 | Veggie Spring Rolls | — | `veggie-spring-rolls` | `/images/default-source/menu/appetizers/vegetable_spring_rolls_1200x800.jpg` | `https://pfchangsmenu.olo.com/` |
| 4 | Chang's Lettuce Wraps | Vegetarian, GFO | `changs-lettuce-wraps` | `/images/default-source/menu/appetizers/chicken-lettuce-wraps-new.jpg` | `https://pfchangsmenu.olo.com/` |
| 5 | Edamame | Vegetarian | `edamame` | `/images/default-source/menu/appetizers/edamame-1200x800dbef9f14-40fc-4cdc-a6ad-ea230154975d.jpg` | `https://pfchangsmenu.olo.com/` |
| 6 | Crispy Green Beans | — | `crispy-green-beans` | `/images/default-source/menu/appetizers/crispygreenbeans-1200x800f57761e2-2fa2-4583-8d5e-c048e2c811c1.jpg` | `https://pfchangsmenu.olo.com/` |
| 7 | Pork Egg Rolls | — | `pork-egg-rolls` | `/images/default-source/menu/appetizers/pork_egg_rolls_1200x800.jpg` | `https://pfchangsmenu.olo.com/` |
| 8 | Dynamite Shrimp | Spicy | `dynamite-shrimp` | `/images/default-source/menu/appetizers/dynamiteshrimp-1200x800471afeff-6d74-45fa-9d79-c2c69b320326.jpg` | `https://pfchangsmenu.olo.com/` |
| 9 | Pork Dumplings | — | `pork-dumplings` | `/images/default-source/menu/appetizers/pork_dumplings_1200x800.jpg` | `https://pfchangsmenu.olo.com/` |
| 10 | Shrimp Dumplings | — | `shrimp-dumplings` | `/images/default-source/about-us/shrimp_dumplings_1200x800.jpg` | `https://pfchangsmenu.olo.com/` |
| 11 | Crab Wontons | — | `crab-wontons` | `/images/default-source/menu/appetizers/crab_wontons_1200x800.jpg` | `https://pfchangsmenu.olo.com/` |
| 12 | BBQ Pork Spare Ribs | — | `bbq-pork-spare-ribs` | `/images/default-source/menu/appetizers/bbq_pork_spare_ribs_1200x800.jpg` | `https://pfchangsmenu.olo.com/` |
| 13 | Northern-Style Pork Spare Ribs | — | `northern-style-pork-spare-ribs` | `/images/default-source/menu/appetizers/northernstylespareribs-1200x8004171133c-9df6-48ae-8155-71eaf43ec282.jpg` | `https://pfchangsmenu.olo.com/` |

Notes:
- Items 1–2 (Miso Lobster Dumplings, Butternut Squash Dumplings) are LTO/New items also present in the Flavor in Bloom LTO section.
  The FoodItem schema uses a single FoodCategoryId FK — these items belong to Appetizers as their canonical category.
- Item 4 slug sanitized from `chang's-lettuce-wraps` (apostrophe) → `changs-lettuce-wraps`.
- Item 10 image is served from `/about-us/` path (not `/appetizers/`) — this is correct per live site.
- All image paths are relative to `https://www.pfchangs.com`.

---

## 3. See Details URL Pattern

`/menu/appetizers/{item-slug}` — e.g. `/menu/appetizers/miso-lobster-dumplings`

---

## 4. Dietary Legend

| Icon | Meaning | FoodItem field |
|---|---|---|
| NEW | New item | `IsNew` |
| Spicy flame | Spicy | `IsSpicy` |
| Leaf/Veg | Vegetarian | `IsVegetarian` |
| GFO wheat | Gluten-free option available | `HasGlutenFreeOption` |
