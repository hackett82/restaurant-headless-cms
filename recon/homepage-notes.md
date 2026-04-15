# PF Chang's Homepage Recon Notes

Captured: 2026-04-15 (initial) — **Re-captured with live Playwright: 2026-04-15**  
URL: https://www.pfchangs.com/  
Screenshots: `recon/screenshots/`

> **Re-capture method:** Playwright Chrome MCP, 1280×800 initial load → 3 s idle wait →
> full-page scroll to trigger lazy content → 2 s settle → screenshot. Repeated at 768×1024
> and 375×812. Computed styles extracted via `window.getComputedStyle` on live DOM.

---

## 1. Page Metadata

| Field | Value |
|---|---|
| `<title>` | `P.F. Chang's \| Handcrafted Food \| Dine-In, To Go & Catering` |
| `meta[name="description"]` | `Bold Asian flavors, wok-fired classics, and legendary dishes like Chicken Lettuce Wraps, Mongolian Beef and Chang's Spicy Chicken—experience the flavor at P.F. Chang's.` |
| `meta[property="og:description"]` | Same as above |

---

## 2. Color Palette

### Background Colors

| Element | Computed value | Hex |
|---|---|---|
| `body` | `rgb(255, 255, 255)` | `#ffffff` |
| `<header>` element | `rgba(0, 0, 0, 0)` — **transparent** | — |
| `<nav>` element (inside header) | `rgb(0, 0, 0)` | `#000000` |
| Hero carousel container (`.slider-container`) | `rgb(0, 0, 0)` | `#000000` |
| `<footer>` | `rgb(0, 0, 0)` | `#000000` |

> **Correction from initial notes:** The `<header>` element itself has a transparent background.
> The black bar appearance comes from the `<nav>` child element.

### Text Colors

| Context | Computed value | Hex |
|---|---|---|
| Body default (`body`) | `rgb(0, 0, 0)` | `#000000` |
| On dark/hero backgrounds (`p` in hero) | `rgb(255, 255, 255)` | `#ffffff` |
| Primary nav links (`nav a`) | `rgb(166, 38, 47)` | `#a6262f` |

### Button Colors (computed from live DOM)

| Variant | Background | Text | Border-radius | CSS class |
|---|---|---|---|---|
| **Primary red** | `rgb(166, 38, 47)` / `#a6262f` | `#ffffff` | `25px` | `button button--solid-red`, `button button-red` |
| **Gold (hero CTA)** | `rgb(161, 124, 50)` / `#a17c32` | `rgb(0,0,0)` / `#000000` | `25px` | `button button--solid-gold` |
| **Nav account** | `rgba(0,0,0,0)` transparent | `#ffffff` | `0px` | `site-header__button sign-in-status__button` |

> **Note:** Both `button--solid-red` and `button-red` class names are used for red pill buttons
> (e.g. "Reservations", "Book Your Event", "Order Now" all use `button button-red`; mobile
> "Order" uses `button button--solid-red`). Treat as equivalent.

### Link Colors
- `#a6262f` — primary nav links (confirmed computed: `rgb(166, 38, 47)`)
- `#ffffff` — links/text inside dark/black sections
- `#000000` — footer links on black background render white (see footer text color above)

---

## 3. Typography (all values from `window.getComputedStyle`)

| Element | Font Family | Size | Weight | Line-height | Text-transform |
|---|---|---|---|---|---|
| `h1` | `"Winsel Variable"` | `50px` | `900` | `60px` | `uppercase` ⚠️ |
| `h2` | `"Winsel Variable"` | `36px` | `700` | `54px` | `uppercase` ⚠️ |
| `body` / `p` | `"Avenir Next Condensed", sans-serif` | `18px` | `500` | `27px` | `none` |
| `nav a` (nav links) | `"Avenir Next Condensed"` | `18px` | `700` | `27px` | `none` |
| `header` / `footer` | `"Avenir Next Condensed", sans-serif` | `18px` | `400` | `27px` | `none` |
| Buttons (all variants) | `"Avenir Next Condensed"` | `18px` | `500` | `27px` | `uppercase` |

