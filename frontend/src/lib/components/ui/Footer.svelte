<footer>
	<!-- Also of interest bar (above footer columns — confirmed in recon/homepage-notes.md) -->
	<div class="also-of-interest">
		<a href="https://www.pfchangs.com/offers">Delicious Deals and Rewards Program</a>
		<a href="https://www.pfchangs.com/menu/gluten-free">Gluten Free Menu Options</a>
		<a href="https://www.pfchangs.com/menu/happy-hour">Happy Hour Food and Drink Specials Menu</a>
	</div>

	<!-- Main footer columns -->
	<div class="footer-columns">
		<div class="footer-logo">
			<img src="/images/live/pfchangs_logo_white.png" alt="P.F. Chang's" width="140" height="46" />
		</div>

		<div class="footer-col">
			<h4>Restaurant</h4>
			<ul>
				<li><a href="https://order.pfchangs.com/">Order Now</a></li>
				<li><a href="/reservations">Make A Reservation</a></li>
				<li><a href="/rewards">Rewards</a></li>
				<li><a href="/catering">Catering</a></li>
				<li><a href="/gift-cards">Gift Cards</a></li>
			</ul>
		</div>

		<div class="footer-col">
			<h4>Company</h4>
			<ul>
				<li><a href="/about-us">About Us</a></li>
				<li><a href="/careers">Careers</a></li>
				<li><a href="https://locations.pfchangs.com/">U.S. Locations</a></li>
				<li><a href="/global/locations">International Locations</a></li>
				<li><a href="/global/opportunities">Global Opportunities</a></li>
			</ul>
		</div>

		<div class="footer-col">
			<h4>Useful Links</h4>
			<ul>
				<li><a href="/media">Media</a></li>
				<li><a href="/blog">Blog</a></li>
				<li><a href="/faq">FAQ</a></li>
				<li><a href="/contact-us">Contact Us</a></li>
				<li><a href="https://www.pfchangshomemenu.com/">Grocery</a></li>
			</ul>
		</div>

		<!-- Social + app store -->
		<div class="footer-col footer-social-col">
			<div class="social-links">
				<a
					href="https://www.facebook.com/pfchangs/"
					aria-label="Facebook"
					target="_blank"
					rel="noopener noreferrer"
				>
					<img src="/images/live/facebook-logo-white.png" alt="Facebook" width="40" height="40" />
				</a>
				<a
					href="https://twitter.com/PFChangs"
					aria-label="X (Twitter)"
					target="_blank"
					rel="noopener noreferrer"
				>
					<img src="/images/live/twitter-logo-white.png" alt="X" width="40" height="40" />
				</a>
				<a
					href="https://www.instagram.com/pfchangs/"
					aria-label="Instagram"
					target="_blank"
					rel="noopener noreferrer"
				>
					<img
						src="/images/live/instagram-logo-white.png"
						alt="Instagram"
						width="40"
						height="40"
					/>
				</a>
				<a
					href="https://www.tiktok.com/@pfchangs"
					aria-label="TikTok"
					target="_blank"
					rel="noopener noreferrer"
				>
					<img src="/images/live/tiktok-logo-white.png" alt="TikTok" width="40" height="40" />
				</a>
			</div>
			<div class="app-badges">
				<a
					href="https://apps.apple.com/us/app/p-f-changs/id371771082"
					target="_blank"
					rel="noopener noreferrer"
				>
					<img
						src="/images/live/icon-app-apple3bfb29af-9c34-4322-acbe-c27c921ef971.png"
						alt="Download on the App Store"
						width="130"
						height="40"
					/>
				</a>
				<a
					href="https://play.google.com/store/apps/details?id=com.pfchangs.android"
					target="_blank"
					rel="noopener noreferrer"
				>
					<img
						src="/images/live/icon-app-google82c6eddd-5f14-4b40-affb-76c858d8a623.png"
						alt="Get it on Google Play"
						width="130"
						height="40"
					/>
				</a>
			</div>
		</div>
	</div>

	<!-- Legal row -->
	<div class="footer-legal">
		<a href="/terms-of-use">Terms of Use</a>
		<a href="/privacy-policy">Privacy Policy</a>
		<a href="/cookie-policy">Cookie Policy</a>
		<a href="/sitemap">Site Map</a>
		<button type="button" class="privacy-choices-btn">Your Privacy Choices</button>
		<a href="/privacy#bookmark44">CA Notice at Collection</a>
	</div>

	<p class="footer-copyright">&copy;2026 P.F. Chang's All rights reserved.</p>
