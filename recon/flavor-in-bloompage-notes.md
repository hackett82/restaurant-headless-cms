# PF Chang's — Flavor in Bloom Menu Page Recon Notes

Captured: 2026-04-24  
URL: https://www.pfchangs.com/menu/flavor-in-bloom-menu  
Screenshots: `recon/screenshots/flavor-in-bloom-1280.png`, `flavor-in-bloom-768.png`, `flavor-in-bloom-375.png`

> **Capture method:** Playwright Chrome MCP, 1280×900 initial → 3 s idle wait → screenshot.
> Repeated at 768×1024 and 375×812. Computed styles extracted via `window.getComputedStyle` on live DOM.

---

## 1. Page Metadata

| Field | Value |
|---|---|
| `<title>` | `P.F. Chang's \| Flavor in Bloom Menu` |
| `meta[name="description"]` | `View our iconic menu. Find everything from our P.F. Chang's Lettuce Wraps to hand-rolled sushi and dim sum.` |
| `<link rel="canonical">` | `https://www.pfchangs.com/menu/flavor-in-bloom-menu` |

---

## 2. Breadcrumb Structure

DOM class: `.breadcrumbs` wrapping `<ol class="breadcrumbs__list">`  
Each step: `<li class="breadcrumbs__item">` — active step has class `breadcrumbs__item active`

| Position | Label | href | Active? |
|---|---|---|---|
| 1 | P.F. Chang's | `/` | no |
| 2 | Menu | `/menu` | no |
| 3 | Flavor in Bloom Menu | — | yes (no anchor) |

Separator: `>` (rendered via CSS `::before` or `›` character — visible in screenshot between items)

SvelteKit route implied: `src/routes/menu/flavor-in-bloom-menu/+page.svelte`

---

## 3. Color Palette

| Token | Computed value | Hex |
|---|---|---|
| `--pfc-red` | `rgb(166, 38, 47)` | `#a6262f` |
| `body` background | `rgb(255, 255, 255)` | `#ffffff` |
| `body` text | `rgb(0, 0, 0)` | `#000000` |
| `h1 (.food-category__title)` text | `rgb(0, 0, 0)` | `#000000` |
| `h1` bottom border | `2px solid rgb(166, 38, 47)` | `#a6262f` |
| body paragraph text | `rgb(0, 0, 0)` | `#000000` |
| `.food-items__title` (h3) text | `rgb(0, 0, 0)` | `#000000` |
| `.btn.button--solid-default` bg (Order Now) | `rgb(237, 237, 237)` | `#ededed` |
| `.btn.button--solid-default` text | `rgb(0, 0, 0)` | `#000000` |
| `.btn.button--solid-white` bg (See Details) | `rgba(0, 0, 0, 0)` | transparent |
| `.btn.button--solid-white` text | `rgb(0, 0, 0)` | `#000000` |
| "Back to Main Menu" strip background | `rgb(166, 38, 47)` | `#a6262f` |
| "Back to Main Menu" link text | `rgb(255, 255, 255)` | `#ffffff` |

---

## 4. Typography

| Element | font-family | font-size | font-weight | line-height | text-transform | font-style |
|---|---|---|---|---|---|---|
| `body` | `"Avenir Next Condensed", sans-serif` | 18px | 400 | 27px | none | normal |
| `h1` (`.food-category__title`) | `"Winsel Variable"` | 24px | 900 | 28.8px | uppercase | normal |
| `p` (body paragraph) | `"Avenir Next Condensed"` | 18px | 500 | 27px | none | normal |
| `.food-items__title` (h3, item name) | `"Avenir Next Condensed"` | 16px | 700 | 19.2px | none | normal |
| `nav a` | `"Avenir Next Condensed"` | 18px | 700 | — | none | normal |
| `.btn.button--solid-default` (Order Now) | inherited | 16px | 600 | — | — | normal |
| `.btn.button--solid-white` (See Details) | inherited | 16px | 600 | — | — | normal |
| `.food-legend__text` (disclaimer italic) | inherited | 16px | 500 | — | — | italic |
| `.disclaimer` (GF disclaimer) | inherited | 16px | 500 | — | — | italic |
| page description `.px-4` | inherited | 18px | 500 | 27px | none | normal |

