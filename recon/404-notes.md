# PF Chang's 404 Page — Recon Notes

Captured: 2026-04-16 via curl (Playwright unavailable — browser context closed)
URL tested: https://www.pfchangs.com/brian

---

## Screenshots

Screenshots could not be captured in this session due to Playwright browser process termination.
Source HTML saved to `recon/404-full.html` for reference.

---

## Key Finding: Standalone Page — NO Nav, NO Footer

The live 404 page does NOT render the standard site navigation or footer.
It is a completely self-contained minimal page.

---

## HTML Structure

```html
<div class="error">
  <a href="/"><img src="/ResourcePackages/PFC/assets/dist/images/PFC-Logo-Black.png" alt="PF Changs"></a>
  <h1>404</h1>
  <h2>Page Not Found</h2>
  <p>We can't seem to find the page you were looking for. Please check the URL and try again. We apologize.</p>
  <a class="btn" href="/">Home</a>
</div>
```

---

## Exact Copy

| Element | Text |
|---|---|
| h1 | `404` |
| h2 | `Page Not Found` |
| Body paragraph | `We can't seem to find the page you were looking for. Please check the URL and try again. We apologize.` |
| CTA button label | `Home` |
| CTA button href | `/` |

---

## Computed Styles (from inline `<style>` block in live page)

| Property | Value |
|---|---|
| `body` background | `#FFFFFF` |
| `body` color | `#000000` |
| `body` font-family | `Avenir Next Condensed` |
| `body` font-size | `18px` |
| `.error` max-width | `600px` |
| `.error` padding | `50px 50px 120px 50px` |
| `.error` margin | `auto` |
| `h1` font-family | `Winsel Variable` |
| `h1` font-size | `7.5rem` (120px) |
| `h1` font-weight | `900` |
| `h1` line-height | `100px` |
| `h2` font-family | `Winsel Variable` |
| `h2` font-size | `2.25rem` |
| `h2` font-weight | `900` |
| `p` font-size | `1.125rem` |
| `p` font-weight | `500` |
| `p` line-height | `1.5em` |
| `.btn` background | `#A6262F` (matches brand red) |
| `.btn` color | `#FFFFFF` |
| `.btn` border-radius | `25px` |
| `.btn` padding | `0.5em 4em` |
| `.btn` font-size | `1.5rem` |
| `.btn:hover` color | `#000000` |
| `.btn:hover` background | `#FFFFFF` |
| Logo | Black PF Chang's logo (on white bg) |

---

## Meta

- `<meta name="robots" content="noindex">` — confirmed, page is noindexed
- `<title>404 Page</title>`
- No canonical tag

---

## Notes for Clone Implementation

- Live page uses a **black logo** (`PFC-Logo-Black.png`). Our clone only has the white logo
  (`/images/live/pfchangs_logo_white.png`). Use `filter: invert(1)` or display on dark bg.
- No nav, no footer — confirmed. Render nothing but the centered error block.
- The `.btn:hover` inverts to white bg + black text — faithful to the live site behavior.
