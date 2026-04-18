# Cookie Consent Banner — Playwright Recon Notes
Captured: 2026-04-18 from https://www.pfchangs.com (Chromium, fresh cookie state)

---

## Banner Structure

The live site uses the **Truyo** consent management platform.

### DOM Element
```html
<div id="truyo-consent-module" class="sticky-footer d-flex justify-content-between"
     style="background-color: rgb(166, 38, 47); color: rgb(255, 255, 255); font-size: 10px;">

  <!-- Left: tracking notice text -->
  <div>
    <span id="truyo-cookieBarContent">
      Tracking technologies notice. We, our service providers and other third parties
      may use various technologies to monitor and record your interaction with our
      sites/apps and your personal information for analytics, targeted marketing and
      other purposes described in our
      <a href="https://www.pfchangs.com/privacy-policy#automatic-collection">Privacy Policy</a>.
      By browsing this site, you agree to our
      <a href="https://www.pfchangs.com/terms-of-use">Terms of Use</a>
      and our
      <a href="https://www.pfchangs.com/privacy-policy">Privacy Policy.</a>
      You can opt-out of the use of these technologies for targeted marketing
      <a href="#" class="text-white cookieSettingButton">here.</a>
    </span>
  </div>

  <!-- Right: Accept button -->
  <div style="flex:none;margin-left:8px">
    <button type="button" id="acceptAllCookieButton" class="acceptAllCookieButton btn-primary"
            style="background-color: rgb(0, 0, 0); color: rgb(255, 255, 255); font-size: 12px;">
      Accept
    </button>
  </div>
</div>
```

---

## Visual / Computed Style Details

| Property | Value | Notes |
|---|---|---|
| Position | `fixed` | Sticks to viewport |
| Bottom | `0px` | Always at bottom of screen |
| z-index | `1000` | Above all page content |
| Background | `rgb(166, 38, 47)` = `#a6262f` | **Exact match for `--pfc-red`** |
| Text color | `rgb(255, 255, 255)` = white | All text white |
| Font size (banner text) | `10px` | Very small copy |
| Font weight | `400` | Regular weight |
| Padding | `12px` all sides | |
| Layout | `display: flex; justify-content: space-between` | Text left, button right |

### Accept Button (right side)
| Property | Value |
|---|---|
| Background | `rgb(0, 0, 0)` = black |
| Color | white |
| Font size | `12px` |
| Padding | `5px 8px` |
| Border radius | `0px` (sharp corners) |
| Visual display | Renders as **"X"** on screen (CSS hides text, pseudo-element shows ×) |
| Actual textContent | "Accept" |

**At 375px mobile:** The button renders as a small black square "X" in the top-right corner of the banner.
**At 1280px desktop:** Same "X" treatment on the right side of the banner.

### "here." link (privacy preferences)
- `href="#"`, `class="text-white cookieSettingButton"`
- Opens a privacy preferences popup/modal (Truyo managed, not a separate page)
- White text, inline within copy

---

## Banner Copy (exact)

> Tracking technologies notice. We, our service providers and other third parties may use various technologies to monitor and record your interaction with our sites/apps and your personal information for analytics, targeted marketing and other purposes described in our **Privacy Policy**. By browsing this site, you agree to our **Terms of Use** and our **Privacy Policy.** You can opt-out of the use of these technologies for targeted marketing **here.**

---

## Cookie Set on Accept

Cookie name: **`truyoConsent`**

Value (JSON, not HttpOnly — JS-readable, we cleared it with `document.cookie`):
```json
{
  "consumerCookieId": "c32508b0-063a-4725-8820-2845f4ccb65a",
  "consentRecordDate": "2026-04-18T02:47:13.830Z",
  "consentRevision": "1.0",
  "flag": 1,
  "Strictly Necessary Cookies": "1",
  "Functionality Cookies": "1",
  "Targeted Marketing Technologies: Notice of Right to Opt-out": "1",
  "displayCookieBar": "true"
}
```

After clicking Accept:
- Banner element is removed from the DOM entirely
- `truyoConsent` cookie is written (not HttpOnly, path `/`)

**PRD note:** The PRD specifies `consent_preferences` as the cookie name. Our clone implementation uses `consent_preferences` to avoid conflicts with third-party Truyo. The live site uses `truyoConsent`.

---

## Mobile (375px)

- Banner appears at fixed bottom, full width
- "X" button is a black square in the top-right corner of the banner
- Banner text wraps to multiple lines (larger relative to viewport)
- Below the banner: "MENU" and "OFFERS" quick-link buttons (from the site's sticky-footer mobile nav — unrelated to cookie consent)
- The MENU/OFFERS buttons are part of the mobile sticky footer, injected by the live site's Angular component

---

## Admin Routes

The live pfchangs.com does not have `/admin` routes — not applicable to test.
In our clone, the banner must NOT appear on `/admin/*` routes (checked via route path in `+layout.svelte`).

---

## Preferences Modal ("here" link)

Clicking "here." opens a Truyo-managed modal overlay with:
- Category toggles: Strictly Necessary (always on), Functionality Cookies, Targeted Marketing Technologies
- Save Preferences button
- Not captured in full detail — live site uses Truyo SDK to render this

For our clone: a simple modal with an analytics toggle (disabled/false for now) and a "Save Preferences" button that writes the cookie and closes.

---

## Implementation Notes for Clone

1. Cookie name: `consent_preferences` (PRD spec, not `truyoConsent`)
2. Cookie value on Accept All: `analytics=false` (analytics off post-launch, toggle enabled later)
3. Banner hidden when `consent_preferences` cookie exists (any value)
4. Banner hidden on all `/admin/*` routes
5. Accept button renders as "X" on live site via CSS; our clone can use literal "✕" or "×"
6. Background: `var(--pfc-red)` not hardcoded `#a6262f`
7. Position: `fixed; bottom: 0; width: 100%; z-index: 1000`
8. "here" link opens a simple preferences modal (not Truyo SDK)
9. After Accept All or Save Preferences: set cookie for 365 days, hide banner