Note: `h2` was not found on this page — only `h1` for the section title.

---

## 5. Spacing

### Page heading (`h1.food-category__title`)
| Property | Value |
|---|---|
| margin-top | 20px |
| margin-bottom | 10px |
| border-bottom | `2px solid #a6262f` |

### Menu item card (`.food-items__item`)
| Property | Value |
|---|---|
| margin | `0px 30px 20px 30px` |
| border-radius | 5px |
| width | 315px |
| background-color | `#ffffff` |

### Item image (`.food-item-img`)
| Property | Value |
|---|---|
| width | 315px |
| height | 210px |
| object-fit | fill |
| border-radius | 0px |

### Item card footer (`.food-items__footer`)
| Property | Value |
|---|---|
| padding | `6px 6px 6px 6px` |
| width | 315px |

### Card action buttons (`.btn.button--solid-default`, `.btn.button--solid-white`)
| Property | Value |
|---|---|
| padding | 10px |
| border-radius | 4px |
| font-size | 16px |
| font-weight | 600 |

### "Back to Main Menu" strip
| Property | Value |
|---|---|
| link class | `food-details__back-link text-white text-underline` |
| link display | inline-block |
| link padding | `10px 9px` |
| parent background | `rgb(166, 38, 47)` → `#a6262f` |
| text color | `#ffffff` |
| text-align (link) | center |

---

## 6. Page Structure (Layout)

```
<header> (site header — transparent; contains black <nav>)
<main>
  <nav class="breadcrumbs">   ← breadcrumb: P.F. Chang's > Menu > Flavor in Bloom Menu
  <h1 class="food-category__title">FLAVOR IN BLOOM MENU</h1>
    (2px solid #a6262f bottom border)
  <p class="px-4">             ← page description, text-align: center
  <ul class="food-items__list menu-list">   ← grid of cards
    <li class="food-items__item">           ← each card (315×210 image + footer)
      <img class="food-item-img" …>
      <div class="food-items__footer">
        <h3 class="food-items__title">…</h3>
        <div class="food-icons">  ← spicy / vegetarian / GFO icons
        <div>
          <a class="btn button--solid-default">Order Now</a>
          <a class="btn button--solid-white">See Details</a>
        </div>
      </div>
    </li>
    …
  </ul>
  <ul class="food-legend">     ← NEW / Spicy / Vegetarian / GFO legend
  <p class="food-legend__text">  ← raw/undercooked disclaimer (italic)
  <div>                        ← "Back to Main Menu" strip
    <a class="food-details__back-link …" href="/menu">Back to Main Menu</a>
  </div>
  <p class="disclaimer …">     ← GF disclaimer (italic)
</main>
<section class="be-section">   ← "Also of interest" bar
<footer>
```

At 768px: cookie banner expands and injects red MENU and OFFERS quick-link buttons (same pattern as homepage).  
At 375px: 1-column card layout; cookie banner overlaps content until dismissed.

---

## 7. Menu Items (Content Inventory)

8 items total on this LTO page.

