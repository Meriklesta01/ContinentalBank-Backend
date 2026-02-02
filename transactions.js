import { appRoot, $, getAccount, isAuthenticated, saveAccount } from './core.js';
import { renderNavBar, wireNav } from './navbar-home.js';

export function renderTransactionsPage(handlers) {
  const acc = getAccount() || { balance: 0, debt: 0, transactions: [] };

  if (!isAuthenticated()) {
    appRoot.innerHTML = `
      ${renderNavBar()}
      <section class="transactions-page">
        <h2>New Transaction</h2>
        <p class="subtitle">Please log in to create a deposit or withdrawal.</p>
        <div class="tx-form" style="text-align:center;">
          <button type="button" class="submit-btn" id="txLoginCta">Log In</button>
        </div>
      </section>
      <footer class="home-footer">
        © 2025 Continental Bank. All rights reserved.<br />
        <a href="#">Privacy Policy</a> | <a href="#">Terms of Use</a>
      </footer>
    `;
    wireNav(handlers);
    const txLoginCta = $('txLoginCta');
    if (txLoginCta) {
      txLoginCta.addEventListener('click', () => handlers.toAuth('login'));
    }
    return;
  }

  appRoot.innerHTML = `
    ${renderNavBar()}

    <section class="transactions-page">
      <h2>New Transaction</h2>
      <p class="subtitle">Create a deposit or withdrawal. This will update your balance and appear in your recent transactions.</p>

      <div class="tx-form">
        <div class="field">
          <label for="txType">Type</label>
          <select id="txType">
            <option value="deposit">Deposit</option>
            <option value="withdrawal">Withdrawal</option>
          </select>
        </div>

        <div class="field">
          <label for="txAmount">Amount (USD)</label>
          <input id="txAmount" type="number" min="0.01" step="0.01" placeholder="e.g. 25.00">
        </div>

        <div class="field">
          <label for="txDesc">Description</label>
          <input id="txDesc" type="text" placeholder="e.g. Grocery Store, Paycheck, etc.">
        </div>

        <button type="button" class="submit-btn" id="txSubmit">Submit Transaction</button>
        <div class="tx-status" id="txStatus"></div>

        <p style="margin-top:15px; font-size:13px; color:#555;">
          Current balance: <strong>$${acc.balance}</strong> | Debt: <strong>$${acc.debt}</strong>
        </p>
      </div>
    </section>

    <footer class="home-footer">
      © 2025 Continental Bank. All rights reserved.<br />
      <a href="#">Privacy Policy</a> | <a href="#">Terms of Use</a>
    </footer>
  `;

  wireNav(handlers);

  const txSubmit = $('txSubmit');
  const txStatus = $('txStatus');

  if (txSubmit && txStatus) {
    txSubmit.addEventListener('click', () => {
      const type = $('txType').value;
      const amountRaw = $('txAmount').value;
      const desc = $('txDesc').value.trim();
      const amount = parseFloat(amountRaw);

      txStatus.textContent = '';
      txStatus.className = 'tx-status';

      if (!amount || amount <= 0) {
        txStatus.textContent = 'Please enter a valid amount greater than 0.';
        txStatus.classList.add('error');
        return;
      }

      if (!desc) {
        txStatus.textContent = 'Please enter a description.';
        txStatus.classList.add('error');
        return;
      }

      let accData = getAccount() || { balance: 0, debt: 0, transactions: [] };

      if (type === 'withdrawal' && amount > accData.balance) {
        txStatus.textContent = 'Insufficient balance for this withdrawal.';
        txStatus.classList.add('error');
        return;
      }

      if (type === 'deposit') {
        accData.balance += amount;
      } else {
        accData.balance -= amount;
      }

      accData.transactions.unshift({
        type,
        amount: Number(amount.toFixed(2)),
        description: desc
      });

      if (accData.transactions.length > 20) {
        accData.transactions = accData.transactions.slice(0, 20);
      }

      saveAccount(accData);

      txStatus.textContent = 'Transaction successful! It is now visible in the Accounts page.';
      txStatus.classList.add('success');

      $('txAmount').value = '';
      $('txDesc').value = '';
    });
  }
}