> **Corrections from initial notes:**
> - `h1` and `h2` both have `text-transform: uppercase` — this was missing. All heading text
>   renders uppercased regardless of source case.
> - `body`/`p` font-weight is `500` (medium), not unspecified.
> - Nav links are font-weight `700` (bold), not the base `400`.
> - `h3` was listed without computed evidence — not separately confirmed; assumed same
>   "Avenir Next Condensed" family as body.

**Font summary:** Two-font system. "Winsel Variable" (display, variable-weight) for all
headings — rendered uppercase. "Avenir Next Condensed" for all body, UI, nav, and button text.

---

## 4. Hero Section Structure

**Type:** Full-bleed carousel/slider with **3 slides** (3 pagination dots visible).

**Container:** `<section class="container slider-container">`  
**Background:** `rgb(0,0,0)` / `#000000` (fills viewport edge-to-edge)  
**Slider implementation:** Custom JS (not Slick — classes are `.slides`, `.slide-container`,
`.slide-image`, `.slide-text`, `.prev-slide`, `.next-slide`)

### Slide composition (live content — April 2026)

- **Slide 1 (active on load):** Full-bleed **video** background.
  - Video source: `/videos/default-source/home/pfc-bloom-web.mp4` ("Flavor in Bloom" campaign)
  - Fallback image: `/images/default-source/homepage/wine-wed-web.jpg`
  - Overlay CTA: Gold pill button `"Make a Reservation"` (class `hero-banner__button button button--solid-gold`)
  - ⚠️ **Campaign updated** since initial recon — video is now "Flavor in Bloom", not "Wine Wednesday"
- **Slide 2:** Overlay text: `"Join Us For Wine Wednesday"` (h1). Gold CTA: "Learn More" (`.button--solid-gold`)
- **Slide 3:** Overlay text: `"Lunch Specials Starting at $13.99*"`. Red CTA: "MAKE A RESERVATION" (`.button--solid-red`)

**Navigation controls:** Left/right arrows (`.prev-slide` / `.next-slide`) + 3 pagination dots.
A **PAUSE/PLAY** toggle button (class `video-control button--solid-gold playing`) sits top-right
of the carousel. It renders as gold pill, switches label between "Pause" and "Play".

**Mobile (375px):** Hero renders as a static **image** with the "Flavor in Bloom" branded
text graphic overlaid (cursive headline in gold, food imagery background). No video autoplay
on mobile.

---

## 5. Promotion / Content Sections Below Hero

Listed top-to-bottom as seen in live page:

### Section 1 — "Flavor in Bloom Menu" (LTO menu card carousel)
- **Layout:** Section heading (`h2`, uppercase, Winsel Variable) + horizontally scrollable card row
- **Card count:** 8 dish cards visible (scrollable, more off-screen)
- **Card items (current LTO):**
  1. Miso Lobster Dumplings
  2. Butternut Squash Dumplings
  3. Mandarin Crunch Salad
  4. Firecracker Shrimp
  5. Miso Glazed Salmon
  6. Chicken With Broccoli
  7. Banana Spring Rolls
  8. New York-Style Cheesecake
- Each card: dish photo, dish name (h2), red "Order Now" button + "See Details" link
- Right-edge navigation arrow visible

### Section 2 — "Wine Wednesday" (editorial promo)
- **Layout:** Two-column at 1280px — text/CTA left, food photography right; single-column at ≤768px
- **CTA:** Red pill button `"LEARN MORE"` (`.button--solid-red`)
- Body copy: "Every Wednesday*, enjoy half-price bottles of wine and champagne all day long…"

