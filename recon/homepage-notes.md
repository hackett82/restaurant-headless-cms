# PF Chang's Homepage Recon Notes

Captured: 2026-04-15  
URL: https://www.pfchangs.com/  
Screenshots: `recon/screenshots/`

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

| Element | Hex |
|---|---|
| `body` background | `#ffffff` |
| `<nav>` / `<header>` | `#000000` |
| Hero carousel container | `#000000` |
| `<footer>` | `#000000` |

### Text Colors

| Context | Hex |
|---|---|
| Body default | `#000000` |
| On dark/hero backgrounds | `#ffffff` |
| Primary link / accent | `#a6262f` (red) |

### Button Colors

| Variant | Background | Text | Border | Border-radius | CSS class |
|---|---|---|---|---|---|
| **Primary red** | `#a6262f` | `#ffffff` | `#a6262f` | `25px` | `button--solid-red` |
| **Gold (hero CTA)** | `#a17c32` | `#000000` | `#cbac57` | `25px` | `button--solid-gold` |
| **Default / secondary** | `#ededed` | `#000000` | `#000000` | — | `button--solid-default` |
| **Nav account button** | `#000000` | `#ffffff` | `#ffffff` | `0px` | `sign-in-status__button` |

### Link Colors
- `#a6262f` — primary navigation / in-content links
- `#ffffff` — links inside dark/black sections
- `#000000` — footer / light-background links

---

## 3. Typography

| Element | Font Family | Size | Weight |
|---|---|---|---|
| `h1` | `"Winsel Variable"` | `50px` | `900` |
| `h2` | `"Winsel Variable"` | `36px` | `700` |
| `h3` | `"Avenir Next Condensed"` | — | — |
| `body` / `p` | `"Avenir Next Condensed", sans-serif` | `18px` | — |
| `nav` / `a` / `li` | `"Avenir Next Condensed", sans-serif` | — | — |

**Font summary:** Two-font system — serif-style display font "Winsel Variable" for all headings, "Avenir Next Condensed" for all body/UI text.

---

## 4. Hero Section Structure

**Type:** Full-bleed carousel/slider with **3 slides** (3 pagination dots visible).

**Container class:** `container slider-container`  
**Background:** `#000000` (fills viewport edge-to-edge)

### Slide composition
- **Slide 1 (active on load):** Full-bleed **video** background. Overlay text: `"Join Us For Wine Wednesday"` (h1, Winsel Variable). Gold CTA button: "Make a Reservation".
- **Slide 2:** Static full-bleed **image** (`/images/default-source/homepage/wine-wed-web.jpg`). Overlay text: same Wine Wednesday copy.  
- **Slide 3:** Static full-bleed image. Overlay text: `"Lunch specials Starting at $13.99*"`.

**Navigation controls:** Left/right arrow buttons (`prev-slide` / `next-slide`) + 3 pagination dots. A "PAUSE" button is visible top-right of the carousel to stop autoplay.

**Verdict:** Video-first hero carousel. Slide 1 autoplays a looping video; subsequent slides are still images. Not a pure video background — it's a JS slider (appears to be Slick or similar).

---

## 5. Promotion / Content Sections Below Hero

Listed top-to-bottom:

### Section 1 — "Flavor in Bloom Menu" (LTO menu card carousel)
- **Layout:** Section heading + horizontally scrollable card row
- **Card count:** 8 dish cards visible (scrollable, more off-screen)
- **Card items:**
  1. Miso Lobster Dumplings
  2. Butternut Squash Dumplings
  3. Mandarin Crunch Salad
  4. Firecracker Shrimp
  5. Miso Glazed Salmon
  6. Chicken With Broccoli
  7. Banana Spring Rolls
  8. New York-Style Cheesecake
- Each card has: dish photo, dish name (h2), "Order Now" red button + "See Details" link
- Navigation arrow visible at right edge

### Section 2 — "Wine Wednesday" (editorial promo)
- **Layout:** Two-column at 1280px — text/CTA left, food photography right
- **CTA:** Red pill button "LEARN MORE"
- Body copy: "Every Wednesday*, enjoy half-price bottles of wine and champagne all day long…"

### Section 3 — "More Flavors. More Rewards." (Rewards sign-up)
- **Layout:** Two-column — rewards badge image left, headline + body + CTA right
- **CTA:** Red pill button "SIGN UP NOW"
- Body copy: "Sign up for 10% back in Chang's Ca$h® on all eligible purchases, free edamame every time you dine-in, a birthday reward, & exclusive VIP surprises!"
- Fine print: "*Terms & conditions apply."

---

## 6. Navigation Links and Order

### Primary (desktop) header — left to right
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
   - Offers → `/offers`
   - Beverages → `/beverages`
6. **Reservations** (red pill button) → `/reservations`
7. **Book Your Event** (red pill button) → `/book-event`
8. **Order Now** (red pill button) → `https://order.pfchangs.com/`
9. **Account icon** (Rewards Login / Sign up) → `/account/sign-in`

### Mobile header (375px)
- Hamburger menu icon (top-right)
- **Order** (red pill button — always visible)
- Logo centered
- Find A Location text link

### Footer links
**Restaurant:** Order Now, Make A Reservation, Rewards, Catering, Gift Cards  
**Company:** About Us, Careers, U.S. Locations, International Locations, Global Opportunities  
**Useful Links:** Media, Blog, FAQ, Contact Us, Grocery  
**Legal:** Terms of Use, Privacy Policy, Site Map, Your Privacy Choices, CA Notice at Collection  
**Social:** Facebook, X (Twitter), Instagram, TikTok  
**App:** App Store, Google Play

---

## 7. Screenshots

| File | Viewport |
|---|---|
| `homepage-1280.png` | 1280 × 800 — desktop full page |
| `homepage-768.png` | 768 × 1024 — tablet full page |
| `homepage-375.png` | 375 × 812 — mobile full page |

---

## 8. Additional Observations

- **Cookie/tracking banner:** A "Tracking technologies notice" bar appears overlaid on the page on first load. Dark background, small text, "X" close button.
- **Console errors:** 13 JS errors on load (likely third-party scripts / analytics). Not structural.
- **Image domain:** Static assets served from `https://www.pfchangs.com/images/default-source/…`
- **Ordering domain:** Separate subdomain — `https://order.pfchangs.com/`
- **Locations domain:** Separate subdomain — `https://locations.pfchangs.com/`
- **Copyright line:** `©2026 P.F. Chang's All rights reserved.`
