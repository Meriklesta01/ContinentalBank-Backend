import { appRoot, $, getFirstName, isAuthenticated } from './core.js';

export function renderNavBar() {
  const authLink = isAuthenticated()
    ? `<a href="#" id="logoutLink">Logout</a>`
    : `<a href="#" id="loginLink">Login</a>`;

  return `
    <div class="navbar">
      <h1>Continental Bank</h1>
      <div class="nav-links">
        <a href="#" id="homeLink">Home</a>
        <a href="#" id="accountsLink">Accounts</a>
        <a href="#" id="exchangeLink">Exchange</a>
        <a href="#" id="transactionsLink">Transactions</a>
        <a href="#">Contact</a>
        ${authLink}
      </div>
    </div>
  `;
}

export function wireNav(handlers) {
  const { toHome, toAccounts, toExchange, toTransactions, toAuth, onLogout } = handlers;

  const homeLink = $('homeLink');
  if (homeLink) {
    homeLink.addEventListener('click', (e) => {
      e.preventDefault();
      toHome();
    });
  }

  const accountsLink = $('accountsLink');
  if (accountsLink) {
    accountsLink.addEventListener('click', (e) => {
      e.preventDefault();
      toAccounts();
    });
  }

  const exchangeLink = $('exchangeLink');
  if (exchangeLink) {
    exchangeLink.addEventListener('click', (e) => {
      e.preventDefault();
      toExchange();
    });
  }

  const txLink = $('transactionsLink');
  if (txLink) {
    txLink.addEventListener('click', (e) => {
      e.preventDefault();
      toTransactions();
    });
  }

  const loginLink = $('loginLink');
  if (loginLink) {
    loginLink.addEventListener('click', (e) => {
      e.preventDefault();
      toAuth('login');
    });
  }

  const logoutLink = $('logoutLink');
  if (logoutLink) {
    logoutLink.addEventListener('click', (e) => {
      e.preventDefault();
      onLogout();
    });
  }
}

export function renderHomePage(handlers) {
  const firstName = getFirstName();
  const loginCta = isAuthenticated()
    ? ''
    : `<button type="button" class="submit-btn hero-login" id="heroLoginBtn">Log In</button>`;

  appRoot.innerHTML = `
    ${renderNavBar()}

    <section class="hero">
      <div class="hero-grid">
        <div class="hero-copy">
          <h2>Your Future, Secured.</h2>
          <p>Welcome, ${firstName}. At Continental Bank, we provide modern financial solutions that empower your growth, safeguard your assets, and shape a secure tomorrow.</p>
          ${loginCta}
        </div>
        <div class="hero-media">
          <img src="images/istockphoto-1347652268-612x612.jpg" alt="Happy team celebrating success in a bank meeting room">
        </div>
      </div>
    </section>

    <section class="features">
      <div class="feature-box">
        <h3>Personal Banking</h3>
        <p>Manage your money easily with flexible accounts and digital banking options built for you.</p>
      </div>
      <div class="feature-box">
        <h3>Business Solutions</h3>
        <p>From small startups to enterprises, we help businesses grow securely with smart financing.</p>
      </div>
      <div class="feature-box">
        <h3>Investment Plans</h3>
        <p>Grow your wealth confidently with expert-guided investment and savings programs.</p>
      </div>
    </section>

    <footer class="home-footer">
      © 2025 Continental Bank. All rights reserved.<br />
      <a href="#">Privacy Policy</a> | <a href="#">Terms of Use</a>
    </footer>
  `;

  wireNav(handlers);

  const heroLoginBtn = $('heroLoginBtn');
  if (heroLoginBtn) {
    heroLoginBtn.addEventListener('click', () => handlers.toAuth('login'));
  }
}