| # | Title | Dietary flags | Image URL |
|---|---|---|---|
| 1 | Miso Lobster Dumplings | — | `https://www.pfchangs.com/images/default-source/menu/new-holiday-menu/miso-lobster-dumpling-new.jpg?sfvrsn=926d5c41_5` |
| 2 | Butternut Squash Dumplings | — | `https://www.pfchangs.com/images/default-source/menu/new-holiday-menu/butternut-squash-dumpling.jpg?sfvrsn=ef0f24fe_1` |
| 3 | Mandarin Crunch Salad | — | `https://www.pfchangs.com/images/default-source/menu/salads-soups/mandarincrunchsalad.jpg?sfvrsn=a38a9d43_8` |
| 4 | Firecracker Shrimp | Spicy | `https://www.pfchangs.com/images/default-source/menu/main-entres/firecracker_shrimp_1200x800.jpg?sfvrsn=831ab588_3` |
| 5 | Miso Glazed Salmon* | — | `https://www.pfchangs.com/images/default-source/menu/main-entres/misoglazedsalmon-1200x800213e2546-2aaf-40c0-a743-d6611637abf5.jpg?sfvrsn=76904e31_5` |
| 6 | Chicken With Broccoli | GFO | `https://www.pfchangs.com/images/default-source/menu/main-entres/chicken_w_broccoli_1200x800.jpg?sfvrsn=3776ea45_1` |
| 7 | Banana Spring Rolls | — | `https://www.pfchangs.com/images/default-source/menu/dessert/banana-spring-rolls9a697d9f-ddc7-4685-ba6c-9d6e3678109c.jpg?sfvrsn=2d1a3933_9` |
| 8 | New York-Style Cheesecake | — | `https://www.pfchangs.com/images/default-source/menu/dessert/new-york-style-cheesecake34eab6d6-30a8-4153-b273-1cc4fbdea528.jpg?sfvrsn=c62cf1ed_9` |

`*` = may be served raw/undercooked (raw-item disclaimer applies)

### Dietary icon assets (live site paths)
| Icon | img src |
|---|---|
| Spicy | `/ResourcePackages/PFC/assets/dist/images/icon-spicy.png` |
| Vegetarian | `/ResourcePackages/PFC/assets/dist/images/icon-veg.png` |
| GFO | `/ResourcePackages/PFC/assets/dist/images/icon-gfo.png` |
| NEW | `/ResourcePackages/PFC/assets/dist/images/icon-new.png` |

---

## 8. CTA Buttons

| Button | Class | Text | href | Behavior |
|---|---|---|---|---|
| Order Now | `.btn.button--solid-default` | "Order Now" | `https://pfchangsmenu.olo.com/` | External Olo link (per-item) |
| See Details | `.btn.button--solid-white` | "See Details" | `/menu/flavor-in-bloom-menu/{item-slug}` | Detail page per item |
| Back to Main Menu | `.food-details__back-link text-white text-underline` | "Back to Main Menu" | `/menu` | Internal nav |

---

## 9. Page Description Text (Exact)

> Celebrate the season with P.F. Chang's, a limited-time menu inspired by cherry blossom season. Fresh, vibrant flavors and delicate seasonal touches capture the spirit of renewal delivering a bright taste of spring in every bite.

---

## 10. Legend / Key

| Icon class | Label |
|---|---|
| `food-new-icon` | NEW (icon only, no text label) |
| `food-spicy-icon` | Spicy |
| `food-veg-icon` | Vegetarian |
| `food-gfo-icon` | Gluten-free option available upon request |

Disclaimer text (italic, 16px):  
`*These items are cooked to order and may be served raw or undercooked. Consuming raw or undercooked meats, poultry, seafood, shellfish or eggs may increase your risk of food borne illness.`

GF disclaimer (italic, 16px):  
`**Gluten-free items are made with gluten-free ingredients and prepared following gluten-free procedures. While we take steps to avoid cross-contact, please tell our team about any allergy or sensitivity.`

---

## 11. "Also of Interest" Bar

Sits above the footer, identical to homepage pattern.

| Link text | href |
|---|---|
| Delicious Deals and Rewards Program | `https://www.pfchangs.com/offers` |
| Gluten Free Menu Options | `https://www.pfchangs.com/menu/gluten-free` |
| Happy Hour Food and Drink Specials Menu | `https://www.pfchangs.com/menu/happy-hour` |