### Section 3 — "More Flavors. More Rewards." (Rewards sign-up)
- **Layout:** Two-column — rewards badge image left, headline + body + CTA right; single-column at ≤768px
- **CTA:** Red pill button `"SIGN UP NOW"` (`.button--solid-red`)
- Body copy: "Sign up for 10% back in Chang's Ca$h® on all eligible purchases, free edamame every time you dine-in, a birthday reward, & exclusive VIP surprises!"
- Fine print: "*Terms & conditions apply."

---

## 6. Navigation Links and Order

### Primary (desktop) header — left to right (confirmed from live DOM)
1. **Logo** — PF Chang's wordmark (links to `/`)
2. **Find A Location** → `https://locations.pfchangs.com/`
3. **Menu** → `/menu`
4. **Rewards** → `/rewards`
5. **More** (dropdown) → `#`
   - Reservations → `/reservations`
   - Locations → `/locations/`
   - Happy Hour → `/menu/happy-hour`
   - Catering → `/catering`
   - Book Your Event → `/events`
   - Fundraisers → `/fundraiser`
   - Gift Cards → `/gift-cards`
   - Careers → `/careers`
   - ~~Offers → `/offers`~~ — **not present in live DOM**
   - ~~Beverages → `/beverages`~~ — **not present in live DOM**
6. **Reservations** (red pill button) → `/reservations`
7. **Book Your Event** (red pill button) → `/book-event`
8. **Order Now** (red pill button) → `https://order.pfchangs.com/`
9. **Rewards Login / Sign up** (account icon) → `/account/sign-in`

> **Correction:** "Offers" and "Beverages" were listed in initial recon but are **absent** from
> the live DOM nav. Removed.

### Mobile header (375px — confirmed from screenshot)
- PF Chang's wordmark top-left
- **Order** (red pill button, `.button--solid-red`) — always visible, top-right
- Hamburger menu icon (top-right, after Order button)
- **Find A Location** text link below logo

### Footer links (confirmed from screenshot)
**Restaurant:** Order Now, Make A Reservation, Rewards, Catering, Gift Cards  
**Company:** About Us, Careers, U.S. Locations, International Locations, Global Opportunities  
**Useful Links:** Media, Blog, FAQ, Contact Us, Grocery  
**Legal:** Terms of Use, Privacy Policy, Site Map, Your Privacy Choices, CA Notice at Collection  
**Social:** Facebook, X (Twitter), Instagram, TikTok  
**App:** App Store, Google Play  
**Also of interest bar** (above footer columns): Delicious Deals and Rewards Program · Gluten Free Menu Options · Happy Hour Food and Drink Specials Menu

---

## 7. Screenshots

| File | Viewport | Captured |
|---|---|---|
| `homepage-1280.png` | 1280 × 800 — desktop full page | 2026-04-15 live Playwright |
| `homepage-768.png` | 768 × 1024 — tablet full page | 2026-04-15 live Playwright |
| `homepage-375.png` | 375 × 812 — mobile full page | 2026-04-15 live Playwright |

---

## 8. Additional Observations

- **Cookie/tracking banner:** "Tracking technologies notice" bar renders overlaid on the page
  (not below content) on first load. At 768px it expands and pushes layout. Contains red "MENU"
  and "OFFERS" quick-link buttons at 768px. Has an "X" close button.
- **Console errors:** 14 JS errors, 12–18 warnings on load (third-party analytics/tracking).
  Not structural.
- **Video assets domain:** Videos served from `https://www.pfchangs.com/videos/default-source/…`
- **Image assets domain:** Static images from `https://www.pfchangs.com/images/default-source/…`
- **Ordering domain:** Separate subdomain — `https://order.pfchangs.com/`
- **Locations domain:** Separate subdomain — `https://locations.pfchangs.com/`
- **Copyright line:** `©2026 P.F. Chang's All rights reserved.`
- **Mobile hero:** At 375px the Slide 1 video does not autoplay — renders as a branded static
  image with the "Flavor in Bloom" cursive graphic overlay.