</footer>

<style>
	footer {
		font-family: var(--pfc-font-body, 'Avenir Next Condensed', sans-serif);
		font-size: 18px;
		font-weight: 400;
		line-height: 27px;
		color: #ffffff;
		background-color: #000000;
	}

	.also-of-interest {
		display: flex;
		flex-wrap: wrap;
		gap: 0;
		border-bottom: 1px solid rgba(255, 255, 255, 0.12);
		padding: 0;
	}

	.also-of-interest a {
		flex: 1 1 33%;
		font-family: var(--pfc-font-body, 'Avenir Next Condensed', sans-serif);
		font-size: 16px;
		font-weight: 500;
		color: #ffffff;
		text-decoration: none;
		padding: 18px 24px;
		border-right: 1px solid rgba(255, 255, 255, 0.12);
		text-align: center;
	}

	.also-of-interest a:last-child {
		border-right: none;
	}

	.also-of-interest a:hover {
		color: var(--pfc-red, #a6262f);
	}

	.footer-columns {
		display: grid;
		grid-template-columns: auto repeat(3, 1fr) auto;
		gap: 32px;
		max-width: 1280px;
		margin: 0 auto;
		padding: 48px 24px 32px;
	}

	.footer-logo {
		display: flex;
		align-items: flex-start;
	}

	.footer-logo img {
		width: 140px;
		height: auto;
	}

	.footer-col h4 {
		font-family: var(--pfc-font-body, 'Avenir Next Condensed', sans-serif);
		font-size: 16px;
		font-weight: 700;
		color: #ffffff;
		text-transform: uppercase;
		letter-spacing: 0.06em;
		margin: 0 0 16px;
	}

	.footer-col ul {
		list-style: none;
		margin: 0;
		padding: 0;
		display: flex;
		flex-direction: column;
		gap: 8px;
	}

	.footer-col a {
		font-family: var(--pfc-font-body, 'Avenir Next Condensed', sans-serif);
		font-size: 16px;
		font-weight: 400;
		color: #ffffff;
		text-decoration: none;
		display: inline-block;
	}

	.footer-col a:hover {
		color: var(--pfc-red, #a6262f);
	}

	.footer-social-col {
		display: flex;
		flex-direction: column;
		gap: 20px;
	}

	.social-links {
		display: flex;
		gap: 10px;
	}

	.social-links a {
		display: inline-flex;
		align-items: center;
		justify-content: center;
		width: 45px;
		height: 44px;
	}

	.social-links img {
		width: 32px;
		height: 32px;
		object-fit: contain;
	}

	.app-badges {
		display: flex;
		flex-direction: column;
		gap: 8px;
	}

	.app-badges img {
		height: 38px;
		width: auto;
	}

	.footer-legal {
		display: flex;
		flex-wrap: wrap;
		gap: 4px 20px;
		max-width: 1280px;
		margin: 0 auto;
		padding: 16px 24px;
		border-top: 1px solid rgba(255, 255, 255, 0.12);
	}

	.footer-legal a {
		font-family: var(--pfc-font-body, 'Avenir Next Condensed', sans-serif);
		font-size: 14px;
		font-weight: 400;
		color: rgba(255, 255, 255, 0.65);
		text-decoration: none;
	}

	.footer-legal a:hover {
		color: #ffffff;
	}

	.privacy-choices-btn {
		font-family: var(--pfc-font-body, 'Avenir Next Condensed', sans-serif);
		font-size: 14px;
		font-weight: 400;
		color: rgba(255, 255, 255, 0.65);
		background: none;
		border: none;
		cursor: pointer;
		padding: 0;
	}

	.privacy-choices-btn:hover {
		color: #ffffff;
	}

	.footer-copyright {
		text-align: center;
		font-size: 14px;
		color: rgba(255, 255, 255, 0.5);
		padding: 12px 24px 24px;
		margin: 0;
	}

	@media (max-width: 991px) {
		.footer-columns {
			grid-template-columns: 1fr 1fr;
		}

		.footer-logo {
			grid-column: 1 / -1;
		}

		.footer-social-col {
			grid-column: 1 / -1;
		}

		.also-of-interest a {
			flex: 1 1 100%;
			border-right: none;
			border-bottom: 1px solid rgba(255, 255, 255, 0.12);
		}
	}

	@media (max-width: 575px) {
		.footer-columns {
			grid-template-columns: 1fr;
		}
	}
</style>
